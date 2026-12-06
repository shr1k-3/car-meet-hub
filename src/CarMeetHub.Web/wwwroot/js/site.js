// CarMeetHub – general site scripts
(function () {
    'use strict';

    // Asks for confirmation before submitting forms marked with data-confirm="..."
    document.addEventListener('submit', function (event) {
        const form = event.target;
        const message = form.getAttribute && form.getAttribute('data-confirm');

        if (message && !window.confirm(message)) {
            event.preventDefault();
        }
    });

    // Auto-hide success alerts after a few seconds
    window.setTimeout(function () {
        document.querySelectorAll('.alert-success.alert-dismissible').forEach(function (alert) {
            if (window.bootstrap) {
                window.bootstrap.Alert.getOrCreateInstance(alert).close();
            }
        });
    }, 5000);
})();
