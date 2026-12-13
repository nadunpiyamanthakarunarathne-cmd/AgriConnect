::: {.title-page}
# AgriConnect {.unnumbered}

## A Service-Oriented Computing Solution for the Agricultural Sector

**CSE5203 - Service Oriented Computing**
Assessment PRAC1 - SOC based solution (100%)
School of Technologies - Academic Year 2026 - Semester 3

&nbsp;

| Team member | Role / service owned | Student ID |
|-------------------------|-------------------------------------------------------|--------------------|
| [Your name] | Administration (AdminService, Gateway, Admin.Web) | [st________] |
| [Member 2] | Farmer (FarmerService, Farmer.Web) | [st________] |
| [Member 3] | Supplier (SupplierService, Supplier.Web) | [st________] |
| [Member 4] | Agriculture Officer (OfficerService, Officer.Web) | [st________] |

&nbsp;

**Git repository:** [paste the repository URL here]

**Submitted by:** [your name], [student ID] - file name: `st________ CSE5203 PRAC1`
:::

# Contents {.unnumbered}

1. Software Requirements Specification (SRS) - Task 1
2. Service-Oriented Solution Design - Task 2
3. Implementation Summary - Task 3
4. Demonstration Plan - Task 4
5. Individual Report and Self-Reflection - Task 5
6. References

> **Note on authorship.** Sections 1, 2, 3 and 4 are the shared group deliverables (the Administration member has drafted the complete set; the other members contributed their own role requirements and diagrams). Section 5 is the individual report of the submitting member.

# 1. Software Requirements Specification (SRS)

## 1.1 Introduction

### 1.1.1 Purpose
This document specifies the requirements of **AgriConnect**, a digital platform that connects small-scale farmers with suppliers, buyers and government agriculture officers. It follows the structure recommended by IEEE Std 830-1998 (IEEE, 1998) and is the basis for the design, implementation and demonstration of the system.

### 1.1.2 Problem statement
Small-scale farmers currently communicate with suppliers, buyers and agriculture officers by telephone and physical visits. This causes delays in obtaining supplies, limits access to expert recommendations and reduces the chance of selling crops at competitive prices. AgriConnect replaces these fragmented channels with one integrated, service-oriented ecosystem.

### 1.1.3 Scope
The system provides: (a) supply requests and supplier quotations, (b) officer verification of requests, (c) farmer order confirmation and delivery tracking, (d) a crop-listing marketplace, and (e) administrative monitoring of users, transactions and platform activity. Payment processing, mobile applications and real-time chat are outside the scope of this prototype.

### 1.1.4 Definitions
| Term | Meaning |
|--------------------|--------------------------------------------------------------------------------|
| SOC / SOA | Service-oriented computing / service-oriented architecture |
| Microservice | Small, independently deployable service that owns its data |
| API Gateway | Single entry point that routes, authenticates and rate-limits client calls |
| JWT | JSON Web Token (Jones, Bradley and Sakimura, 2015) used for stateless authentication |
| RBAC | Role-based access control |
| LKR | Sri Lankan rupee |

## 1.2 Overall description

### 1.2.1 Product perspective
AgriConnect is a new, self-contained system composed of four business services (Farmer, Supplier, Officer, Admin), an API Gateway, and one web client per stakeholder. Each business service owns its own database (database-per-service) and exposes a REST/JSON API.

### 1.2.2 User classes
| User class | Description | Technical skill |
|--------------------|--------------------------------------------------|------------------------------|
| Farmer | Registered small-scale farmer; requests supplies, confirms orders, lists crops | Low - needs a simple, responsive UI |
| Supplier | Agricultural input supplier or crop buyer; quotes prices, delivers goods | Medium |
| Agriculture Officer | Government officer; verifies requests and gives recommendations | Medium |
| Administrator | Platform operator; manages accounts, monitors activity | High |

### 1.2.3 Operating environment and constraints
* All services and clients must be built with **.NET** technologies (assessment constraint) - ASP.NET Core 8 Web API and ASP.NET Core MVC.
* Every party must use its **own database** (assessment constraint) - SQLite files in the prototype; replaceable by SQL Server/PostgreSQL through EF Core without code changes in the business layer.
* The platform must work over modest rural internet connections; pages are server-rendered and light-weight.
* Source code is held in a shared Git repository.

