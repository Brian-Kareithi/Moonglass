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
            head.Append(Colours(config));

            if (config.EnableLoadingStyle)
            {
                // Inline, so the very first thing on screen already has the right look.
                head.Append("<style id=\"mg-boot\">").Append(Resource("theme/boot.css")).Append(Resource("theme/wait.css")).Append("</style>");
            }

            // The logo's file name changes with every Jellyfin version, so it is looked up.
            var logo = Plugin.Instance?.LogoFile;
            if (logo is not null && PlainPath().IsMatch(folder + logo))
            {
                head.Append(CultureInfo.InvariantCulture, $"<style id=\"mg-logo\">:root{{--mg-logo:url({folder}{logo})}}</style>");
            }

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

    /// <summary>Puts the one line Jellyfin answers with while it is starting in the middle of a page that matches the theme.</summary>
    /// <param name="message">Jellyfin's answer.</param>
    public static string WaitingPage(string message)
    {
        var config = Config;
        if (!config.EnableTheme || !config.EnableLoadingStyle || message.Contains('<', StringComparison.Ordinal))
        {
            return message;
        }

        return "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\"><title>Jellyfin</title>"
            + Colours(config) + "<style>" + Resource("theme/wait.css") + "</style></head>"
            + "<body class=\"mg-wait\"><div role=\"status\">" + message + "</div></body></html>";
    }

    public static string ThemeCss() => Resource("theme/nebula.css") + "\n" + Resource("theme/moonglass.css") + "\n" + AccentCss(Config);

    /// <summary>The colours come first, with the theme last used in this browser, so nothing starts in the wrong one.</summary>
    private static string Colours(PluginConfiguration config)
        => "<style id=\"mg-vars\">" + Resource("theme/palettes.css") + AccentCss(config) + "</style>"
            + "<script>try{document.documentElement.dataset.mg=localStorage.getItem('moonglass-theme')||'dark'}catch(e){}</script>";

    /// <summary>The accent colour. The original one is for Dark only, because the other themes have their own; a chosen one is for all of them.</summary>
    private static string AccentCss(PluginConfiguration config)
    {
        var accent = Accent(config);
        var rgb = Enumerable.Range(0, 3).Select(i => Convert.ToInt32(accent.Substring(1 + (i * 2), 2), 16)).ToArray();
        var colours = $"--nb-a1: {accent}; --nb-a1-rgb: {string.Join(',', rgb)};";
        if (accent.Equals(DefaultAccent, StringComparison.OrdinalIgnoreCase))
        {
            return $":root {{ {colours} }}\n";
        }

        // Dark text on a bright accent, white on any other.
        var bright = ((rgb[0] * 299) + (rgb[1] * 587) + (rgb[2] * 114)) / 1000 > 160;
        return $":root, html[data-mg][data-mg] {{ {colours} --nb-on-accent: {(bright ? "#0b0b0d" : "#fff")}; --nb-link: color-mix(in srgb, {accent} 45%, var(--nb-hi)); }}\n";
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
