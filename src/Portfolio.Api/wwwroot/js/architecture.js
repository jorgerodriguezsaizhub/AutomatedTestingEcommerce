const archTitle = document.getElementById("arch-title");
const archDescription = document.getElementById("arch-description");
const archRole = document.getElementById("arch-role");
const archHighlights = document.getElementById("arch-highlights");
const archTags = document.getElementById("arch-tags");
const archNodes = document.querySelectorAll(".arch-node");
const subtabButtons = document.querySelectorAll(".subtab-btn");
const subtabPanels = document.querySelectorAll(".subtab-panel");

let selectedNode = null;

const archDetails = {
    "general": {
        title: "System Overview",
        role: "Self-Hosted QA Automation & Chaos Engineering Platform",
        description: "Self-hosted Proxmox infrastructure completely isolated from personal homelab services. It pairs a containerized Fake E-commerce target with an interactive portfolio that executes real test suites on demand.",
        highlights: [
            "Zero-trust network segmentation separating public ingress (tunnel-exit-net) from internal test traffic (qa-internal-net).",
            "Combines live on-demand test execution, controlled bug injection, and automated CI/CD + daily monitoring.",
            "Runs full-stack automation (xUnit, dual Playwright TS/C#, and k6) inside ephemeral Docker containers."
        ],
        tags: ["Proxmox VE", "Docker Compose", ".NET 10", "Playwright", "k6", "GitHub Actions"]
    },
    "browser": {
        title: "Browser Client (SPA)",
        role: "Interactive QA Dashboard & Code Explorer",
        description: "Lightweight Vanilla JavaScript Single Page Application providing a live test runner console, a dual-language code viewer, and interactive performance charts.",
        highlights: [
            "Embeds Monaco Editor in read-only mode to switch instantaneously between TypeScript, C#, and JavaScript test implementations.",
            "Maintains a persistent SignalR WebSocket channel with automatic reconnection for real-time stdout/stderr log streaming.",
            "Renders k6 latency percentiles and error rates dynamically using Chart.js."
        ],
        tags: ["Vanilla JS", "Monaco Editor", "SignalR Client", "Chart.js", "REST / WebSockets"]
    },
    "cloudflare": {
        title: "Cloudflare Tunnel",
        role: "Zero-Trust Ingress & Edge Protection",
        description: "Outbound encrypted tunnel via cloudflared that exposes portfolio.jorlon.es and fakeshop.jorlon.es without opening a single inbound port on the home router.",
        highlights: [
            "Enforces edge Rate Limiting to protect the live test runner and backend API from abuse or automated flooding.",
            "Bridges external HTTPS/WebSocket traffic through tunnel-exit-net into the isolated qa-internal-net.",
            "Terminates TLS at the edge with managed certificates and zero direct exposure of the Proxmox host IP."
        ],
        tags: ["cloudflared", "Cloudflare Zero Trust", "Rate Limiting", "HTTPS / WebSocket", "Network Isolation"]
    },
    "github": {
        title: "GitHub Actions",
        role: "CI/CD Pipeline & Synthetic Monitoring",
        description: "Hosts two independent automation workflows: a push-triggered CI/CD deployment pipeline on main and a scheduled daily healthcheck that validates production.",
        highlights: [
            "Runs xUnit & integration tests on every push to main before authorizing automated container rebuilds and deployment.",
            "Executes a daily 08:00 UTC cronjob (Playwright TS, Playwright C#, and k6 Smoke Test) to detect regressions and latency drift.",
            "Uses concurrency groups with cancel-in-progress: false to prevent overlapping builds or corrupted container states."
        ],
        tags: ["GitHub Actions", "CI/CD", "Cron Schedule", "Concurrency Control", "workflow_dispatch"]
    },
    "portfolio": {
        title: "Portfolio API (.NET + SignalR)",
        role: "Orchestration & Real-Time Backend",
        description: "ASP.NET Core backend that bridges the web UI with the Docker daemon. It manages test lifecycles, streams container stdout/stderr in real time, and serves static test artifacts.",
        highlights: [
            "Serializes container executions via SemaphoreSlim(1, 1) to prevent resource exhaustion and report collisions.",
            "Streams live execution logs and runner state transitions over persistent SignalR WebSockets.",
            "Exposes a read-only Code Viewer API and serves Playwright HTML reports and k6 JSON summaries."],
        tags: [".NET 10", "ASP.NET Core", "SignalR", "Docker Socket", "SemaphoreSlim"] },
    "ecommerce": {
        title: "Fake Shop + Chaos API",
        role: "Isolated Target Application & Fault Injection",
        description: "Containerized .NET e-commerce application living exclusively inside qa-internal-net. Includes a Chaos API that injects deterministic failures on demand to prove test effectiveness.",
        highlights: [
            "Supports controlled fault modes (checkout-500, slow-products, empty-products) protected by an X-Chaos-Key secret header.",
            "Automatically restored to a healthy state inside a finally block once the test run finishes, even on unexpected failures.",
            "Covers core e-commerce business flows: authentication, catalogue browsing, search, cart management, and checkout."
        ],
        tags: [".NET 10", "Minimal API", "Chaos Engineering", "X-Chaos-Key", "qa-internal-net"]
    },
    "tests": {
        title: "Tests",
        role: "Isolated Multi-Layer Test Execution",
        description: "On-demand Docker containers running unit, integration, E2E, and performance suites against the internal target before self-destructing.",
        highlights: [
            "Unit & Integration suite built with xUnit, Moq, and FluentAssertions validating stock, payments, and API endpoints.",
            "Dual E2E suites in Playwright (TypeScript & C#) testing identical user journeys with 1GB shared memory for Chromium stability.",
            "Performance suites in k6 executing Smoke and Spike load profiles with strict p95 latency and error-rate thresholds."
        ],
        tags: ["Docker", "Playwright TS & C#", "xUnit / Moq", "k6"]
    },
    "runner": {
        title: "Self-Hosted GitHub Runner",
        role: "Automated Deployment & Execution Agent",
        description: "Linux runner registered as a systemd service inside Proxmox with the 'proxmox' label. Pulls jobs securely via outbound HTTPS without exposing any inbound ports.",
        highlights: [
            "Runs as non-root user with Docker group permissions and auto-starts on server reboot.",
            "Authenticates production git pulls using ephemeral, auto-masked GITHUB_TOKEN credentials.",
            "Executes both push-triggered CI/CD deployments and scheduled daily synthetic healthchecks."
        ],
        tags: ["GitHub Actions Runner", "systemd", "Linux", "Docker Compose", "Zero Inbound Ports"]
    },
    "storage": {
        title: "Persistent Storage",
        role: "Test Artifacts & Report Persistence",
        description: "Dedicated 2TB Proxmox storage volume bind-mounted across containers so test evidence survives after ephemeral runners are destroyed.",
        highlights: [
            "Persists Playwright HTML reports and interactive Trace Viewer zips generated by both live runs and daily cronjobs.",
            "Stores k6 JSON summaries (smoke-summary.json and spike-summary.json) consumed directly by the Portfolio API.",
            "Acts as the single source of truth for production code deployed by the GitHub Actions self-hosted runner."
        ],
        tags: ["Proxmox Storage", "Docker Bind Mounts", "Playwright Traces", "k6 JSON Artifacts"]
    },
};

subtabButtons.forEach(btn => {
    btn.addEventListener("click", () => {
        const target = btn.dataset.subtab;
        subtabButtons.forEach(b => {
            b.classList.toggle("active", b.dataset.subtab === target);
            
        });
        subtabPanels.forEach(p => {
            p.classList.toggle("active", p.id === target);
        });
        // Force Monaco Editor to recalculate its layout when switching from a hidden tab.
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
    archRole.textContent = info.role;
    archDescription.textContent = info.description;

    archHighlights.innerHTML = "";
    info.highlights.forEach(item => {
        const li = document.createElement("li");
        li.textContent = item;
        archHighlights.appendChild(li);
    });

    archTags.innerHTML = "";
    info.tags.forEach(item => {
        const span = document.createElement("span");
        span.className = "arch-tag";
        span.textContent = item;
        archTags.appendChild(span);
    });
}

renderArchInfo("general");