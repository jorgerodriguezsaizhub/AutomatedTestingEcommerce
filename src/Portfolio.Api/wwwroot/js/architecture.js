const archTitle = document.getElementById("arch-title");
const archDescription = document.getElementById("arch-description");
const archNodes = document.querySelectorAll(".arch-node");
const subtabBtn = document.querySelectorAll(".subtab-btn");
const subtabPanel = document.querySelectorAll(".subtab-panel");

let selectedNode = null;

const archDetails = {
    "general": { title: "General", description: "Autohosted Proxmox platform. It isolates the testing environment from the rest of services. It both hosts a Fake Ecommerce created to have a testing environment and this portfolio website where tests can be executed live." },
    "browser": { title: "Browser", description: "SPA in JS with Monaco Editor for Code viewing and Chart.js for Performance tracking. It takes the REST API and holds a persistent WebSocket channel with SignalR for tracking live Logs" },
    "cloudflare": { title: "CloudFlare", description: "Encrypted tunnel with Cloudflare, avoiding open ports and with Rate Limit active to protect from attacks. Bridge is controlled by a private network qa-internal-net and communicates with cloudflare with tunnel-exit-net"},
    "portfolio": { title: "Portfolio Web", description: "ASP.NET Core backend that orchestrates ephemeral containers with docker, controls concurrency with Semaphore and handles static reports and metrics." },
    "ecommerce": { title: "Fake Shop", description: "Target application isolated in qa-internal-net with a Chaos API protected with secret key that allows to inject controlled bugs into tests." },
    "tests": { title: "Tests", description: "Ephemeral containers with Docker for xUnit, Playwright and K6 that auto-destroy after being completed while leaving their reports in the designated storage." }
};

subtabBtn.forEach(btn => {
    btn.addEventListener("click", () => {
        const target = btn.dataset.subtab;
        subtabBtn.forEach(b => {
            b.classList.toggle("active", b.dataset.subtab === target);
            
        });
        subtabPanel.forEach(p => {
            p.classList.toggle("active", p.id === target);
        });

        window.dispatchEvent(new Event("resize"));
    });
});

archNodes.forEach(btn => {
    btn.addEventListener("click", () => {
        if (selectedNode === btn.dataset.node) {
            selectedNode = null;
        }
        else {
            selectedNode = btn.dataset.node;
        }

        archNodes.forEach(b => {
            b.classList.toggle("active", b.dataset.node === selectedNode);
        });
        renderArchInfo(selectedNode ?? "general");
    });
});

function renderArchInfo(nodeKey) {
    const info = archDetails[nodeKey] ?? archDetails.general;
    archTitle.textContent = info.title;
    archDescription.textContent = info.description;
}

renderArchInfo("general");