### 1.2.4 Assumptions and dependencies
Users have a web browser and internet access. Farmers, suppliers and officers are pre-verified by the Administrator or the registration process. Delivery logistics and payments are handled outside the platform.

## 1.3 Functional requirements

Priority: **M** = must, **S** = should, **C** = could.

### 1.3.1 Farmer (FarmerService)
| ID | Requirement | Pri |
|--------|----------------------------------------------------------------------------------|------|
| FR-F01 | A farmer shall register (name, email, phone, region, password) and log in. | M |
| FR-F02 | A farmer shall submit a supply request with item name, quantity, delivery location and preferred date. | M |
| FR-F03 | A farmer shall view his/her requests and their current status. | M |
| FR-F04 | After officer approval, a farmer shall compare supplier quotations (price, stock, delivery estimate). | M |
| FR-F05 | A farmer shall select one quotation and confirm the order. | M |
| FR-F06 | A farmer shall track the delivery status of confirmed orders. | S |
| FR-F07 | A farmer shall create, edit and remove crop listings (crop, quantity, asking price, location). | M |
| FR-F08 | A farmer shall see inquiries from suppliers/buyers about listings. | S |
| FR-F09 | A farmer dashboard shall summarise open requests, orders, listings and inquiries. | M |

### 1.3.2 Supplier (SupplierService)
| ID | Requirement | Pri |
|--------|----------------------------------------------------------------------------------|------|
| FR-S01 | A supplier shall register and log in. | M |
| FR-S02 | A supplier shall manage inventory (add, update, remove items with price and stock). | M |
| FR-S03 | A supplier shall be notified of / browse open supply requests, filtered by region. | M |
| FR-S04 | A supplier shall submit a quotation (price, stock quantity, delivery estimate) for a request. | M |
| FR-S05 | A supplier shall see confirmed orders and update their delivery status (Pending, Dispatched, InTransit, Delivered). | M |
| FR-S06 | Confirming an order shall reduce the supplier's stock. | S |
| FR-S07 | A supplier shall browse crop listings and send an inquiry to a farmer. | S |
| FR-S08 | A supplier dashboard shall summarise stock, quotations, orders and deliveries. | M |

### 1.3.3 Agriculture Officer (OfficerService)
| ID | Requirement | Pri |
|--------|----------------------------------------------------------------------------------|------|
| FR-O01 | An officer shall log in with credentials issued by the platform. | M |
| FR-O02 | An officer shall see a queue of requests with quotations awaiting verification. | M |
| FR-O03 | The system shall run automatic compliance checks (quantity limits, permitted products, price reasonableness) and show the results. | S |
| FR-O04 | An officer shall approve or reject a request; a comment is mandatory for rejection. | M |
| FR-O05 | A decision shall be sent to the farmer and cannot be changed afterwards. | M |
| FR-O06 | An officer shall create recommendations (advice) for farmers. | S |
| FR-O07 | An officer shall view a compliance monitoring report. | S |
| FR-O08 | An officer dashboard shall summarise pending cases, decisions and compliance. | M |

### 1.3.4 Administration (AdminService) - requirements owned by the submitting member
| ID | Requirement | Pri |
|--------|----------------------------------------------------------------------------------|------|
| FR-A01 | An administrator shall log in with a username and password; the system issues a JWT with role Admin that expires after 60 minutes. | M |
| FR-A02 | The administrator shall list, search and filter user accounts by role, status, name, email or region, with pagination. | M |
| FR-A03 | The administrator shall view the details of an account. | M |
| FR-A04 | The administrator shall suspend an account; a reason is mandatory. | M |
| FR-A05 | The administrator shall re-activate a suspended account. | M |
| FR-A06 | Every administrator action shall be written to an audit log (who, what, target, details, time) in the same database transaction as the action. | M |
| FR-A07 | The system shall receive platform events from the other services through a secured internal endpoint and store them. | M |
| FR-A08 | A `UserRegistered` event shall automatically create or update the account registry entry. | M |
| FR-A09 | The administrator shall monitor transactions and activity, filterable by event type, source service and date range. | M |
| FR-A10 | The system shall provide analytics: users by role and region, requests, quotations, approval rate, confirmed orders and their value, crop listings, and activity of the last seven days. | M |
| FR-A11 | The system shall expose a status-check endpoint so other services can refuse suspended accounts. | M |
| FR-A12 | The administrator dashboard shall present KPI cards and charts of the analytics. | M |
| FR-A13 | The administrator shall export transactions as CSV. | C |
| FR-A14 | The system shall alert the administrator of unusual activity (e.g. many rejected requests). | C |

