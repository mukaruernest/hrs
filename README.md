# HRS API: Enterprise Human Resource Management Service

A cloud-native backend solution built with **.NET 8** and **.NET Aspire**, designed for efficient management of worker records and leave requests. This project demonstrates modern architectural patterns, including cloud orchestration, enterprise security, and automated CI/CD workflows.

## 🚀 Overview
The HRS API provides a robust interface for HR operations, leveraging the power of **.NET Aspire** for seamless local development and automated Azure provisioning. It ensures data integrity through **EF Core** and secures all endpoints using **Microsoft Entra ID**.

## Key Features
- **Worker Management:** Full CRUD operations for employee records.
- **Leave Management:** Specialized endpoints to track, update, and manage worker leave requests.
- **Cloud-Native Orchestration:** Built with .NET Aspire to simplify cloud deployment and resource management.
- **Enterprise Security:** Identity management via Microsoft Entra ID (OpenID Connect/OAuth 2.0).
- **Health Monitoring:** Integrated readiness and liveness checks via Service Defaults.

## 🛠 Tech Stack
| Technology | Details |
|--------------|---------|
| Framework | .NET 8 / ASP.NET Core |
| Orchestration | .NET Aspire |
| Database | Entity Framework Core (PostgreSQL) |
| Identity | Microsoft Entra ID |
| CI/CD | Azure DevOps (Internal) & GitHub (Public Sync) |
| Deployment | Azure App Service / Azure Container Apps |

## ⚙️ Configuration & Setup
### Authentication
Security is managed through Microsoft Entra. To enable authentication in your local environment, navigate to `HRS.Apphost/appsettings.json` and provide your specific tenant and client details:
```json
"Parameters": {
      "EntraValidAudience": "your-client-id-here",
      "EntraAuthority": "https://login.microsoftonline.com/your-tenant-id-here"
}
```
### Local Development
1. Clone the repository.
2. Ensure you have the **.NET Aspire** workload installed.
3. Open the solution and run the `HRS.AppHost` project.
4. The Aspire Dashboard will provide access to the API endpoints and resource logs.

## 🔄 CI/CD Pipeline
This project utilizes a sophisticated delivery pipeline:
- **Primary Repo:** Hosted on Azure DevOps, where active development and internal CI/CD processes occur.
- **Public Sync:** An automated pipeline synchronizes and copies the repository to this GitHub profile for public visibility.
- **Azure Deployment:** Continuous deployment is handled via Azure DevOps pipelines, leveraging Aspire's provisioning capabilities to deploy directly to Azure.

## 🏥 Health & Observability
The API includes built-in service defaults to ensure reliability:
- **Liveness:** Verifies the process is running.
- **Readiness:** Verifies the API is ready to handle traffic (e.g., database connection is active).

Developed as part of an enterprise-scale HR management vision.