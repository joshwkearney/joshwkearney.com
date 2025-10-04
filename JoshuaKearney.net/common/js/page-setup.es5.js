"use strict";

$(function () {
    // Set the correct page height
    $("a").each(function () {
        $(this).attr("draggable", "false");
    });

    $('textarea').each(function () {
        $(this).elastic();
    });
});

