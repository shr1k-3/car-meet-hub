// Client-side adapter for the custom [FutureDate] validation attribute.
// The attribute renders data-val-futuredate="message" on the input (see FutureDateAttribute.AddValidation).
(function ($) {
    'use strict';

    if (!$ || !$.validator || !$.validator.unobtrusive) {
        return;
    }

    $.validator.addMethod('futuredate', function (value, element) {
        if (this.optional(element)) {
            return true;
        }

        const date = new Date(value);
        return !isNaN(date.getTime()) && date > new Date();
    });

    $.validator.unobtrusive.adapters.addBool('futuredate');
})(window.jQuery);
