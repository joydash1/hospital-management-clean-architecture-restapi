# Hospital Management System RestApi

🚀 Tech Stack
1. ASP.NET Core Web API 10
2. Clean Architecture (API / Core / Infrastructure)
3. SQL Server (MSSQL)
4. Entity Framework Core
5. Dapper (for optimized queries)
6. SignalR (real-time communication)
7. FluentValidation
8. Dependency Injection
9. RESTful API design


🧱 Architecture

This project follows Clean Architecture:

/src
 
 ├── Hospital.API            → Presentation Layer (Controllers, Middlewares)

 ├── Hospital.Core          → Domain Layer (Entities, Interfaces, DTOs)
 
 ├── Hospital.Infrastructure → Data Access Layer (EF Core, Dapper, Services)


🔑 Key Principles
1. Separation of Concerns
2. Dependency Inversion
3. Domain-driven design approach
4. Maintainable & testable codebase

📌 Features
👨‍⚕️ Patient Management
Register / Update / Delete patients
Patient history tracking

🏥 Doctor Management
Doctor profiles
Department-wise assignment

📅 Appointment System
Schedule / reschedule appointments
Conflict validation

💬 Real-time Communication
SignalR-based notifications
Live updates for appointments

💰 Billing Module
Invoice generation
Payment tracking

🔐 Validation & Security
FluentValidation rules
Clean request validation pipeline








