# Einherjar CRUD App (Educational Sample)

A simple, educational **CRUD application** built with ASP.NET Core MVC, designed to demonstrate how a **service layer** interacts with a **DbContext** using a **Handler pattern**, without relying on an external API.  

This project is intended for **teaching, learning, and demonstrations**. It’s open source under the **MIT License** and free for anyone to use or adapt.

---

## Features

- **CRUD Operations**: Full Create, Read, Update, Delete functionality.
- **Handler + Service Pattern**: Demonstrates separation of concerns and service usage.
- **Database**: Microsoft SQL Server (MsSQL) via `DbContext`.
- **Testing**:
  - **Unit Tests** for the Infrastructure layer.
  - **Integration Tests** using Docker containers.
  - **End-to-End Tests** with Playwright for .NET.
- **Project Structure** is designed to be educational and extensible.

---

## Project Structure

| Project | Description |
|---------|-------------|
| `Einherjar.Infrastructure` | Contains models, `DbContext`, and service layer. |
| `WebPortal` | ASP.NET Core MVC Web App using Handlers to interact with the Service layer. |
| `InfrastrukturUnitTests` | Unit tests for the Infrastructure project. |
| `WebPortalIntegrationTests` | Integration tests for the WebPortal using Docker containers. |
| `WebAppPlaywrightTesting` | End-to-End testing with Playwright for .NET. |

---

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) (or compatible version)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Docker](https://www.docker.com/) (for integration tests)
- [Playwright CLI](https://playwright.dev/dotnet/docs/intro) (for e2e tests)

---

## Setup Instructions

### 1. Clone the Repository

```bash
git clone https://github.com/sorrz/TheEinherjarRegistry.git
cd TheEinherjarRegistry
