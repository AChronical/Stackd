// AC 991786295
// Cursor spotlight: tells CSS where the mouse is inside the hovered element
// by setting --mx / --my on it. site.css draws the glow + squares at that spot.
// Without this script the effect simply centres itself, so nothing breaks.
// Keep this list the same as the SPOTLIGHT selectors in site.css.
const SPOTLIGHT = ".card, .btn, .site-nav .nav-link, .site-nav .navbar-brand, .hero-visual";

document.addEventListener("pointermove", (e) => {
    const el = e.target.closest(SPOTLIGHT);
    if (!el) return;
    const box = el.getBoundingClientRect();
    el.style.setProperty("--mx", `${e.clientX - box.left}px`);
    el.style.setProperty("--my", `${e.clientY - box.top}px`);
}, { passive: true });
