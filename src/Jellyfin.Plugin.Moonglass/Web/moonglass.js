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

    function update() {
        var admin = /^#\/?(dashboard|configurationpage|metadata)\b/.test(location.hash);
        var user = userId();

        root.classList.toggle('mg-admin', admin && options.admin === '1');

        if (theme) {
            // Respect "Disable server-provided custom CSS code" in a person's Display settings.
            var off = user && localStorage.getItem(user + '-disableCustomCss') === 'true';
            theme.media = off || (admin && options.admin !== '1') ? 'not all' : 'all';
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
    update();
})();
