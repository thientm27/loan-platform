# Loan Platform – Architecture

An event-driven microservices platform for consumer loans: application → credit scoring → approval → disbursement → repayment.

## Target architecture

```mermaid
flowchart LR
    Client[Client / Angular] --> GW[API Gateway<br/>YARP]

    GW --> APP[Loan Application<br/>Service]
    GW --> REPAY[Repayment<br/>Service]

    APP -- LoanSubmitted --> MQ[(RabbitMQ)]
    MQ --> SCORE[Credit Scoring<br/>Service]
    SCORE -- LoanScored --> MQ
    MQ --> APP
    APP -- LoanApproved --> MQ
    MQ --> DISB[Disbursement<br/>Service]
    DISB -- SOAP --> CORE[Core Banking<br/>Mock]
    DISB -- LoanDisbursed --> MQ
    MQ --> REPAY

    APP --- DB1[(SQL Server<br/>LoanDb)]
    SCORE --- DB2[(SQL Server<br/>ScoringDb)]
    DISB --- DB3[(SQL Server<br/>DisbursementDb)]
    REPAY --- DB4[(SQL Server<br/>RepaymentDb)]

    APP --- R[(Redis)]
    DISB --- R
    GW --- R
```

## Services

| Service | Responsibility | Redis usage |
|---|---|---|
| **Loan Application** | Create/track loan applications, orchestrate the approval saga | Cache interest-rate table |
| **Credit Scoring** | Score applicants, return decision | – |
| **Disbursement** | Pay out approved loans via core banking | Idempotency keys, distributed lock per loan |
| **Repayment** | Generate repayment schedule, track payments | – |
| **API Gateway** | Single entry point, auth, routing | Rate limiting |

## Key design decisions

- **Database per service** – each service owns its data; services talk only via API or events.
- **Transactional Outbox** – events are saved in the same DB transaction as business data, then published, so no event is lost.
- **Saga** – loan approval → disbursement spans several services; failures trigger compensating actions.
- **Idempotency** – every disbursement request carries a key stored in Redis, so retries never pay out twice.

## Roadmap

| Phase | Goal |
|---|---|
| 1 | Repo + solution skeleton |
| 2 | Loan Application Service: Clean Architecture, EF Core, SQL Server |
| 3 | Docker Compose for local dev |
| 4 | Credit Scoring Service + RabbitMQ + Outbox |
| 5 | Disbursement Service + Saga + Redis (idempotency, lock) |
| 6 | Repayment Service + API Gateway (YARP) + rate limiting |
| 7 | Kubernetes (kind) + Helm + HPA |
| 8 | CI/CD (GitHub Actions) + OpenTelemetry |
| 9 | AI: extract data from loan documents, with Redis semantic cache |
