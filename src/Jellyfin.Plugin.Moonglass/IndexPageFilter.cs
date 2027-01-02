using System.Text;
using MediaBrowser.Controller;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Moonglass;

/// <summary>
/// Adds Moonglass to Jellyfin's web page while it is being sent to the browser.
/// Nothing on disk is changed, so Jellyfin updates cannot undo it and removing the plugin removes it all.
/// </summary>
public class IndexPageFilter(ILogger<IndexPageFilter> logger) : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use(Handle);
        next(app);
    };

    private static bool IsIndexPage(HttpRequest request)
    {
        var path = request.Path.Value;
        return HttpMethods.IsGet(request.Method)
            && path is not null
            && (path.EndsWith("/web/", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith("/web/index.html", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>While Jellyfin is starting, it answers a person opening a page with one line of bare text.</summary>
    private static bool IsPageWhileStarting(HttpContext context)
        => HttpMethods.IsGet(context.Request.Method)
            && context.Request.Headers.Accept.ToString().Contains("text/html", StringComparison.OrdinalIgnoreCase)
            && context.RequestServices.GetService<IServerApplicationHost>() is { CoreStartupHasCompleted: false };

    private async Task Handle(HttpContext context, RequestDelegate next)
    {
        var isIndexPage = IsIndexPage(context.Request);
        if (!isIndexPage && !IsPageWhileStarting(context))
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        // Ask for the whole page, uncompressed: a "not modified" or partial answer could not be changed.
        foreach (var header in new[] { "Accept-Encoding", "If-None-Match", "If-Modified-Since", "Range" })
        {
            context.Request.Headers.Remove(header);
        }

        var address = context.Request.PathBase.Value + context.Request.Path.Value;
        var folder = address[..(address.LastIndexOf('/') + 1)];

        var original = context.Response.Body;
        using var buffer = new MemoryStream();
        context.Response.Body = buffer;
        try
        {
            await next(context).ConfigureAwait(false);
        }
        finally
        {
            context.Response.Body = original;
        }

        var bytes = buffer.ToArray();
        var isHtml = context.Response.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) == true;
        var isWaiting = context.Response.StatusCode == StatusCodes.Status503ServiceUnavailable;
        if (isHtml && (isWaiting || (isIndexPage && context.Response.StatusCode == StatusCodes.Status200OK)))
        {
            try
            {
                var page = Encoding.UTF8.GetString(bytes);
                bytes = Encoding.UTF8.GetBytes(isWaiting ? PageBuilder.WaitingPage(page) : PageBuilder.AddTo(page, folder));
                context.Response.ContentLength = bytes.Length;
                context.Response.Headers.Remove("ETag");
                context.Response.Headers.Remove("Last-Modified");
                context.Response.Headers.CacheControl = "no-cache";
            }
            catch (Exception ex)
            {
                // A plain Jellyfin page is better than no page.
                logger.LogError(ex, "Moonglass could not be added to the page");
            }
        }

        if (bytes.Length > 0)
        {
            await original.WriteAsync(bytes).ConfigureAwait(false);
        }
    }
}
