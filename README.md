# QA Automation & Chaos Engineering Platform

[![CI/CD Portfolio Pipeline](https://github.com/jorgerodriguezsaizhub/AutomatedTestingEcommerce/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/jorgerodriguezsaizhub/AutomatedTestingEcommerce/actions/workflows/ci-cd.yml)
[![Daily HealthCheck](https://github.com/jorgerodriguezsaizhub/AutomatedTestingEcommerce/actions/workflows/healthchecks.yml/badge.svg)](https://github.com/jorgerodriguezsaizhub/AutomatedTestingEcommerce/actions/workflows/healthchecks.yml)

[![Live Demo](https://img.shields.io/badge/Live_Demo-portfolio.jorlon.es-2f81f7?style=for-the-badge)](https://portfolio.jorlon.es/)
[![Target App](https://img.shields.io/badge/Target_App-fakeshop.jorlon.es-3fb950?style=for-the-badge)](https://fakeshop.jorlon.es/)

An interactive **QA Automation & Chaos Engineering platform** self-hosted on Proxmox, pairing a real-time testing dashboard with a containerized target e-commerce application. Visitors can trigger live test suites inside ephemeral Docker containers, inject controlled backend faults on demand, and inspect real-time logs, Playwright reports, and k6 performance charts directly from the browser. The project demonstrates full-stack test coverage (unit, integration, dual E2E in TypeScript & C#, and performance testing) backed by zero-trust network isolation, automated CI/CD, and daily synthetic healthchecks.

## Demo

![Live Test Runner streaming SignalR logs](docs/gifs/live-runner.gif)

## Architecture

```mermaid
flowchart TD
    Browser["<b>Browser</b><br/>HTTPS / WebSockets"] --> Cloudflare["<b>Cloudflare Tunnel</b><br/>cloudflared + Rate Limit"]
    GitHub["<b>GitHub Actions</b><br/>CI/CD + Daily Cron"]

    subgraph Proxmox ["Private Cloud Infrastructure - Proxmox"]
        Portfolio["<b>Portfolio API (.NET + SignalR)</b><br/>Connected to docker.sock"]
        Runner["<b>Self-Hosted Runner</b><br/>systemd · label: proxmox"]

        subgraph Internal ["qa-internal-net (Internal Net)"]
            FakeShop["<b>Fake Shop + Chaos API</b><br/>Target App (.NET)"] <--> Tests["<b>Test Containers</b><br/>xUnit · Playwright · k6"]
        end

        Storage[("<b>Persistent Storage</b><br/>Playwright Reports · Traces · k6 JSON")]
    end

    Cloudflare --> Portfolio
    GitHub --> Runner
    Portfolio --> Internal
    Runner --> Internal
    Internal --> Storage

    style Proxmox fill:transparent,stroke:#58a6ff,stroke-width:2px,stroke-dasharray: 5 5
    style Internal fill:rgba(210,153,34,0.06),stroke:#d29922,stroke-width:2px,stroke-dasharray: 5 5
    ```
