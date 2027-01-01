# QA Automation & Chaos Engineering Platform

[![CI/CD Portfolio Pipeline](https://github.com/jorgerodriguezsaizhub/AutomatedTestingEcommerce/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/jorgerodriguezsaizhub/AutomatedTestingEcommerce/actions/workflows/ci-cd.yml)
[![Daily HealthCheck](https://github.com/jorgerodriguezsaizhub/AutomatedTestingEcommerce/actions/workflows/healthchecks.yml/badge.svg)](https://github.com/jorgerodriguezsaizhub/AutomatedTestingEcommerce/actions/workflows/healthchecks.yml)

[![Live Demo](https://img.shields.io/badge/Live_Demo-portfolio.jorlon.es-2f81f7?style=for-the-badge)](https://portfolio.jorlon.es/)
[![Target App](https://img.shields.io/badge/Target_App-fakeshop.jorlon.es-3fb950?style=for-the-badge)](https://fakeshop.jorlon.es/)

An interactive **QA Automation platform** self-hosted on Proxmox, pairing a real-time testing dashboard with a containerized target e-commerce application. Visitors can trigger live test suites inside ephemeral Docker containers, inject controlled backend faults on demand, and inspect real-time logs, Playwright reports, and k6 performance charts directly from the browser. The project demonstrates full-stack test coverage (unit, integration, E2E in TypeScript & C#, and performance testing) backed by zero-trust network isolation, automated CI/CD, and daily synthetic healthchecks.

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
| **Unit & Integration** | `xUnit`, `Moq`, `FluentAssertions`, `WebApplicationFactory` | Business logic and full API endpoint validation with mocked payment failures and isolated in-memory state | `docker compose run --rm unit-tests` |
| **E2E (TypeScript)** | `Playwright`, Page Object Model | End-to-end user journeys (login, search, catalogue, cart, checkout) with interactive HTML reports and failure traces | `docker compose run --rm e2e-ts` |
| **E2E (C# / .NET)** | `Playwright for .NET`, `.NET 10` | Cross-ecosystem E2E parity validating the same critical flows within the .NET stack using a mounted offline NuGet cache | `docker compose run --rm e2e-cs` |
| **Performance** | `k6` (JavaScript) | Smoke test (2 VUs, `p95 < 200ms`, `<1%` errors) and Spike test (50 VUs, `p95 < 500ms`, `<5%` errors) exporting JSON metrics for Chart.js | `docker compose run --rm k6 run /k6-tests/smoke-test.js` <br/><br/> `docker compose run --rm k6 run /k6-tests/spike-test.js` |
| **Infra & CI/CD** | `.NET 10`, `SignalR`, `Docker Compose`, `Proxmox`, `Cloudflare Tunnel`, `GitHub Actions` | Ephemeral container orchestration, real-time log streaming, automated deployments, and daily synthetic healthchecks | Self-hosted runner (`proxmox`) |

## Engineering Highlights

- **Zero-Trust Network Isolation:** The target store and test runners communicate exclusively over an internal net (`qa-internal-net`), blocking outbound internet access and isolating the host LAN. Public ingress is handled via Cloudflare Tunnel with edge rate limiting and zero exposed router ports.
- **Ephemeral & Hardened Test Runners:** Suites launch on demand as short-lived containers orchestrated through `docker.sock`, running as a non-root user with `shm_size: "1gb"` allocated to prevent Chromium shared-memory crashes in headless mode.
- **Controlled Chaos Engineering:** Fault-injection endpoints are gated behind an `X-Chaos-Key` header. Every execution wraps test runs in a `finally` block that automatically restores the store to a healthy state, even on crashes or failed assertions.
- **Intentional Shared-Instance Trade-Off & Concurrency Control:** Spinning up isolated target stacks per visitor would add unnecessary orchestration complexity and risk exhausting RAM/CPU on a single Proxmox host. Instead, the platform deliberately uses a single shared target store, serializing incoming test runs with `SemaphoreSlim` (paired with automatic state resets) to prevent collisions while streaming container stdout/stderr live to the browser via **SignalR** WebSockets.
- **Automated CI/CD & Synthetic Monitoring:** A self-hosted GitHub Actions runner on Proxmox drives automated builds, deployments, and daily scheduled healthchecks.


## Repository Structure

```text
AutomatedTestingEcommerce/
├── .github/
│   └── workflows/
│       ├── ci-cd.yml                # Build, deploy, and automated test pipeline
│       └── healthchecks.yml         # Scheduled daily checks
├── docs/
│   └── gifs/                        # Demo GIFs and visual assets
├── src/
│   ├── Ecommerce.Api/               # Target Fake Shop app + Chaos API endpoints
│   └── Portfolio.Api/               # .NET 10 dashboard backend, SignalR hub & Vanilla JS UI
├── tests/
│   ├── E2ETests/
│   │   ├── E2E-csharp/              # Playwright for .NET E2E suite with POM
│   │   └── E2E-ts/                  # Playwright for TypeScript suite with Page Object Model
│   ├── Ecommerce.Tests/
│   │   ├── IntegrationTests/        # API endpoint validation (WebApplicationFactory)
│   │   └── UnitTests/               # Business logic tests (xUnit, Moq, FluentAssertions)
│   └── Performance/                 # k6 smoke and spike test scripts
├── .env.example                     # Environment variables template
├── docker-compose.yml               # Multi-container orchestration & qa-internal-net
└── PortfolioQA.slnx                 # .NET solution file
```

## Running Locally

### Prerequisites

- [Docker](https://docs.docker.com/get-docker/) & Docker Compose v2
- Git
- *(Optional)* [.NET 10 SDK](https://dotnet.microsoft.com/) & [Node.js](https://nodejs.org/) — only required for local development outside Docker or pre-restoring `npm`/`NuGet` dependencies before running offline E2E suites.

### Setup & Launch

1. **Clone the repository:**
   ```bash
   git clone https://github.com/jorgerodriguezsaizhub/AutomatedTestingEcommerce.git
   cd AutomatedTestingEcommerce
   ```

2. **Configure environment variables:**
   Create a `.env` file in the project root with your local Chaos API key:
   ```env
   CHAOS_SECRET_KEY=your-local-secret-key
   ```
   *(Note: `CLOUDFLARE_TUNNEL_TOKEN` is only required for production ingress via `cloudflared`.)*

3. **Start the platform:**
   ```bash
   docker compose up -d --build ecommerce portfolio-api
   ```
   *(Note: `docker-compose.yml` uses `expose: "8080"` without binding host ports for Cloudflare Tunnel ingress. To access the dashboard at `http://localhost:8080` locally without a tunnel, map `ports: ["8080:8080"]` for `portfolio-api` in a `docker-compose.override.yml` file.)*

4. **Run individual test suites on demand:**
   ```bash
   # Unit & Integration tests
   docker compose run --rm unit-tests

   # E2E tests (TypeScript)
   docker compose run --rm e2e-ts

   # E2E tests (C# / .NET)
   docker compose run --rm e2e-cs

   # Smoke test (k6)
   docker compose run --rm k6 run /k6-tests/smoke-test.js

   # Spike test (k6)
   docker compose run --rm k6 run /k6-tests/spike-test.js
   ```

## Author

**Jorge Rodríguez Saiz** — Technical QA Engineer | Test Automation & SDET  
[Live Portfolio](https://portfolio.jorlon.es/) · [LinkedIn](https://linkedin.com/in/jorge-rodriguez-saiz/) · [Email](mailto:jorge.rodriguez.saiz@gmail.com)
