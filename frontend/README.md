# SafeDrive — Authentication & Fleet Safety Dashboard

A full-stack fleet safety and driver scoring web application featuring complete end-to-end user authentication, password recovery, role-based access control, and a protected fleet safety dashboard.

## Technologies Used

- **Frontend:** Angular (Standalone Components, Signals, Reactive Forms, Route Guards, HTTP Interceptors, Bootstrap 5, ng2-charts)
- **Backend:** ASP.NET Core Web API (.NET 10), Clean Layered Architecture (`Api`, `Core`, `Infra`), FluentValidation
- **Database:** PostgreSQL with Entity Framework Core
- **Security & Email:** JWT Bearer Authentication, BCrypt Password Hashing, Rate Limiting, SMTP Email Sender

## Features Implemented

- **User Registration (`/register`):** Full name, email, optional phone/licence number, password (min 8 chars), and confirm password validation on both client and server, duplicate email check, and BCrypt password hashing.
- **User Login (`/login`):** Credential verification against PostgreSQL, unified `"Invalid email or password"` error response, JWT token generation, and persistent login across page refreshes.
- **Forgot & Reset Password (`/forgot-password`, `/reset-password`):** Generates a cryptographically secure, single-use reset token with a 15-minute expiration window and sends a reset link via email.
- **Protected Dashboard (`/admin`):** Protected by Angular `authGuard` on the frontend and `[Authorize]` JWT validation (`401 Unauthorized` for unauthenticated requests) on the backend, displaying the signed-in user's name and a `Logout` button.

## Environment Variables / Configuration

Before running the backend, create `backend/SafeDrive.Api/appsettings.json` (excluded from Git via `.gitignore`) with the following keys:

- `ConnectionStrings__DefaultConnection`: PostgreSQL connection string
- `Jwt__Key`: Secret signing key for JWT tokens (minimum 32 characters)
- `Jwt__Issuer`: JWT token issuer name
- `Jwt__Audience`: JWT token audience name
- `Smtp__Host`: SMTP server hostname
- `Smtp__Port`: SMTP server port
- `Smtp__Username`: SMTP account username
- `Smtp__Password`: SMTP account password
- `Smtp__FromEmail`: Sender email address
- `Smtp__FromName`: Sender display name

## How to Run the Project

### 1. Backend (.NET 10 Web API)
cd backend
dotnet ef database update --project SafeDrive.Infra --startup-project SafeDrive.Api
dotnet run --project SafeDrive.Api

The API will start on `https://localhost:7143`.

### 2. Frontend (Angular)
cd frontend
npm install
ng serve

Open your browser at `http://localhost:4200`.
