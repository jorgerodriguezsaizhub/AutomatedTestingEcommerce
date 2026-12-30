function showSection(sectionId) {
    document.querySelectorAll(".page-section").forEach(section => {
        section.classList.toggle("active", section.id === sectionId)
    });
    document.querySelectorAll(".nav-btn").forEach(btn => {
        btn.classList.toggle("active", btn.dataset.target === sectionId)
    });     
}

document.querySelectorAll(".nav-btn").forEach(btn => {
    btn.addEventListener("click", () => {
        window.location.hash = btn.dataset.target;
    })
});

document.querySelectorAll(".cta-btn[data-target]").forEach(btn => {
    btn.addEventListener("click", () => {
        window.location.hash = btn.dataset.target;
    })
});

function handleHashChange() {
    const locationHash = window.location.hash.slice(1) || "home";
    showSection(locationHash);
}

window.addEventListener("hashchange", handleHashChange);
handleHashChange();