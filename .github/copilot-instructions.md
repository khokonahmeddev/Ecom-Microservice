## Copilot / AI agent quick instructions for this repository

Objective: Help an AI coding agent be immediately productive in the Ecom-Microservice mono-repo by describing the architecture, common workflows, conventions, integration points, and a few concrete examples.

1) Big-picture architecture
- This repo is a polyglot microservices demo. Major components (folders) you should know:
  - `api-gateway/` — Spring Cloud Gateway (Spring Boot, Gradle Kotlin DSL). See `api-gateway/application.yml` for route mappings.
  - `eureka-server/` — Spring Cloud Eureka service discovery (Gradle). See `eureka-server/build.gradle.kts`.
  - `inventory/` — a Spring Boot microservice (Dockerfile present). Registers to Eureka and talks to RabbitMQ and an on-disk SQLite (see `docker-compose.yml`).
  - `orders/` — a minimal .NET orders service (see `Program.cs`). Uses EF Core (SQLite) and publishes messages to RabbitMQ.
  - `customer-service/`, `product-service/`, `email-service/` — Laravel (PHP) services (each contains `composer.json`, `phpunit.xml`, and a `Dockerfile`). These are separate services that integrate via HTTP/RabbitMQ.

2) How services integrate (key flows & why)
- Service discovery: Eureka is the central registry. The API Gateway uses Eureka's logical names (e.g., `lb://inventory`, `lb://orders`) to route requests. See `api-gateway/application.yml` where `/inventory/**` -> `lb://inventory` and `/orders/**` -> `lb://orders`.
- Messaging: RabbitMQ is the primary async transport. `docker-compose.yml` defines a `rabbitmq` service. Inventory/Orders services read host config via environment variables (`SPRING_RABBITMQ_HOST` for Spring services, `RabbitMQ__Host` for .NET).
- Persistence: Lightweight SQLite files are used for demo persistence. Volumes mount `./inventory/data` and `./MicroEcom.Orders/data` in `docker-compose.yml`.

3) Quick start (run the full stack locally)
 - From repo root (preferred for full system integration):

```bash
docker-compose up --build
```

- Why: the Compose file wires RabbitMQ, Eureka, the gateway, inventory, and the orders service with healthchecks and volumes. This is the fastest way to run an integrated environment.

4) Per-service dev/build notes (concrete commands you can run locally)
- Java / Spring services (`api-gateway`, `eureka-server`, `inventory`):

```bash
cd api-gateway
./gradlew build          # builds the gateway
./gradlew bootRun        # run locally without Docker

# Run tests
./gradlew test
```

- .NET Orders service (`MicroEcom.Orders`):

```bash
cd orders
dotnet build
dotnet run               # honors env vars like RabbitMQ__Host / ConnectionStrings__DefaultConnection
dotnet test              # if there are tests
```

- Laravel services (`customer-service`, `product-service`, `email-service`):

```bash
cd customer-service
composer install
cp .env.example .env     # adjust DB / queue settings
php artisan key:generate
php artisan migrate      # if migrations exist
vendor/bin/phpunit -c phpunit.xml
```

Note: these Laravel READMEs are the default Laravel template; verify service-specific env keys in `config/*.php` or `bootstrap/app.php` when changing config.

5) Environment variables and conventions observed in the repo
- Spring services use `SPRING_` and `SPRING_CLOUD_EUREKA_CLIENT_SERVICEURL_DEFAULTZONE` (see `docker-compose.yml` and `api-gateway/application.yml`).
- RabbitMQ host names:
  - Spring: `SPRING_RABBITMQ_HOST` (inventory service)
  - .NET: `RabbitMQ__Host` (orders service — Program.cs reads this to publish messages)
- .NET connection string for SQLite is provided via `ConnectionStrings__DefaultConnection` in the Compose file (mapped to `/data/orders.db`).

6) Healthchecks & orchestration patterns
- `docker-compose.yml` includes healthchecks for RabbitMQ and Eureka and uses `depends_on` with `condition: service_healthy` for ordering. Respect these when authoring container changes to avoid flapping start-up.

7) Gateway routing examples (useful snippet to mirror behavior)
- From `api-gateway/application.yml`:

```yaml
spring:
  cloud:
    gateway:
      routes:
        - id: inventory-service
          uri: lb://inventory
          predicates:
           - Path=/inventory/**
```

When adding services, register the service name with Eureka and add a gateway route pointing to `lb://<service-name>`.

8) Files and locations to inspect first for most tasks
- `docker-compose.yml` — system composition, env vars, volumes, healthchecks
- `api-gateway/application.yml` — route mappings and Eureka client config
- `eureka-server/build.gradle.kts` — Eureka server implementation (Spring Cloud)
- `MicroEcom.Orders/Program.cs` — orders service endpoints, EF migrations, and RabbitMQ publishing example
- `inventory/` — Spring Boot inventory service (Dockerfile + `data/` volume)
- `*/phpunit.xml` and `composer.json` inside each Laravel service — test and dependency entry points

9) What agents should avoid or check before changing
- Avoid changing container names, network name (`microecom-net`), or the healthcheck endpoints unless updating Compose and Dockerfiles together.
- When modifying messaging contracts (routing keys, exchange names), update both publisher (Orders) and expected consumer(s) and also update any README or tests.

10) Quick checklist for PRs that touch infra or integration
- Update `docker-compose.yml` and verify `docker-compose up --build` still completes and healthchecks pass.
- Add or update unit tests for modified services and run `./gradlew test` or `dotnet test` or `vendor/bin/phpunit` as appropriate.

If anything here is unclear or you want more detail (for example: precise Laravel env keys, database migration commands for each service, or the gateway’s routing tests), tell me which area to expand and I will iterate the doc.
