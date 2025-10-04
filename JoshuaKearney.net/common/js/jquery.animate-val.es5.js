"use strict";

(function ($) {
    $.fn.animateHtml = function (val, time) {
        this.fadeOut(time / 2, function () {
            $(this).html(val).fadeIn(time / 2);
        });
        return this;
    };

    $.fn.animateVal = function (v, time) {
        this.fadeOut(time / 2, function () {
            $(this).val(v).fadeIn(time / 2);
        });
        return this;
    };
})(jQuery);

