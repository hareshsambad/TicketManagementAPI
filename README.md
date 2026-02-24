# Support Ticket Management API

A RESTful backend for a helpdesk system with Role-Based Access Control (RBAC).

## Features
- **Authentication**: JWT-based login and secure password hashing with BCrypt.
- **RBAC**: Three roles: `MANAGER`, `SUPPORT`, and `USER`.
- **Ticket Lifecycle**: Full tracking of tickets from `OPEN` -> `IN_PROGRESS` -> `RESOLVED` -> `CLOSED`.
- **Status Logging**: Every status change is automatically logged in the `TicketStatusLogs` table.
- **Validation**: Minimum lengths for titles (5) and descriptions (10); strict status transition enforcement.
- **Swagger Documentation**: Interactive API testing at `/swagger`.

## Setup Instructions

1. **Database Configuration**:
   - The project uses SQL Server (LocalDB).
   - Ensure the connection string in `appsettings.json` matches your environment.
   - The API will automatically run migrations and seed the initial roles and a manager account on first run.

2. **Seeded Account**:
   - **Email**: `admin@helpdesk.com`
   - **Password**: `Admin@123`
   - Use this account to log in first and create other users (`SUPPORT` or `USER`).

3. **Running the API**:
   ```bash
   dotnet run
   ```

## Roles and Access Matrix

| Endpoint | Method | Roles Allowed |
| :--- | :--- | :--- |
| `/auth/login` | POST | Public |
| `/users` | POST | MANAGER |
| `/users` | GET | MANAGER |
| `/tickets` | POST | USER, MANAGER |
| `/tickets` | GET | MANAGER (all), SUPPORT (assigned), USER (own) |
| `/tickets/{id}/assign` | PATCH | MANAGER, SUPPORT |
| `/tickets/{id}/status` | PATCH | MANAGER, SUPPORT |
| `/tickets/{id}` | DELETE | MANAGER |

## API Testing
- Open `http://localhost:3000/swagger` (or the port shown in the console) to access the interactive UI.
- Use the `/api/auth/login` endpoint to get a token.
- Click "Authorize" in Swagger and enter `Bearer <your_token>`.
