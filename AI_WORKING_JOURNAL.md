# AI Working Journal
## ProtectYou Insurance – Claims Workbench

### 1. Purpose

AI tools were used as development assistants during the implementation of this project. The objective was to accelerate development, explore implementation options, troubleshoot issues, and improve code quality while retaining responsibility for technical decisions and verification.

### 2. Technology and Architecture Decisions

**Prompt / Discussion:** What technology stack would be suitable for a full-stack claims management application?

**AI suggestions considered:**
- Angular for the frontend.
- ASP.NET Core Web API using .NET 8 for the backend.
- SQLite for persistent data storage.
- Entity Framework Core for database access.

**My decision:** Adopted this stack because it meets the assessment's technology requirements and supports a straightforward local development setup.

### 3. Backend Development

**AI assistance used for:**
- Creating claim, document, and repairer communication models.
- Setting up the Entity Framework Core database context.
- Implementing REST API endpoints.
- Adding validation for claim creation, status updates, and document uploads.

**My contribution and verification:**
- Reviewed and integrated the suggested code.
- Built the .NET API and resolved compilation issues.
- Tested API endpoints and investigated Swagger documentation errors.
- Corrected the multipart file upload parameter configuration.

### 4. Frontend Development

**AI assistance used for:**
- Structuring the Angular application.
- Creating HTTP services for claims, documents, and repairer communications.
- Implementing dashboard, claims, document management, and communication screens.
- Connecting frontend operations to backend API endpoints.

**My contribution and verification:**
- Integrated the services and UI components.
- Tested navigation between application sections.
- Verified claims management and document operations.
- Tested recording and displaying repairer communications.

### 5. Troubleshooting and Problem Solving

AI assistance helped investigate development environment and integration issues, including:

- .NET SDK configuration in GitHub Codespaces.
- Build failures caused by incompatible MSBuild environment settings.
- Swagger generation errors involving multipart file uploads.
- Existing database tables and the addition of document and communication tables.
- Frontend and backend port configuration.

**My approach:** I shared terminal output, reviewed the suggested diagnosis, applied changes, and verified the result through builds and application testing.

### 6. Design Trade-offs

| Decision | Reason | Trade-off |
|---|---|---|
| SQLite | Simple local persistence | Less suitable for high-concurrency production workloads |
| Local file storage | Simple document upload and retrieval | Requires secure scalable storage for production |
| REST API | Clear frontend/backend separation | Requires API error handling and validation |
| Internal communication log | Demonstrates claim-linked communication workflow | Does not deliver external emails |
| Sample data | Makes the prototype easier to demonstrate | Not connected to a live insurance system |

### 7. Limitations Identified

- Authentication and role-based access are not implemented.
- External email delivery is not integrated.
- Cloud-based document storage is not implemented.
- Automated test coverage needs further development.
- Production monitoring and deployment configuration remain future improvements.

### 8. Verification

The following workflows were manually exercised during development:

- Opening the dashboard and claims sections.
- Viewing and filtering claims.
- Creating and updating claims.
- Uploading, listing, downloading, and deleting documents.
- Recording repairer communications and viewing communication history.
- Building the backend successfully.

Further automated testing and production-level security validation are recommended.

### 9. Reflection

AI assistance was useful for accelerating implementation and troubleshooting unfamiliar issues. However, suggestions were not treated as automatically correct. I reviewed the generated code, made implementation decisions, investigated errors, and verified functionality in the running application.

The project demonstrates how AI can support software development while keeping technical ownership, validation, and final decisions with the developer.