### 1.3.5 Platform-wide requirements
| ID | Requirement | Pri |
|--------|----------------------------------------------------------------------------------|------|
| FR-G01 | All client calls shall pass through the API Gateway, which routes by path. | M |
| FR-G02 | Protected routes shall require a valid JWT; access is restricted by role (RBAC). | M |
| FR-G03 | Every business service shall use its own database. | M |
| FR-G04 | Services shall report business events to the AdminService without blocking the business operation. | M |
| FR-G05 | All inputs shall be validated server-side and errors returned as JSON with an HTTP status code. | M |

## 1.4 Non-functional requirements

| ID | Category | Requirement | How it is measured / achieved |
|-------|-------------|---------------------------------------------|-----------------------------------|
| NFR-01 | Performance | 95% of read requests complete in under 500 ms with 100 concurrent users; dashboard loads in under 2 s. | Pagination (max 100 rows), indexed queries, AsNoTracking reads, load test with a tool such as k6 |
| NFR-02 | Scalability | Each service is stateless and can be scaled horizontally. | JWT instead of server sessions; database-per-service; gateway can balance several destinations |
| NFR-03 | Availability / resilience | Failure of one service must not stop the others; monitoring failures must not break business operations. | 5-second HTTP time-outs; event publishing swallows and logs errors; status check is fail-open |
| NFR-04 | Security | Passwords hashed (BCrypt); JWT validated at gateway and again at each service; internal endpoints need a service key; rate limit 120 requests/minute/IP; HTTPS in production. | Code review, OWASP Top 10 checklist (OWASP, 2021) |
| NFR-05 | Privacy and ethics | Collect only data needed for the service; never store plain-text passwords; keep an audit trail; comply with the Personal Data Protection Act No. 9 of 2022 of Sri Lanka and be ready for GDPR-style requirements for international users. | Data minimisation in DTOs; audit log |
| NFR-06 | Maintainability | Layered code (controller - service - data), interfaces and dependency injection, shared contracts library, unit tests for business rules, consistent Microsoft C# naming conventions. | Test project, code reviews through pull requests |
| NFR-07 | Usability | Responsive interface usable on a phone; clear status colours; maximum of three clicks to main functions. | Bootstrap layout, user testing |
| NFR-08 | Interoperability | All APIs are REST/JSON and documented with OpenAPI (Swagger). | Swagger UI per service |
| NFR-09 | Observability | Each service exposes `/health`; structured logging of failures. | ASP.NET Core logging, health endpoints |
| NFR-10 | Portability | Runs on Windows, Linux and macOS; can be containerised. | .NET 8, no OS-specific code, SQLite requires no server |

## 1.5 Data requirements
Each service owns its data: **FarmerDb** (farmers, supply requests, quotations received, orders, crop listings, inquiries), **SupplierDb** (suppliers, inventory, open requests, quotations, delivery orders), **OfficerDb** (officers, verification cases, case quotations, compliance checks, recommendations) and **AdminDb** (administrators, user account registry, platform events, audit log). Data needed by another service is passed in messages (see the API contract) and stored as a local copy - services never read each other's databases.

## 1.6 External interface requirements
* **User interface:** one ASP.NET Core MVC web application per stakeholder, calling the API only through the gateway.
* **Software interfaces:** REST/JSON over HTTP; JWT bearer authentication; `X-Service-Key` header for internal service-to-service calls.
* **Hardware:** none beyond a standard server and client browser.

