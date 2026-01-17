# SaaS Starter Kit

A full-stack SaaS application starter kit built with ASP.NET Core and React.

## Features

- **Authentication**: JWT-based authentication with refresh tokens
- **Role-based Access Control**: Admin and User roles
- **User Management**: Full CRUD operations for admin users
- **Subscription Plans**: Mock payment integration with plan management
- **Dashboard**: Analytics dashboard with charts for admins
- **Email Notifications**: Mock email service (easily configurable for real SMTP)

## Tech Stack

### Backend
- ASP.NET Core 8.0 Web API
- Entity Framework Core 8.0
- SQL Server
- JWT Authentication

### Frontend
- React 18 with TypeScript
- Vite
- Material UI (MUI)
- React Query (TanStack Query)
- React Router

## Project Structure

```
SaaSStarterKit/
├── backend/
│   ├── SaaSStarterKit.API/           # Web API project
│   ├── SaaSStarterKit.Core/          # Domain entities & interfaces
│   ├── SaaSStarterKit.Infrastructure/ # EF Core, services
│   └── SaaSStarterKit.Tests/         # Unit tests
├── frontend/
│   ├── src/
│   │   ├── api/                      # API client
│   │   ├── components/               # React components
│   │   ├── contexts/                 # React contexts
│   │   ├── pages/                    # Page components
│   │   └── types/                    # TypeScript types
│   └── ...
├── docker-compose.yml                # Production Docker setup
└── docker-compose.dev.yml            # Development SQL Server
```

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Node.js 18+ and npm
- SQL Server (or Docker)

### Local Development

1. **Start SQL Server** (using Docker):
   ```bash
   docker-compose -f docker-compose.dev.yml up -d
   ```

2. **Run the Backend**:
   ```bash
   cd backend/SaaSStarterKit.API
   dotnet restore
   dotnet ef database update --project ../SaaSStarterKit.Infrastructure
   dotnet run
   ```
   API will be available at `http://localhost:5000`

3. **Run the Frontend**:
   ```bash
   cd frontend
   npm install
   npm run dev
   ```
   App will be available at `http://localhost:5173`

### Using Docker Compose

Run the entire stack:
```bash
docker-compose up --build
```

- Frontend: `http://localhost:3000`
- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`

## Default Credentials

- **Admin User**:
  - Email: `admin@example.com`
  - Password: `Admin123!`

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login
- `POST /api/auth/refresh` - Refresh token
- `POST /api/auth/logout` - Logout
- `GET /api/auth/me` - Get current user

### Users (Admin only)
- `GET /api/users` - List users (paginated)
- `GET /api/users/{id}` - Get user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

### Subscriptions
- `GET /api/subscriptions/plans` - Get available plans
- `GET /api/subscriptions/current` - Get current subscription
- `POST /api/subscriptions/subscribe` - Subscribe to a plan
- `POST /api/subscriptions/cancel` - Cancel subscription

### Dashboard (Admin only)
- `GET /api/dashboard` - Get dashboard data

## Configuration

### Backend (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your SQL Server connection string"
  },
  "JwtSettings": {
    "Secret": "Your secret key (min 32 chars)",
    "Issuer": "SaaSStarterKit",
    "Audience": "SaaSStarterKitUsers",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  },
  "EmailSettings": {
    "UseMock": true
  }
}
```

### Frontend (.env)

```env
VITE_API_URL=/api
```

## Azure Deployment

The project is ready for Azure deployment:

1. **Azure SQL Database**: Update connection string
2. **Azure App Service**: Deploy API
3. **Azure Static Web Apps**: Deploy frontend

## License

MIT
