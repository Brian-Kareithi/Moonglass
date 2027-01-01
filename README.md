<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/logo-dark.svg">
  <source media="(prefers-color-scheme: light)" srcset="docs/logo-light.svg">
  <img src="docs/logo-light.svg" alt="Moonglass" width="440">
</picture>

**A dark glass theme for Jellyfin** — a floating navbar, a full-width home banner, and matching login, loading and admin pages.

[![Jellyfin](https://img.shields.io/badge/Jellyfin-12.0%2B-8b5cf6?style=flat-square&labelColor=0b0b0d)](https://jellyfin.org)
[![Latest release](https://img.shields.io/github/v/release/Brian-Kareithi/Moonglass?style=flat-square&label=release&labelColor=0b0b0d&color=8b5cf6)](https://github.com/Brian-Kareithi/Moonglass/releases)
[![Licence](https://img.shields.io/badge/licence-GPL--3.0-8b5cf6?style=flat-square&labelColor=0b0b0d)](LICENSE)

[Install](#install) · [Settings](#settings) · [Screenshots](#screenshots) · [Build it yourself](#build-it-yourself) · [Credits](#credits-and-licence)

</div>

<br>

![The home page with the floating navbar and the banner](docs/screenshots/home.png)

Moonglass is a normal Jellyfin plugin. It needs no other plugins, changes none of Jellyfin's files, and disappears completely when you uninstall it.

## What you get

| | |
|---|---|
| **Floating navbar** | Rounded and see-through, with your libraries grouped in a capsule. On phones, a floating side menu. |
| **Home banner** | A full-width slideshow of your own library, with trailers if you want them. |
| **Clean player** | No dark blocks behind the title or the controls. |
| **Matching pages** | Login, Quick Connect, profile, settings, start-up screen and the whole admin dashboard. |
| **Every Jellyfin theme** | Dark, Light, Apple TV, Blue Radiance, Purple Haze and WMC each have their own colours, from the login page to the dashboard. |
| **Your accent** | Flat buttons and highlights, in a colour you can change. |
| **Live TV on Channels** | Opens on Channels instead of Programs by default. You can turn this off, and people can choose their own start page. |

## Install

You need Jellyfin **12.0 or newer**.

1. In Jellyfin, open **Dashboard → Plugins → Manage Repositories** and add this repository address:

   ```
   https://raw.githubusercontent.com/Brian-Kareithi/Moonglass/main/manifest.json
   ```

2. Go back to **Plugins**, find **Moonglass** and install it.
3. Restart Jellyfin, then refresh the page in your browser.

### Coming from another theme or banner

- **Custom CSS** — clear the box in **Dashboard → Branding**, or the two themes will mix.
- **Media Bar Enhanced** — uninstall it, because Moonglass includes it. While both are installed, Moonglass hides its own banner so you don't get two.

## Settings

Both pages are in the dashboard's side menu, under Plugins. Refresh the browser after saving.

| Page | What it changes |
|---|---|
| **Moonglass** | Moonglass on or off, accent colour, start-up screen, admin pages, Live TV start page |
| **Moonglass banner** | What the banner shows, trailers, timing and layout |

### Choosing a theme

Each person picks one under **Settings → Display → Theme**, and reloads the page. The dashboard and the metadata manager follow it too, so Jellyfin's separate **Server Dashboard theme** setting is hidden. The login page keeps the theme last used in that browser.

While the accent is the original `#8b5cf6`, each theme uses a colour of its own. Pick any other accent and all of them use it.

## Screenshots

Click any picture to see it full size.

### Pages

<table>
<tr>
<td width="50%"><img src="docs/screenshots/details.png" alt="A film's page"><br><sub><b>Film page</b> — the film's logo, labelled buttons, and cards for the video, audio and subtitles</sub></td>
<td width="50%"><img src="docs/screenshots/movies.png" alt="A library page"><br><sub><b>Library</b> — sorting, filters and pages in the floating navbar, letters on the right</sub></td>
</tr>
<tr>
<td width="50%"><img src="docs/screenshots/player.png" alt="The player"><br><sub><b>Player</b> — controls straight on the picture, with no dark bars</sub></td>
<td width="50%"><img src="docs/screenshots/login.png" alt="The login page"><br><sub><b>Login</b> — one centred card, with Quick Connect below</sub></td>
</tr>
</table>

### Themes

The same page in all six of Jellyfin's themes:

<table>
<tr>
<td width="50%"><img src="docs/screenshots/themes/dark-details.jpg" alt="A film's page in the Dark theme"><br><sub><b>Dark</b> — The original: near black with a violet accent.</sub></td>
<td width="50%"><img src="docs/screenshots/themes/light-details.jpg" alt="A film's page in the Light theme"><br><sub><b>Light</b> — Cool white glass with a violet accent.</sub></td>
</tr>
<tr>
<td width="50%"><img src="docs/screenshots/themes/appletv-details.jpg" alt="A film's page in the Apple TV theme"><br><sub><b>Apple TV</b> — Silver blue with bright blue buttons.</sub></td>
<td width="50%"><img src="docs/screenshots/themes/blueradiance-details.jpg" alt="A film's page in the Blue Radiance theme"><br><sub><b>Blue Radiance</b> — Deep navy with a soft glow from above.</sub></td>
</tr>
<tr>
<td width="50%"><img src="docs/screenshots/themes/purplehaze-details.jpg" alt="A film's page in the Purple Haze theme"><br><sub><b>Purple Haze</b> — Violet in the middle, blue at the edges, magenta buttons.</sub></td>
<td width="50%"><img src="docs/screenshots/themes/wmc-details.jpg" alt="A film's page in the WMC theme"><br><sub><b>WMC</b> — Windows Media Center blue, with light buttons and dark text.</sub></td>
</tr>
</table>

Open a theme to see its library, dashboard and login page:

<details>
<summary><b>Light</b></summary>
<br>

<img src="docs/screenshots/themes/light-movies.jpg" alt="A library in the Light theme">

<table>
<tr>
<td width="50%"><img src="docs/screenshots/themes/light-dashboard.jpg" alt="The dashboard in the Light theme"><br><sub>Dashboard</sub></td>
<td width="50%"><img src="docs/screenshots/themes/light-login.jpg" alt="The login page in the Light theme"><br><sub>Login</sub></td>
</tr>
</table>

</details>

<details>
<summary><b>Apple TV</b></summary>
<br>

<img src="docs/screenshots/themes/appletv-movies.jpg" alt="A library in the Apple TV theme">

<table>
<tr>
<td width="50%"><img src="docs/screenshots/themes/appletv-dashboard.jpg" alt="The dashboard in the Apple TV theme"><br><sub>Dashboard</sub></td>
<td width="50%"><img src="docs/screenshots/themes/appletv-login.jpg" alt="The login page in the Apple TV theme"><br><sub>Login</sub></td>
</tr>
</table>

</details>

<details>
<summary><b>Blue Radiance</b></summary>
<br>

<img src="docs/screenshots/themes/blueradiance-movies.jpg" alt="A library in the Blue Radiance theme">

<table>
<tr>
<td width="50%"><img src="docs/screenshots/themes/blueradiance-dashboard.jpg" alt="The dashboard in the Blue Radiance theme"><br><sub>Dashboard</sub></td>
<td width="50%"><img src="docs/screenshots/themes/blueradiance-login.jpg" alt="The login page in the Blue Radiance theme"><br><sub>Login</sub></td>
</tr>
</table>

</details>

<details>
<summary><b>Purple Haze</b></summary>
<br>

<img src="docs/screenshots/themes/purplehaze-movies.jpg" alt="A library in the Purple Haze theme">

<table>
<tr>
<td width="50%"><img src="docs/screenshots/themes/purplehaze-dashboard.jpg" alt="The dashboard in the Purple Haze theme"><br><sub>Dashboard</sub></td>
<td width="50%"><img src="docs/screenshots/themes/purplehaze-login.jpg" alt="The login page in the Purple Haze theme"><br><sub>Login</sub></td>
</tr>
</table>

</details>

<details>
<summary><b>WMC</b></summary>
<br>

<img src="docs/screenshots/themes/wmc-movies.jpg" alt="A library in the WMC theme">

<table>
<tr>
<td width="50%"><img src="docs/screenshots/themes/wmc-dashboard.jpg" alt="The dashboard in the WMC theme"><br><sub>Dashboard</sub></td>
<td width="50%"><img src="docs/screenshots/themes/wmc-login.jpg" alt="The login page in the WMC theme"><br><sub>Login</sub></td>
</tr>
</table>

</details>

### Settings and dashboard

<table>
<tr>
<td width="50%"><img src="docs/screenshots/dashboard.png" alt="The admin dashboard"><br><sub><b>Dashboard</b> — cards, side menu and tables in the same style</sub></td>
<td width="50%"><img src="docs/screenshots/choose-theme.png" alt="Choosing a theme in the Display settings"><br><sub><b>Choosing a theme</b> — in each person's Display settings</sub></td>
</tr>
<tr>
<td width="50%"><img src="docs/screenshots/settings.png" alt="The Moonglass settings"><br><sub><b>Moonglass</b> — the theme and its accent colour</sub></td>
<td width="50%"><img src="docs/screenshots/banner-settings.png" alt="The home banner settings"><br><sub><b>Moonglass banner</b> — what the home banner shows and how</sub></td>
</tr>
</table>

### Phone

<p align="center">
  <img src="docs/screenshots/phone-home.png" alt="Home on a phone" width="200">
  <img src="docs/screenshots/phone-details.png" alt="A film's page on a phone" width="200">
  <img src="docs/screenshots/phone-menu.png" alt="The side menu on a phone" width="200">
  <img src="docs/screenshots/phone-profile.png" alt="The profile page on a phone" width="200">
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