## 1.7 Architectural style: selection and justification

### 1.7.1 Candidate styles
Four styles were evaluated against six weighted criteria derived from the case study and the assessment constraints (own database per party, four developers working in parallel, rural connectivity). The scores are the team's judgement on a 1-5 scale (5 = best) based on the literature (Newman, 2021; Richardson, 2018; Erl, 2005; Fowler and Lewis, 2014).

| Criterion | Weight | Monolith (layered) | SOA with central ESB | Microservices + API Gateway | Serverless (FaaS) |
|---|---|---|---|---|---|
| Performance (latency, throughput) | 20% | 4 | 2 | 3 | 3 |
| Scalability | 15% | 2 | 3 | 5 | 5 |
| Maintainability / modularity | 20% | 2 | 3 | 4 | 3 |
| Fault isolation / resilience | 15% | 1 | 3 | 5 | 4 |
| Team parallel work & per-party databases | 15% | 2 | 3 | 5 | 3 |
| Simplicity (build & operate) | 15% | 5 | 2 | 3 | 3 |
| **Weighted score (out of 5)** | 100% | **2.70** | **2.65** | **4.10** | **3.45** |

### 1.7.2 Decision: microservices behind an API Gateway
Microservices with an API Gateway scored highest (4.10 of 5). The reasons are:

**Performance.** A monolith is fastest because calls are in-process, and a central ESB adds a hop to every interaction. Microservices add network calls, but AgriConnect's workflow is human-paced (requests, quotations, approvals measured in minutes), so the extra latency of a few milliseconds is negligible. The expensive operations - dashboards and listings - read from the service's own database, avoid distributed joins, and are paginated. The gateway offers rate limiting and a single place for caching or compression if needed.

**Maintainability and modularity.** Each stakeholder's capability is a separate deployable unit with a small, well-defined contract. A change to the supplier inventory logic cannot break the officer's verification logic, and a bug is easier to localise. Shared concerns (DTOs, JWT validation, event publisher) are placed in one `Shared.Contracts` library to avoid duplicated code. The cost is the need for disciplined contracts and versioning, which the team manages with a written API contract and unit tests.

**Scalability and resilience.** Supply requests peak at planting seasons, while the admin dashboard has few users. Microservices allow only the busy services to be scaled. Fault isolation was demonstrated in the design: if the AdminService is down, farmers can still submit requests because event publishing is non-blocking and the account status check is fail-open (a deliberate availability-over-strictness trade-off for a rural user base).

**Fit with the assessment and the team.** The brief requires every party to have its own database, which is the defining data rule of microservices. Four members can build and test their services in parallel against an agreed contract.

**Why not the alternatives.** A *monolith* is simplest but couples all four stakeholders and shares one database, violating the assessment constraint. A *central-ESB SOA* centralises routing and transformation logic in a single heavy component and a single point of failure, which is more than a four-service system needs (Erl, 2005); the lightweight gateway keeps the benefits of service orientation (loose coupling, contracts, reuse) without that weight. *Serverless* functions suit sporadic jobs but make stateful workflows, local debugging and a unified .NET code base harder, and cold starts hurt interactive use; they remain an option for background tasks such as report generation.

### 1.7.3 Impact of emerging technologies
| Technology | Impact on AgriConnect | How the architecture accommodates it |
|-------------------------|-----------------------------------|----------------------------------------|
| Containers and orchestration (Docker, Kubernetes) | Consistent deployment and automatic scaling in peak seasons | Services are stateless with externalised configuration, so each can be containerised |
| Message brokers / event streaming (RabbitMQ, Kafka) | Reliable, asynchronous, replayable events; removes the need for direct HTTP callbacks | Event publishing sits behind `IAdminEventPublisher`; the HTTP implementation can be replaced by a broker without changing business code |
| AI and machine learning | Crop and fertiliser recommendations, demand and price forecasting, automatic compliance screening | The Officer recommendation capability and Admin analytics can consume a new "Prediction" service through the gateway |
| IoT and satellite data | Sensor data on soil moisture or weather could trigger supply requests automatically | A new ingestion service can publish the same events; no existing service must change |
| Edge / offline-first and mobile | Rural connectivity is intermittent | REST/JSON APIs are client-agnostic, so a progressive web app or mobile client can reuse them |
| Observability (OpenTelemetry) | End-to-end tracing across services | Gateway correlation ids and health endpoints are already in place |

