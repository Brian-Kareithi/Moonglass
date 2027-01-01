/* Moonglass: small behaviours that styles alone cannot do. */
(function () {
    'use strict';

    var options = document.currentScript.dataset;
    var root = document.documentElement;
    var theme = document.getElementById('mg-theme');

    function userId() {
        try {
            var servers = JSON.parse(localStorage.getItem('jellyfin_credentials')).Servers;
            return (servers.find(function (s) { return s.UserId; }) || {}).UserId;
        } catch (e) {
            return null;
        }
    }

    var themeUser;
    var settled;

    /* Colours follow the theme from a person's Display settings; the dashboard has its own.
       Jellyfin says which one in html[data-theme], with two gaps that are filled here:
       - while it starts, it shows the server's default until the person's settings have loaded;
       - when nobody is signed in, it also shows the default. The theme last used in this browser is kept instead. */
    function colours(admin, user) {
        var now = root.dataset.theme;
        var last = localStorage.getItem('moonglass-theme');

        if (user !== themeUser) {
            themeUser = user;
            settled = false;
        }

        if (!user) {
            now = last || now;
        } else if (!settled) {
            var chosen = localStorage.getItem(user + (admin ? '-dashboardTheme' : '-appTheme'));
            settled = !chosen || chosen === now;
            now = chosen || now;
        }

        if (!now) { return; }
        if (root.dataset.mg !== now) { root.dataset.mg = now; }
        if (user && !admin && last !== now) { localStorage.setItem('moonglass-theme', now); }
    }

    function update() {
        var admin = /^#\/?(dashboard|configurationpage|metadata)\b/.test(location.hash);
        var user = userId();

        root.classList.toggle('mg-admin', admin && options.admin === '1');

        if (theme) {
            // Respect "Disable server-provided custom CSS code" in a person's Display settings.
            var off = user && localStorage.getItem(user + '-disableCustomCss') === 'true';
            off = off || (admin && options.admin !== '1');
            theme.media = off ? 'not all' : 'all';

            colours(admin, user);
            if (off) { delete root.dataset.mg; }
        }

        // Live TV opens on Channels, unless this person has already chosen something else.
        if (user && options.channels === '1' && localStorage.getItem(user + '-landing-livetv') === null) {
            localStorage.setItem(user + '-landing-livetv', 'channels');
        }
    }

    ['pushState', 'replaceState'].forEach(function (name) {
        var original = history[name];
        history[name] = function () {
            var result = original.apply(this, arguments);
            update();
            return result;
        };
    });
    addEventListener('popstate', update);
    addEventListener('hashchange', update);
    new MutationObserver(update).observe(root, { attributes: true, attributeFilter: ['data-theme'] });
    update();
})();
