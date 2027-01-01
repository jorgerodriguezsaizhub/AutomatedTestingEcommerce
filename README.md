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
    style Internal fill:#d2992215,stroke:#d29922,stroke-width:2px,stroke-dasharray: 5 5
```

## Test Coverage & Tech Stack

| Layer | Tools & Stack | Scope | Execution |
| :--- | :--- | :--- | :--- |
| **Unit & Integration** | `xUnit`, `Moq`, `FluentAssertions`, `WebApplicationFactory` | Business logic (`InMemoryStockService`, `DummyPaymentGateway`) and full API endpoint validation with mocked payment failures and isolated in-memory state | `docker compose run --rm unit-tests` |
| **E2E (TypeScript)** | `Playwright` (Node.js), Page Object Model | End-to-end user journeys (login, search, catalogue, cart, checkout) with interactive HTML reports and failure traces | `docker compose run --rm e2e-ts` |
| **E2E (C# / .NET)** | `Playwright for .NET`, `.NET 10` | Cross-ecosystem E2E parity validating the same critical flows within the .NET stack using a mounted offline NuGet cache | `docker compose run --rm e2e-cs` |
| **Performance** | `k6` (JavaScript) | Smoke test (2 VUs, `p95 < 200ms`, `<1%` errors) and Spike test (50 VUs, `p95 < 500ms`, `<5%` errors) exporting JSON metrics for Chart.js | `docker compose run --rm k6` |
| **Infra & CI/CD** | `.NET 10`, `SignalR`, `Docker Compose`, `Proxmox`, `Cloudflare Tunnel`, `GitHub Actions` | Ephemeral container orchestration, real-time log streaming, automated deployments, and daily synthetic healthchecks | Self-hosted runner (`proxmox`) |

## Engineering Highlights

- **Zero-Trust Network Isolation:** The target store and test runners communicate exclusively over `qa-internal-net` (`internal: true`), blocking outbound internet access and isolating the host LAN. Public ingress is handled via `cloudflared` (Cloudflare Tunnel) with edge rate limiting and zero exposed router ports.
- **Ephemeral & Hardened Test Runners:** Suites launch on demand as short-lived containers orchestrated through `docker.sock`, running as a non-root user (`1000:1000`) with `shm_size: "1gb"` allocated to prevent Chromium shared-memory crashes in headless mode.
- **Controlled Chaos Engineering:** Fault-injection endpoints (`checkout-500`, `slow-products`, `empty-products`) are gated behind an `X-Chaos-Key` header. Every execution wraps test runs in a `finally` block that automatically restores the store to a healthy state, even on crashes or failed assertions.
- **Concurrency Control & Real-Time Observability:** Incoming test requests are serialized with `SemaphoreSlim` to prevent state collisions on the shared target store, while container stdout/stderr streams live to the browser over **SignalR** WebSockets.
- **Automated CI/CD & Synthetic Monitoring:** A self-hosted GitHub Actions runner (`systemd`) on Proxmox drives automated builds, deployments, and daily scheduled healthchecks, paired with `Cache-Control: no-cache` and `ETag` revalidation to avoid stale frontend assets behind Cloudflare.
