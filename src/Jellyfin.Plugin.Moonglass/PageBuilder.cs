using System.Globalization;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Jellyfin.Plugin.Moonglass.Configuration;

namespace Jellyfin.Plugin.Moonglass;

/// <summary>Builds the pieces that are added to Jellyfin's page, and the theme's stylesheet.</summary>
public static partial class PageBuilder
{
    private const string DefaultAccent = "#8b5cf6";

    private static PluginConfiguration Config => Plugin.Instance?.Configuration ?? new PluginConfiguration();

    /// <summary>Gets a value indicating whether the separate Media Bar Enhanced plugin is running, which would show two banners.</summary>
    public static bool OtherBannerIsRunning { get; } =
        AssemblyLoadContext.All.SelectMany(c => c.Assemblies).Any(a => a.GetName().Name == "Jellyfin.Plugin.MediaBarEnhanced");

    /// <param name="page">Jellyfin's page.</param>
    /// <param name="folder">The address of the folder the page is in, such as /web/.</param>
    public static string AddTo(string page, string folder)
    {
        var config = Config;
        var version = Version(config);
        var head = new StringBuilder();
        var body = new StringBuilder();

        if (config.EnableTheme)
        {
            if (config.EnableLoadingStyle)
            {
                // Inline, so the very first thing on screen already has the right look.
                head.Append("<style id=\"mg-boot\">").Append(Resource("theme/boot.css")).Append("</style>");
            }

            // The logo's file name changes with every Jellyfin version, so it is looked up.
            var logo = Plugin.Instance?.LogoFile;
            head.Append(CultureInfo.InvariantCulture, $"<style id=\"mg-vars\">:root{{--mg-accent:{Accent(config)}{(logo is not null && PlainPath().IsMatch(folder + logo) ? $";--mg-logo:url({folder}{logo})" : string.Empty)}}}</style>");

            // At the end of the body, so it wins over the styles Jellyfin loads later in the head.
            body.Append(CultureInfo.InvariantCulture, $"<link id=\"mg-theme\" rel=\"stylesheet\" href=\"../Moonglass/theme.css?v={version}\">");
        }

        body.Append(CultureInfo.InvariantCulture, $"<script id=\"mg-script\" src=\"../Moonglass/Resources/moonglass.js?v={version}\" data-admin=\"{Flag(config.EnableAdminTheme)}\" data-channels=\"{Flag(config.LiveTvOpensOnChannels)}\" defer></script>");

        if (config.IsEnabled && !OtherBannerIsRunning)
        {
            head.Append(CultureInfo.InvariantCulture, $"<link rel=\"stylesheet\" href=\"../Moonglass/Resources/banner/mediaBarEnhanced.css?v={version}\">");
            body.Append(CultureInfo.InvariantCulture, $"<script src=\"../Moonglass/Resources/banner/mediaBarEnhanced.js?v={version}\" defer></script>");
        }

        return InsertBefore(InsertBefore(page, "</head>", head.ToString()), "</body>", body.ToString());
    }

    public static string ThemeCss()
    {
        var accent = Accent(Config);
        var rgb = string.Join(',', Enumerable.Range(0, 3).Select(i => Convert.ToInt32(accent.Substring(1 + (i * 2), 2), 16)));
        return Resource("theme/nebula.css") + "\n" + Resource("theme/moonglass.css")
            + $"\n:root {{ --nb-a1: {accent}; --nb-a1-rgb: {rgb}; }}\n";
    }

    /// <summary>Opens a file from the Web folder that is packed inside the plugin.</summary>
    public static Stream? OpenResource(string path) => typeof(PageBuilder).Assembly.GetManifestResourceStream("web/" + path);

    private static string Resource(string path)
    {
        using var reader = new StreamReader(OpenResource(path) ?? throw new FileNotFoundException(path));
        return reader.ReadToEnd();
    }

    private static string Accent(PluginConfiguration config) => HexColour().IsMatch(config.AccentColor) ? config.AccentColor : DefaultAccent;

    private static string Flag(bool on) => on ? "1" : "0";

    /// <summary>Changes when the plugin or its colour changes, so browsers fetch the new files after one refresh.</summary>
    private static string Version(PluginConfiguration config)
    {
        var key = typeof(PageBuilder).Assembly.ManifestModule.ModuleVersionId + Accent(config);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)))[..10];
    }

    private static string InsertBefore(string page, string marker, string text)
    {
        var at = page.LastIndexOf(marker, StringComparison.OrdinalIgnoreCase);
        return at < 0 ? page : page.Insert(at, text);
    }

    [GeneratedRegex("^#[0-9a-fA-F]{6}\\z")]
    private static partial Regex HexColour();

    [GeneratedRegex(@"^[\w./-]+\z")]
    private static partial Regex PlainPath();
}