### 1.7.4 Risks and trade-offs
Distributed systems bring **eventual consistency** (for example, the AdminService registry is updated a moment after a user registers), **operational complexity** (several processes to run) and **contract drift** between teams. Mitigations: idempotent event handling, a single written API contract kept in the repository, shared DTOs in `Shared.Contracts`, unit tests for business rules and a scripted start-up of all services. In production a broker with retry would replace the best-effort HTTP events, and RS256 asymmetric JWT keys would replace the shared symmetric key.


# 2. Service-Oriented Solution Design

## 2.1 Design overview and patterns
The solution is a set of REST services behind a single gateway. The following patterns and principles were applied (Richardson, 2018; Erl, 2005; Microsoft, 2023):

| Pattern / principle | Where it is applied |
|------------------------------|----------------------------------------------------------------------|
| **API Gateway** | `Gateway` (YARP) routes `/api/farmers/*`, `/api/suppliers/*`, `/api/officers/*`, `/api/admin/*`; validates JWT; rate-limits 120 requests/minute/IP |
| **Database per service** | FarmerDb, SupplierDb, OfficerDb, AdminDb - no shared tables |
| **Service contract / loose coupling** | `Shared.Contracts` holds DTOs, enums and message types; services depend on contracts, not on each other's code |
| **Event notification** | Services publish `PlatformEventDto` to AdminService (`POST /api/events`) |
| **Token-based security, RBAC** | JWT with `sub`, `name`, `role` claims; `[Authorize(Roles="Admin")]` |
| **Service-key authentication** | Internal endpoints require the `X-Service-Key` header and are not routed by the gateway |
| **Layered design + dependency injection** | Controller - Service (interface) - DbContext, registered in `Program.cs` |
| **Fail-open / timeout** | Event publishing and status checks use 5-second time-outs and never break the business operation |

## 2.2 System architecture (entire system)
![Figure 1: AgriConnect system architecture - clients, gateway, four microservices and their databases](01_system_architecture.png)

Clients never call a service directly. The gateway authenticates each request and forwards it to the owning service. Solid arrows between the business services are the workflow messages (request, quotation, decision); dashed arrows are monitoring events sent to the AdminService.

## 2.3 Stakeholder architecture diagrams
### 2.3.1 Administration (submitting member)
![Figure 2: Administration architecture - AdminService internals and its interactions](02_admin_architecture.png)

![Figure 3: AdminService component (layered) diagram](12_admin_component.png)

### 2.3.2 Farmer
![Figure 4: Farmer architecture](03_farmer_architecture.png)

### 2.3.3 Supplier
![Figure 5: Supplier architecture](04_supplier_architecture.png)

### 2.3.4 Agriculture Officer
![Figure 6: Agriculture Officer architecture](05_officer_architecture.png)

## 2.4 Additional design diagrams
![Figure 7: Administrator use cases](07_admin_usecase.png)

![Figure 8: AdminDb entity-relationship diagram](06_admin_er.png)

![Figure 9: Sequence diagram - supply request lifecycle across all services](09_seq_supply_lifecycle.png)

![Figure 10: Sequence diagram - administrator suspends an account](10_seq_admin_suspend.png)

![Figure 11: Sequence diagram - event ingestion and analytics](11_seq_event_ingest.png)

![Figure 12: Deployment diagram (development environment)](08_deployment.png)

## 2.5 Administration service design in detail

