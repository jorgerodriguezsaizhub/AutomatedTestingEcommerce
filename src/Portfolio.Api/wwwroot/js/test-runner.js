const liveConsole = document.getElementById("live-console");
const currentStatusSpan = document.getElementById("runner-status");
const bugSelect = document.getElementById("bug-select");
const progressBar = document.getElementById("progress-bar");
const testSuiteButtons = document.querySelectorAll(".suite-btn");
const lastReportBtn = document.getElementById("last-report-button");

const connection = new signalR.HubConnectionBuilder().withUrl("/hubs/test-runner").withAutomaticReconnect().build();

connection.on("ReceiveLog", (line) => {
    liveConsole.textContent += line + "\n";
    liveConsole.scrollTop = liveConsole.scrollHeight;
});

connection.on("ReceiveStatus", (status) => {
    if (status === "Running") liveConsole.textContent = "";
    setRunningState(status);
    if (status === "Passed" || status === "Failed") loadK6Results(currentK6Type);
});

connection.start();

testSuiteButtons.forEach(btn => {
    btn.addEventListener("click", async () => {
        const suite = btn.dataset.suite;
        const bug = bugSelect.value;

        let url = `/api/runner/${suite}`;

        if (bug !== "none") {
            url += `?injectedBug=${bug}`;
        }

        const response = await fetch(url, {
            method: "POST"            
        });

        if (response.status === 409) {
            liveConsole.textContent += "\n" + "Error 409 Conflict";
        }
    });
})

function setRunningState(status) {
    currentStatusSpan.textContent = status;
    currentStatusSpan.className = "status-" + status.toLowerCase();

    const isRunning = status === "Running";
    progressBar.classList.toggle("active", isRunning);
    testSuiteButtons.forEach(btn => {
        btn.disabled = isRunning;
    });

    bugSelect.disabled = isRunning;

    if (status === "Passed" || status === "Failed") lastReportBtn.disabled = false;
    if (isRunning) lastReportBtn.disabled = true;
}

async function checkInitialStatus() {
    const response = await fetch("/api/runner/status");
    const data = await response.json();
    if (data.isRunning) setRunningState("Running");    
}

lastReportBtn.addEventListener("click", () => {
    window.open("/reports/e2e-ts/index.html", "_blank", "noopener,noreferrer");
})

checkInitialStatus();