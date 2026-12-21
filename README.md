# ProtectYou Insurance – Claims Workbench

A full-stack insurance claims management application designed to help claims adjusters manage claims, review supporting documents, update claim statuses, and record communications with partner repairers.

## Features

### 1. Claims Management
- View and manage insurance claims.
- Search claims and filter by status.
- Review claim details, policyholder information, and assigned adjusters.
- Create new claims.
- Update claim status.

### 2. Document Management
- Upload supporting claim documents.
- Associate documents with individual claims.
- View uploaded document details.
- Download and delete documents.
- Validate supported file types and file size.

### 3. Repairer Communication
- Record outgoing communications against a claim.
- Select the associated partner repairer.
- Maintain communication history.
- Review message subjects, content, and timestamps.

**Note:** Communication is currently recorded within the workbench. External email delivery is not configured.

## Technology Stack

| Layer | Technology |
|---|---|
| Frontend | Angular |
| Backend | ASP.NET Core Web API (.NET 8) |
| Database | SQLite |
| ORM | Entity Framework Core |
| API Documentation | Swagger / OpenAPI |
| Development Environment | Visual Studio Code / GitHub Codespaces |

## Architecture

The application follows a simple frontend-backend architecture.

- **Angular frontend:** Provides the user interface for claims, documents, and repairer communications.
- **.NET Web API:** Handles business logic, validation, and HTTP requests.
- **Entity Framework Core:** Manages database access.
- **SQLite:** Stores claims, document metadata, and communication records.
- **File storage:** Uploaded documents are stored in the backend uploads directory.

## Project Structure

```text
protectyou-claims-workbench/
├── backend/
│   └── Claims.Api/
│       ├── Controllers/
│       ├── Data/
│       ├── Models/
│       ├── uploads/
│       ├── Program.cs
│       └── appsettings.json
├── frontend/
│   ├── src/
│   │   └── app/
│   │       ├── services/
│   │       ├── app.ts
│   │       ├── app.html
│   │       └── app.scss
│   └── proxy.conf.json
├── .devcontainer/
├── global.json
└── README.md
```

## Running the Application

### Prerequisites
- .NET 8 SDK
- Node.js and npm
- Angular CLI (available through the project scripts)
- Visual Studio Code or GitHub Codespaces

### Start the Backend

From the project root:

```bash
unset CustomAfterMicrosoftCommonTargets
unset CustomAfterMicrosoftCommonCrossTargetingTargets

dotnet restore backend/Claims.Api/Claims.Api.csproj

dotnet run --project backend/Claims.Api --urls http://0.0.0.0:5000
```

The API runs on port `5000`.

Swagger documentation is available at:

```text
http://localhost:5000/swagger
```

### Start the Frontend

Open a second terminal:

```bash
cd frontend
npm install
npm start
```

The Angular application runs on port `4200`.

Open the forwarded port `4200` in GitHub Codespaces to access the application.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/claims` | Retrieve claims |
| GET | `/api/claims/{id}` | Retrieve a claim |
| POST | `/api/claims` | Create a claim |
| PUT | `/api/claims/{id}/status` | Update claim status |
| GET | `/api/documents` | Retrieve documents |
| POST | `/api/documents/upload` | Upload a document |
| GET | `/api/documents/{id}/download` | Download a document |
| DELETE | `/api/documents/{id}` | Delete a document |
| GET | `/api/repairermessages` | Retrieve communication history |
| POST | `/api/repairermessages` | Record a repairer communication |

## Design Decisions

- **Angular:** Provides a component-based frontend suitable for extending the claims workbench.
- **ASP.NET Core Web API:** Provides a clear REST API boundary between the user interface and backend.
- **SQLite:** Keeps local development and demonstration simple without requiring a separate database server.
- **Entity Framework Core:** Simplifies database access and supports maintainable data models.
- **Separate document storage:** Stores uploaded files in the backend filesystem while keeping document metadata in the database.
- **Claim-linked communication:** Associates every recorded repairer message with a claim to preserve context.

## Known Limitations

- Authentication and role-based access control are not implemented.
- Repairer communications are recorded internally; actual email delivery is not configured.
- Uploaded files use local filesystem storage rather than cloud object storage.
- The application uses SQLite and sample data for demonstration.
- Automated test coverage and production deployment configuration can be expanded.

## Future Improvements

- Add authentication and role-based permissions.
- Integrate an email provider for real repairer communications.
- Add automated backend and frontend tests.
- Introduce audit history for claim status changes.
- Move document storage to secure cloud storage.
- Add pagination and improved reporting for larger claim volumes.

## AI Working Journal

AI-assisted development decisions, prompts, adopted suggestions, rejected approaches, and verification activities are documented separately in `AI_WORKING_JOURNAL.md`.

## Project Status

This project is a functional prototype demonstrating core insurance claims workbench workflows, including claims management