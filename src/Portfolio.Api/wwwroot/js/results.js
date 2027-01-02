const e2eSummary = document.getElementById("e2e-summary");
const e2eMessage = document.getElementById("e2e-message");
const e2eStatusBadge = document.getElementById("e2e-status-badge");
const e2ePassed = document.getElementById("e2e-passed");
const e2eFailed = document.getElementById("e2e-failed");
const e2eDuration = document.getElementById("e2e-duration");
const e2ePassRate = document.getElementById("e2e-pass-rate");
const e2eBarFill = document.getElementById("e2e-bar-fill");
const e2eSpecsGrid = document.getElementById("e2e-specs-grid");

const k6Message = document.getElementById("k6-message");
const k6ChartsWrapper = document.getElementById("k6-charts-wrapper");
const k6Buttons = document.querySelectorAll(".k6-btn");
const reloadButton = document.getElementById("reload-btn");

const kpiRequests = document.getElementById("kpi-requests");
const kpiRps = document.getElementById("kpi-rps");
const kpiErrors = document.getElementById("kpi-errors");
const kpiLatency = document.getElementById("kpi-latency");

let k6DurationChart = null;
let k6ReliabilityChart = null;
let k6PhasesChart = null;
let currentK6Type = "smoke";

const chartGridColor = "rgba(48, 54, 61, 0.55)";
const chartTickColor = "#8b949e";
const chartFont = { family: "'JetBrains Mono', monospace", size: 11 };

async function loadE2EResults() {
    const response = await fetch("/api/results/e2e-ts");

    if (response.status === 404) {
        e2eSummary.hidden = true;
        e2eMessage.textContent = "No E2E summary yet. Run the E2E TS suite to populate highlights.";
        return;
    }

    if (!response.ok) return;

    const data = await response.json();
    e2eMessage.textContent = "";
    e2eSummary.hidden = false;

    const hasFailures = data.failed > 0;
    const passRate = data.total > 0 ? Math.round((data.passed / data.total) * 100) : 0;

    e2eStatusBadge.classList.toggle("has-failures", hasFailures);
    e2ePassed.textContent = `${data.passed} Passed`;
    e2eFailed.textContent = `${data.failed} Failed`;
    e2eFailed.hidden = !hasFailures;
    e2eDuration.textContent = `${(data.durationMs / 1000).toFixed(1)}s`;
    e2ePassRate.textContent = `${passRate}% passed`;

    e2eBarFill.style.width = `${passRate}%`;
    e2eBarFill.classList.toggle("has-failures", hasFailures);

    e2eSpecsGrid.replaceChildren();
    data.specs.forEach(spec => {
        const card = document.createElement("div");
        card.className = `spec-card ${spec.failed > 0 ? "spec-failed" : ""}`;

        const top = document.createElement("div");
        top.className = "spec-top";

        const name = document.createElement("span");
        name.textContent = spec.file;

        const count = document.createElement("span");
        count.className = "spec-count";
        count.textContent = `${spec.passed}/${spec.total}`;

        top.append(name, count);
        card.appendChild(top);

        if (spec.failedTests && spec.failedTests.length > 0) {
            const list = document.createElement("ul");
            list.className = "spec-failures";
            spec.failedTests.forEach(title => {
                const li = document.createElement("li");
                li.textContent = title;
                list.appendChild(li);
            });
            card.appendChild(list);
        }

        e2eSpecsGrid.appendChild(card);
    });
}

function destroyK6Charts() {
    [k6DurationChart, k6ReliabilityChart, k6PhasesChart].forEach(chart => {
        if (chart) chart.destroy();
    });
    k6DurationChart = null;
    k6ReliabilityChart = null;
    k6PhasesChart = null;
}

