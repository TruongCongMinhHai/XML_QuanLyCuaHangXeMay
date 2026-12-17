// Bật/tắt sidebar trên màn hình nhỏ (< 992px).
(function () {
    var sidebar = document.getElementById("sidebar");
    var backdrop = document.getElementById("sidebarBackdrop");
    var toggle = document.getElementById("sidebarToggle");
    if (!sidebar || !backdrop || !toggle) {
        return;
    }

    function setOpen(open) {
        sidebar.classList.toggle("open", open);
        backdrop.classList.toggle("show", open);
    }

    toggle.addEventListener("click", function () {
        setOpen(!sidebar.classList.contains("open"));
    });
    backdrop.addEventListener("click", function () {
        setOpen(false);
    });
})();
