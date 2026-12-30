using Jellyfin.Plugin.Moonglass.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.Moonglass;

/// <summary>The plugin: its name, its permanent id and its two settings pages.</summary>
public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
        LogoFile = Directory.Exists(applicationPaths.WebPath)
            ? Path.GetFileName(Directory.EnumerateFiles(applicationPaths.WebPath, "icon-transparent.*.png").FirstOrDefault())
            : null;
    }

    public static Plugin? Instance { get; private set; }

    /// <summary>Gets the file name of Jellyfin's logo in its web folder.</summary>
    public string? LogoFile { get; }

    public override string Name => "Moonglass";

    public override string Description => "A dark glass theme for Jellyfin with a floating navbar, a full-width home banner and matching login, loading and admin pages.";

    /// <summary>Never change this: it is how Jellyfin recognises the plugin between versions.</summary>
    public override Guid Id => Guid.Parse("8fb53770-7ec3-41e4-9826-fdb9496a27ce");

    public IEnumerable<PluginPageInfo> GetPages() =>
    [
        new PluginPageInfo
        {
            Name = "Moonglass",
            DisplayName = "Moonglass",
            EnableInMainMenu = true,
            MenuIcon = "dark_mode",
            EmbeddedResourcePath = "Jellyfin.Plugin.Moonglass.Configuration.theme.html"
        },
        new PluginPageInfo
        {
            Name = "MoonglassBanner",
            DisplayName = "Moonglass banner",
            EnableInMainMenu = true,
            MenuIcon = "view_carousel",
            EmbeddedResourcePath = "Jellyfin.Plugin.Moonglass.Configuration.banner.html"
        }
    ];
}
