<p align="center"><img src="docs/logo.png" alt="Moonglass" width="480"></p>

<p align="center">A dark glass theme for Jellyfin with a floating navbar, a full-width home banner and matching login, loading and admin pages.</p>

![The home page with the floating navbar and the banner](docs/screenshots/home.png)

Moonglass is a normal Jellyfin plugin. It needs no other plugins, changes none of Jellyfin's files, and disappears completely when you uninstall it.

## What you get

- **Floating navbar.** Rounded and see-through, with your libraries grouped in a capsule. On phones, a floating side menu.
- **Home banner.** A full-width slideshow of your own library, with trailers if you want them.
- **Clean player.** No dark blocks behind the title or the controls.
- **Matching pages.** Login, Quick Connect, profile, settings, start-up screen and the whole admin dashboard.
- **Flat colours.** No gradients, and an accent colour you can change.
- **Live TV opens on Channels** instead of Programs. You can turn this off, and people can choose their own start page.

## Install

You need Jellyfin **12.0 or newer**.

1. In Jellyfin, open **Dashboard → Plugins → Manage Repositories** and add this address:

   ```
   https://raw.githubusercontent.com/Brian-Kareithi/Moonglass-/main/manifest.json
   ```

2. Go back to **Plugins**, find **Moonglass** and install it.
3. Restart Jellyfin, then refresh the page in your browser.

### Coming from another theme or banner

- **Custom CSS:** clear the box in **Dashboard → Branding**, or the two themes will mix.
- **Media Bar Enhanced:** uninstall it, because Moonglass includes it. While both are installed, Moonglass hides its own banner so you don't get two.

## Settings

Both pages are in the dashboard's side menu, under Plugins.

| Page | What it changes |
|---|---|
| **Moonglass** | Theme on or off, accent colour, start-up screen, admin pages, Live TV start page |
| **Moonglass banner** | What the banner shows, trailers, timing and layout |

Refresh the browser after saving.

## Screenshots

| | |
|---|---|
| ![A film's page](docs/screenshots/details.png) | ![A library page](docs/screenshots/movies.png) |
| ![The player](docs/screenshots/player.png) | ![The login page](docs/screenshots/login.png) |
| ![The admin dashboard](docs/screenshots/dashboard.png) | ![The Moonglass settings](docs/screenshots/settings.png) |

<p align="center">
  <img src="docs/screenshots/phone-home.png" alt="Home on a phone" width="240">
  <img src="docs/screenshots/phone-menu.png" alt="The side menu on a phone" width="240">
  <img src="docs/screenshots/phone-profile.png" alt="The profile page on a phone" width="240">
</p>

<sub>The films shown are Blender Foundation and Blender Studio open movies, licensed under Creative Commons Attribution. Film details come from TMDB. Moonglass is not endorsed or certified by TMDB.</sub>

## Good to know

- Moonglass styles the web page, and the apps that show it, such as Jellyfin's Android app and Jellyfin Desktop. Apps with their own design, such as Android TV, are not affected.
- The browser loads fonts from outside your server (jsDelivr and Google). With trailers on, it also contacts YouTube and SponsorBlock.

## Build it yourself

You need the .NET 10 SDK.

```
dotnet build src/Jellyfin.Plugin.Moonglass -c Release -o out
```

Copy `out/Jellyfin.Plugin.Moonglass.dll` into a folder named `Moonglass` inside Jellyfin's `plugins` folder and restart Jellyfin.

To publish a version, push a tag: `git tag -a v1.0.1.0 -m "What changed"`, then `git push origin v1.0.1.0`. GitHub builds it and adds it to `manifest.json`.

## Credits and licence

Moonglass includes a modified copy of [Media Bar Enhanced](https://github.com/CodeDevMLH/jellyfin-plugin-media-bar-enhanced) by CodeDevMLH and builds on [Nebula](https://github.com/nemesbak/jellyfin-nebula) by nemesbak. Details are in [CREDITS.md](CREDITS.md).

Licensed under [GPL-3.0](LICENSE). Not an official Jellyfin project.
