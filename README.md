# PetCare 🐾

PetCare is a multi-veterinary appointment management system designed to handle
owners, pets, clinics, schedules, and medical appointments in a scalable and
maintainable way.

The project is built using **.NET 10**, **Dapper**, **SQL Server**, and **React**,
following a clean, layered architecture suitable for real-world production systems.

## 🚀 Features

- Multi-veterinary (multi-clinic) support
- Appointment scheduling based on clinic working hours
- Owners and pets management
- Medical appointments linked to pets and clinics
- Generic repository pattern using Dapper (no Entity Framework)
- Clean Architecture (API, Application, Domain, Infrastructure)
- Ready for role-based authentication (Users & Roles)
- Designed to be consumed by a React frontend

## 🛠 Tech Stack

### Backend
- .NET 10
- ASP.NET Core Web API
- Dapper
- SQL Server
- Swagger / OpenAPI

### Frontend
- React
- TypeScript
- REST API integration

### Architecture
- Clean Architecture
- Dependency Injection
- Generic Repository Pattern
## 📂 Project Structure

PetCare/
├── backend/
│   ├── PetCare.API
│   ├── PetCare.Application
│   ├── PetCare.Domain
│   └── PetCare.Infrastructure
└── frontend/
    └── petcare-web
## 📌 Project Status

This project is under active development.
Current focus:
- Backend core functionality
- Multi-clinic scheduling logic
- React appointment booking UI


