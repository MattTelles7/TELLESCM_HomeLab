const menuButton = document.querySelector(".nav-toggle");
const header = menuButton.closest("header");

menuButton.hidden = false;
menuButton.addEventListener("click", () => {
    const isOpen = menuButton.getAttribute("aria-expanded") === "true";
    menuButton.setAttribute("aria-expanded", String(!isOpen));
});

header.addEventListener("keydown", event => {
    if (event.key === "Escape" && menuButton.getAttribute("aria-expanded") === "true" && menuButton.offsetWidth > 0) {
        menuButton.setAttribute("aria-expanded", "false");
        menuButton.focus();
    }
});