### 2.5.1 REST API
| Method | Path | Role / auth | Description |
|--------|--------------------------------|---------------|---------------------------------------------|
| POST | `/api/admin/login` | anonymous | Returns JWT (role Admin) |
| GET | `/api/admin/users` | Admin | Search users; filters `role`, `status`, `search`, `page`, `pageSize` |
| GET | `/api/admin/users/{id}` | Admin | Account details |
| PUT | `/api/admin/users/{id}/status` | Admin | Suspend (reason required) or activate; writes audit log |
| GET | `/api/admin/transactions` | Admin | Filter by `eventType`, `source`, `from`, `to` |
| GET | `/api/admin/audit-logs` | Admin | Administrator action history |
| GET | `/api/admin/analytics/summary` | Admin | KPIs and chart data |
| POST | `/api/events` | service key | Ingest a platform event |
| GET | `/api/users/status-check` | service key | Is this account active? |

Error handling uses standard status codes: 400 (validation / business rule), 401 (no or invalid credentials), 403 (wrong role), 404 (not found), 429 (rate limit), with a JSON body `{ "error": "..." }`.

### 2.5.2 Data design
`AdminUser` (credentials, BCrypt hash), `UserAccount` (registry of Farmer/Supplier/Officer accounts with status and suspension reason), `PlatformEvent` (every reported transaction or activity), `AuditLog` (immutable record of administrator actions). A unique index on (`Role`, `ExternalUserId`) makes event handling idempotent; indexes on `OccurredAt` and `EventType` support monitoring queries.

### 2.5.3 Key design decisions
1. **Registry through events.** The Administrator needs a user list, but account data belongs to other services. Instead of reading their databases, each service sends a `UserRegistered` event and AdminService maintains its own registry (event-carried state transfer).
2. **Atomic suspension and audit.** `AuditService.Record` only adds the entry to the unit of work; `UserAccountService` saves the status change and the audit entry in one `SaveChanges`, so one cannot exist without the other.
3. **Fail-open status check.** Services call `GET /api/users/status-check` when a user logs in or acts. If AdminService is unreachable the user is allowed, so an outage of the monitoring service does not stop farmers working. This trade-off is documented in the SRS (NFR-03).
4. **Security.** BCrypt password hashes; JWT validated at the gateway and again in each service (defence in depth); the internal endpoints are unreachable through the gateway; the shared secret is read from configuration, not from code.
5. **Testability.** Every responsibility has an interface (`IUserAccountService`, `IAuditService`, `IEventIngestionService`, `ITransactionService`, `IAnalyticsService`), so it can be unit-tested with an in-memory SQLite database.

### 2.5.4 Inter-service contract (summary)
The complete contract is in `docs/API_CONTRACT.md` in the repository. Workflow messages: Farmer to Supplier (`SupplyRequestMessage`), Supplier to Officer (`QuotationMessage`), Officer to Farmer (`RequestDecisionMessage`), Farmer to Supplier (`OrderMessage`), Supplier to Farmer (`DeliveryStatusMessage`). Event types: `UserRegistered`, `RequestSubmitted`, `QuotationCreated`, `RequestApproved`, `RequestRejected`, `OrderConfirmed`, `CropListed`, `DeliveryStatusUpdated`.

# 3. Implementation Summary

## 3.1 Technology stack
ASP.NET Core 8 (Web API and MVC), C# 12, Entity Framework Core 8 with SQLite, YARP reverse proxy 2.1, JWT bearer authentication, BCrypt.Net, Swashbuckle (OpenAPI), Bootstrap 5 and Chart.js for the dashboard, xUnit for tests.

## 3.2 Repository structure
```
AgriConnect/
  src/
    Shared.Contracts/   DTOs, enums, internal messages, JWT, service-key filter, event publisher
    Gateway/            YARP routing + JWT + rate limiting
    AdminService/       Controllers / Services / Data / Models   (own DB: admin.db)
    Admin.Web/          MVC dashboard: users, transactions, audit log, analytics
    AdminService.Tests/ xUnit tests of the business rules
    FarmerService/ SupplierService/ OfficerService/  (+ *.Web)   - other members
  docs/                 SRS, diagrams, API_CONTRACT.md
  README.md  setup.sh  run-all.sh
```

