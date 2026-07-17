/* =====================================================================
   Sidebar colapsível — Villares Metals
   - Desktop: alterna entre expandida e mini (persistido em localStorage)
   - Mobile (<= 992px): off-canvas com backdrop
   - Submenus colapsáveis (accordion), abre automático no item ativo
   ===================================================================== */
(function () {
    "use strict";

    var body = document.body;
    var STORAGE_KEY = "villares.sidebar.collapsed";
    var MOBILE_BP = 992;

    function isMobile() { return window.innerWidth <= MOBILE_BP; }

    /* ---- Estado inicial (desktop) ---- */
    if (!isMobile() && localStorage.getItem(STORAGE_KEY) === "1") {
        body.classList.add("sidebar-collapsed");
    }

    /* ---- Botão de toggle na topbar ---- */
    var toggle = document.getElementById("sidebarToggle");
    if (toggle) {
        toggle.addEventListener("click", function () {
            if (isMobile()) {
                body.classList.toggle("sidebar-open");
            } else {
                body.classList.toggle("sidebar-collapsed");
                localStorage.setItem(STORAGE_KEY,
                    body.classList.contains("sidebar-collapsed") ? "1" : "0");
            }
        });
    }

    /* ---- Backdrop fecha no mobile ---- */
    var backdrop = document.getElementById("sidebarBackdrop");
    if (backdrop) {
        backdrop.addEventListener("click", function () {
            body.classList.remove("sidebar-open");
        });
    }

    /* ---- Submenus colapsáveis ---- */
    document.querySelectorAll("[data-submenu-toggle]").forEach(function (btn) {
        btn.addEventListener("click", function (e) {
            e.preventDefault();
            var item = btn.closest(".nav-item");
            if (!item) return;

            // No modo mini (desktop) expandir primeiro para mostrar submenu
            if (body.classList.contains("sidebar-collapsed") && !isMobile()) {
                body.classList.remove("sidebar-collapsed");
                localStorage.setItem(STORAGE_KEY, "0");
            }

            var wasOpen = item.classList.contains("open");
            // accordion: fecha os demais do mesmo nível
            var siblings = item.parentElement.querySelectorAll(":scope > .nav-item.open");
            siblings.forEach(function (s) { if (s !== item) s.classList.remove("open"); });
            item.classList.toggle("open", !wasOpen);
        });
    });

    /* ---- Abre automaticamente o submenu do item ativo ---- */
    var activeSub = document.querySelector(".nav-sub .nav-link.active");
    if (activeSub) {
        var parent = activeSub.closest(".nav-item.has-sub");
        if (parent) parent.classList.add("open");
    }

    /* ---- Fecha off-canvas ao navegar (mobile) ---- */
    document.querySelectorAll(".sidebar .nav-link:not([data-submenu-toggle])").forEach(function (link) {
        link.addEventListener("click", function () {
            if (isMobile()) body.classList.remove("sidebar-open");
        });
    });

    /* ---- Ao redimensionar, limpa estados incompatíveis ---- */
    var resizeTimer;
    window.addEventListener("resize", function () {
        clearTimeout(resizeTimer);
        resizeTimer = setTimeout(function () {
            if (isMobile()) {
                body.classList.remove("sidebar-collapsed");
            } else {
                body.classList.remove("sidebar-open");
                if (localStorage.getItem(STORAGE_KEY) === "1") {
                    body.classList.add("sidebar-collapsed");
                }
            }
        }, 150);
    });
})();
