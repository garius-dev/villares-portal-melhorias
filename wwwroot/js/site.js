// Scripts globais do portal
(function () {
    // Auto-esconde mensagens de sucesso após 4s
    document.querySelectorAll("[data-autohide]").forEach(function (el) {
        setTimeout(function () {
            el.style.transition = "opacity .4s";
            el.style.opacity = "0";
            setTimeout(function () { el.style.display = "none"; }, 400);
        }, 4000);
    });
})();
