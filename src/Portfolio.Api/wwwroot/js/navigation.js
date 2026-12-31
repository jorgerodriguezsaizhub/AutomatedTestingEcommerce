const pageSection = document.querySelectorAll(".page-section");
const navButton = document.querySelectorAll(".nav-btn");

function showSection(sectionId) {
    pageSection.forEach(section => {
        section.classList.toggle("active", section.id === sectionId)
    });
    navButton.forEach(btn => {
        btn.classList.toggle("active", btn.dataset.target === sectionId)
    });     
}

navButton.forEach(btn => {
    btn.addEventListener("click", () => {
        window.location.hash = btn.dataset.target;
    });
});

document.querySelectorAll(".cta-btn[data-target]").forEach(btn => {
    btn.addEventListener("click", () => {
        window.location.hash = btn.dataset.target;
    });
});

function handleHashChange() {
    const locationHash = window.location.hash.slice(1) || "home";
    const targetSection = document.getElementById(locationHash) ? locationHash : "home";
    showSection(targetSection);
}

window.addEventListener("hashchange", handleHashChange);
handleHashChange();