async function loadK6Results(type) {
    const response = await fetch(`/api/results/k6/${type}`);

    if (response.status === 404) {
        k6Message.textContent = `No results yet. Run a ${type} test first.`;
        k6ChartsWrapper.hidden = true;
        kpiRequests.textContent = "-";
        kpiRps.textContent = "-";
        kpiErrors.textContent = "-";
        kpiLatency.textContent = "-";
        kpiErrors.className = "kpi-value";
        kpiLatency.className = "kpi-value";
        destroyK6Charts();
        return;
    }

    if (!response.ok) return;

    k6Message.textContent = "";
    k6ChartsWrapper.hidden = false;

    const data = await response.json();
    const m = data.metrics;
    const duration = m.http_req_duration;
    const totalReqs = m.http_reqs?.count ?? 0;
    const rps = m.http_reqs?.rate ?? 0;
    const errorRate = m.http_req_failed?.value ?? m.http_req_failed?.rate ?? 0;
    const errorPct = errorRate * 100;
    const p95 = duration?.["p(95)"] ?? 0;

    kpiRequests.textContent = totalReqs.toLocaleString();
    kpiRps.textContent = `${rps.toFixed(1)} req/s`;
    kpiErrors.textContent = `${errorPct.toFixed(2)}%`;
    kpiLatency.textContent = `${p95.toFixed(2)} ms`;

    kpiErrors.className = `kpi-value ${errorPct === 0 ? "kpi-ok" : errorPct < 1 ? "kpi-warn" : "kpi-bad"}`;
    kpiLatency.className = `kpi-value ${p95 < 200 ? "kpi-accent" : "kpi-warn"}`;

    destroyK6Charts();

    k6DurationChart = new Chart(document.getElementById("k6-chart"), {
        type: "bar",
        data: {
            labels: ["Min", "Avg", "Median (p50)", "p90", "p95", "Max"],
            datasets: [{
                label: "Duration (ms)",
                data: [
                    duration.min ?? 0,
                    duration.avg ?? 0,
                    duration.med ?? 0,
                    duration["p(90)"] ?? 0,
                    p95,
                    duration.max ?? 0
                ],
                backgroundColor: "rgba(47, 129, 247, 0.28)",
                borderColor: "#58a6ff",
                borderWidth: 2,
                borderRadius: 6
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: false } },
            scales: {
                x: { grid: { display: false }, ticks: { color: chartTickColor, font: chartFont } },
                y: { beginAtZero: true, grid: { color: chartGridColor }, ticks: { color: chartTickColor, font: chartFont } }
            }
        }
    });

    const failedCount = Math.round(totalReqs * errorRate);
    const okCount = Math.max(0, totalReqs - failedCount);

    k6ReliabilityChart = new Chart(document.getElementById("k6-reliability-chart"), {
        type: "doughnut",
        data: {
            labels: ["Passed (2xx/3xx)", "Failed (4xx/5xx)"],
            datasets: [{
                data: [okCount, failedCount],
                backgroundColor: ["rgba(63, 185, 80, 0.75)", "rgba(248, 81, 73, 0.8)"],
                borderColor: ["#3fb950", "#f85149"],
                borderWidth: 2,
                hoverOffset: 6
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            cutout: "66%",
            plugins: {
                legend: {
                    position: "bottom",
                    labels: { color: "#e6edf3", font: chartFont, padding: 16 }
                }
            }
        }
    });

    k6PhasesChart = new Chart(document.getElementById("k6-phases-chart"), {
        type: "bar",
        data: {
            labels: ["Waiting (TTFB)", "Receiving", "Sending", "Connecting", "Blocked"],
            datasets: [{
                label: "Avg (ms)",
                data: [
                    m.http_req_waiting?.avg ?? 0,
                    m.http_req_receiving?.avg ?? 0,
                    m.http_req_sending?.avg ?? 0,
                    m.http_req_connecting?.avg ?? 0,
                    m.http_req_blocked?.avg ?? 0
                ],
                backgroundColor: [
                    "rgba(88, 166, 255, 0.35)",
                    "rgba(63, 185, 80, 0.35)",
                    "rgba(240, 180, 41, 0.35)",
                    "rgba(163, 113, 247, 0.35)",
                    "rgba(139, 148, 158, 0.35)"
                ],
                borderColor: ["#58a6ff", "#3fb950", "#f0b429", "#a371f7", "#8b949e"],
                borderWidth: 1.5,
                borderRadius: 6
            }]
        },
        options: {
            indexAxis: "y",
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: false } },
            scales: {
                x: { beginAtZero: true, grid: { color: chartGridColor }, ticks: { color: chartTickColor, font: chartFont } },
                y: { grid: { display: false }, ticks: { color: chartTickColor, font: chartFont } }
            }
        }
    });
}

k6Buttons.forEach(btn => {
    btn.addEventListener("click", () => {
        currentK6Type = btn.dataset.k6
        k6Buttons.forEach(b => {
            b.classList.toggle("active", b.dataset.k6 === currentK6Type);
        });

        loadK6Results(currentK6Type);
    })
});

reloadButton.addEventListener("click", () => {
    loadE2EResults();
    loadK6Results(currentK6Type);
});

loadE2EResults();
loadK6Results(currentK6Type);