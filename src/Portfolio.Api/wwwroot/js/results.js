const k6Message = document.getElementById("k6-message");
const k6Buttons = document.querySelectorAll(".k6-btn");
let k6Chart = null;

const kpiRequests = document.getElementById("kpi-requests");
const kpiErrors = document.getElementById("kpi-errors");
const kpiLatency = document.getElementById("kpi-latency");

const reloadButton = document.getElementById("reload-btn");

let currentK6Type = "smoke";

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
    loadK6Results(currentK6Type);
});

loadK6Results(currentK6Type);