## 3.3 Coding standards and reusability
* Microsoft C# naming and layout conventions; nullable reference types enabled; one class per file.
* Thin controllers; business rules in services behind interfaces; constructor injection.
* Reuse: `Shared.Contracts` provides the JWT set-up (`AddAgriConnectJwt`), token creation (`TokenFactory`), the `[ServiceKeyAuthorize]` filter, `IAdminEventPublisher`, `AddPeerService` and all DTOs, so the other three services contain no copy of this code.
* Configuration (ports, keys, URLs) is in `appsettings.json`, not in code.
* Swagger documents every endpoint; unit tests cover event ingestion, validation, suspension with audit, status check and analytics.

## 3.4 Git workflow
Each member works on `feature/<role>` branches, commits small and often with meaningful messages, and merges into `main` through pull requests reviewed by another member. The commit history therefore shows every member's contribution.

## 3.5 How to run
```
./setup.sh                                   # once
dotnet run --project src/AdminService        # http://localhost:5004/swagger
dotnet run --project src/Gateway             # http://localhost:5000
dotnet run --project src/Admin.Web           # http://localhost:6004   (admin / Admin@123)
dotnet test src/AdminService.Tests
```

## 3.6 Evidence (insert before submitting)
> **[Insert screenshots here after running the system: (1) Admin login, (2) Dashboard with charts, (3) Users list with a suspended account, (4) Transactions filter, (5) Audit log, (6) Swagger UI of AdminService, (7) passing unit tests, (8) Git commit graph.]**

# 4. Demonstration Plan (Task 4)

## 4.1 Demo data
The AdminService seeds 11 users (6 farmers, 3 suppliers, 2 officers from Mullaitivu, Jaffna, Anuradhapura, Kandy and other regions), 24 supply requests at different workflow stages, quotations, decisions, orders and 8 crop listings spread over the last seven days, and one suspended account, so every dashboard shows meaningful data from the first start.

## 4.2 Running order (about 15 minutes)
| Min | Presenter | Content |
|--------|---------------|-----------------------------------------------------------------------------|
| 0-1 | Admin | Problem, architecture diagram (Figure 1), technology stack |
| 1-4 | Farmer | Register, submit a supply request, dashboard |
| 4-7 | Supplier | See the request, quote, inventory |
| 7-10 | Officer | Review request and quotations, compliance checks, approve |
| 10-12 | Farmer | Compare quotations, confirm order; Supplier updates delivery |
| 12-15 | Admin | Dashboard shows the new events, suspend an account (audit log), show that the suspended user is refused |

## 4.3 Questions the Administrator should be able to answer
1. Why microservices and a gateway instead of a monolith? What does it cost? (Section 1.7)
2. How does AdminService know who the users are without reading other databases? (event-carried state transfer)
3. What happens if AdminService is down? (non-blocking events, fail-open status check)
4. How is the API secured? (JWT, roles, BCrypt, service key, rate limit; internal endpoints not routed)
5. Why is the audit entry saved in the same transaction? (atomicity)
6. What would you change for production? (message broker, RS256 keys, HTTPS, SQL Server/PostgreSQL, containers, central logging)
7. Show how a new event type would be added. (add to `EventTypes`, publish from the service, no change to AdminService storage)

# 5. Individual Report and Self-Reflection (Task 5)

> **[DRAFT - edit so that it reflects your own experience, then delete this box. The marker looks for a genuine personal reflection.]**

**Student:** [Your name] - **ID:** [st________] - **Role:** Administration

**1. My contribution.** In the AgriConnect project I took responsibility for the Administration stakeholder. I designed and implemented the AdminService (ASP.NET Core 8 Web API with its own SQLite database), the API Gateway built with YARP, and the Admin.Web dashboard. The AdminService provides administrator login with JWT, account search, suspension and re-activation with a mandatory reason, an audit log, transaction monitoring and an analytics summary. I also created the Shared.Contracts library (DTOs, JWT set-up, service-key filter and event publisher) that the other three members reuse, wrote the written API contract, produced the system and administrator diagrams, and wrote unit tests for the business rules. In the group, I drafted the SRS and the architecture justification, which the others reviewed.

