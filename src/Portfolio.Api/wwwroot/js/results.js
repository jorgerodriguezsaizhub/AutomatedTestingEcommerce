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
const k6Buttons = document.querySelectorAll(".k6-btn");
let k6Chart = null;

const kpiRequests = document.getElementById("kpi-requests");
const kpiErrors = document.getElementById("kpi-errors");
const kpiLatency = document.getElementById("kpi-latency");

const reloadButton = document.getElementById("reload-btn");

let currentK6Type = "smoke";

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

async function loadK6Results(type) {
    const response = await fetch(`/api/results/k6/${type}`);

    if (response.status === 404) {
        k6Message.textContent = "No results yet. Run a " + type + " test first.";
        kpiRequests.textContent = "-";
        kpiErrors.textContent = "-";
        kpiLatency.textContent = "-";

        if (k6Chart !== null) {
            k6Chart.destroy();
            k6Chart = null;
        }
    }
    else if (response.status === 200) {
        k6Message.textContent = "";
        const data = await response.json();
        const duration = data.metrics.http_req_duration;

        kpiRequests.textContent = data.metrics.http_reqs.count;
        kpiErrors.textContent = ((data.metrics.http_req_failed.value ?? data.metrics.http_req_failed.rate ?? 0) * 100).toFixed(2) + "%"
        kpiLatency.textContent = duration["p(95)"].toFixed(2) + " ms"

        if (k6Chart) {
            k6Chart.destroy();
        }
        k6Chart = new Chart(document.getElementById("k6-chart"), {
            type: "bar",
            data: {
                labels: ["Avg", "Median", "p90", "p95", "Max"],
                datasets: [{
                    label: "Latency (ms)",
                    data: [duration.avg, duration.med, duration["p(90)"], duration["p(95)"], duration.max],
                    backgroundColor: "#2f81f7"
                }]
            },
            options: { responsive: true }
        });
    }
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