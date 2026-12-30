using Jellyfin.Plugin.Moonglass.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.Moonglass.Api;

/// <summary>Serves the theme, the banner's files and the settings the banner reads.</summary>
[ApiController]
[Route("Moonglass")]
public class MoonglassController : ControllerBase
{
    [HttpGet("Config")]
    [Produces("application/json")]
    public ActionResult<PluginConfiguration> GetConfig() => Plugin.Instance?.Configuration ?? new PluginConfiguration();

    [HttpGet("theme.css")]
    public ActionResult GetTheme()
    {
        AllowCaching();
        return Content(PageBuilder.ThemeCss(), "text/css; charset=utf-8");
    }

    [HttpGet("Resources/{*path}")]
    public ActionResult GetResource(string path)
    {
        var stream = PageBuilder.OpenResource(path);
        if (stream is null)
        {
            return NotFound();
        }

        AllowCaching();
        return File(stream, Path.GetExtension(path) switch
        {
            ".js" => "application/javascript; charset=utf-8",
            ".css" => "text/css; charset=utf-8",
            ".svg" => "image/svg+xml",
            _ => "application/octet-stream"
        });
    }

    /// <summary>The page asks for these with a version in the address, so a browser may keep them for a long time.</summary>
    private void AllowCaching() => Response.Headers.CacheControl =
        Request.Query.ContainsKey("v") ? "public, max-age=31536000, immutable" : "no-cache";
}