**2. How I applied module concepts.** The module's idea of loose coupling through contracts shaped everything. Because every party needs its own database, the AdminService could not read the Farmer, Supplier or Officer data, so I used events: each service sends a UserRegistered event and I keep my own registry. This is a practical example of database-per-service and event-carried state transfer. I applied the API Gateway pattern for routing, authentication and rate limiting, and defence in depth by validating the JWT again in each service. For quality attributes, I chose a non-blocking event publisher and a fail-open status check so that a failure in monitoring never stops a farmer from working; this was a conscious availability-over-strictness decision that I documented in the non-functional requirements.

**3. Challenges and how I handled them.** My service depends on the work of three teammates, so at the start I could not test anything. I solved this by agreeing the API contract first and by seeding realistic demo data and Swagger endpoints, which let me develop and demonstrate the AdminService independently. A technical challenge was that SQLite cannot sum decimal columns, so I stored order amounts as double. I learned that this is acceptable for a prototype, but that a production system should use a decimal type or integer cents to avoid rounding errors. Another challenge was keeping a suspension and its audit entry consistent; I solved it by adding both to one unit of work and saving once, and I wrote a test to prove it. [Add one real problem you faced with your team, for example merge conflicts, port clashes, or a misunderstanding about a message format, and how you solved it.]

**4. Critical self-reflection.** I learned that good service design is mostly about the boundaries and the agreements between teams, not about the code inside a single service. My first design had the AdminService calling the other services to collect data, which would have tightly coupled us and made the dashboard fail whenever one service was down. Changing to events was the most important improvement. Looking back, my solution still has weaknesses. HTTP events are best-effort, so an event can be lost if the AdminService is unavailable; a message broker such as RabbitMQ with retries and idempotency keys would remove this risk. The shared symmetric JWT key should be replaced by asymmetric RS256 keys, and I would add integration tests that run all services together and a continuous-integration pipeline, because I tested my service in isolation more than the whole workflow.

**5. What I will do differently.** In future projects I will agree contracts and the repository structure in the first week, write tests alongside the code instead of afterwards, commit smaller changes more often so the history shows the work clearly, and hold short weekly integration sessions with the team. I will also consider containers early so that every member runs the same environment. This project showed me how the ideas of service orientation - contracts, autonomy, reuse and composability - make a large system buildable by several people at once, and also how much discipline that requires.


# 6. References

Erl, T. (2005) *Service-Oriented Architecture: Concepts, Technology, and Design*. Upper Saddle River, NJ: Prentice Hall.

Fowler, M. and Lewis, J. (2014) *Microservices*. Available at: https://martinfowler.com/articles/microservices.html (Accessed: 12 December 2026).

IEEE (1998) *IEEE Std 830-1998: Recommended Practice for Software Requirements Specifications*. New York: IEEE.

Jones, M., Bradley, J. and Sakimura, N. (2015) *JSON Web Token (JWT)*, RFC 7519. Internet Engineering Task Force. Available at: https://www.rfc-editor.org/rfc/rfc7519 (Accessed: 12 December 2026).

Microsoft (2023) *.NET Microservices: Architecture for Containerized .NET Applications*. Available at: https://learn.microsoft.com/en-us/dotnet/architecture/microservices/ (Accessed: 12 December 2026).

Microsoft (2024) *YARP: Yet Another Reverse Proxy documentation*. Available at: https://microsoft.github.io/reverse-proxy/ (Accessed: 12 December 2026).

Newman, S. (2021) *Building Microservices: Designing Fine-Grained Systems*. 2nd edn. Sebastopol, CA: O'Reilly Media.

OWASP (2021) *OWASP Top 10:2021*. Available at: https://owasp.org/Top10/ (Accessed: 12 December 2026).

Parliament of Sri Lanka (2022) *Personal Data Protection Act, No. 9 of 2022*. Colombo: Government of Sri Lanka.

Richardson, C. (2018) *Microservices Patterns*. Shelter Island, NY: Manning Publications.

Sommerville, I. (2016) *Software Engineering*. 10th edn. Harlow: Pearson.
