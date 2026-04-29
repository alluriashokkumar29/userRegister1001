# User Registration Application

A full-stack user registration system with .NET Core backend and Angular frontend.

## Tech Stack

**Backend:**
- .NET Core 8.0
- Entity Framework Core
- SQLite Database
- BCrypt for password hashing
- FluentValidation for input validation

**Frontend:**
- Angular 17
- TypeScript
- Reactive Forms
- Angular HTTP Client

## Project Structure

```
register/
├── backend/              # .NET Core API
│   ├── Controllers/     # API controllers
│   ├── Data/           # DbContext
│   ├── DTOs/           # Data transfer objects
│   ├── Models/         # Entity models
│   ├── Services/       # Business logic
│   └── Program.cs      # Application entry point
├── frontend/           # Angular application
│   ├── src/
│   │   └── app/
│   │       ├── registration/  # Registration component
│   │       └── services/     # API services
│   └── package.json
└── wireframes/         # Design wireframes
```

## Prerequisites

- .NET 8.0 SDK
- Node.js (v18 or higher)
- npm

## Backend Setup

1. Navigate to the backend directory:
```bash
cd backend
```

2. Restore NuGet packages:
```bash
dotnet restore
```

3. Create and apply database migrations:
```bash
dotnet tool run dotnet-ef migrations add InitialCreate
dotnet ef migrations add InitialCreate
dotnet ef database update
```

4. Run the API:
```bash
dotnet run
```

The API will be available at `http://localhost:5000`

API Documentation (Swagger): `http://localhost:5000/swagger`

## Frontend Setup

1. Navigate to the frontend directory:
```bash
cd frontend
```

2. Install dependencies:
```bash
npm install
```

3. Run the Angular development server:
```bash
npm start
```

The application will be available at `http://localhost:4200`

## API Endpoints

### POST /api/auth/register

Register a new user.

**Request Body:**
```json
{
  "loginName": "string",
  "firstName": "string",
  "lastName": "string",
  "email": "string",
  "password": "string",
  "confirmPassword": "string"
}
```

**Response (Success):**
```json
{
  "success": true,
  "message": "Registration successful"
}
```

**Response (Error):**
```json
{
  "success": false,
  "message": "Error message",
  "errors": ["Validation error 1", "Validation error 2"]
}
```

## Features

### Backend
- User registration with validation
- Password hashing using BCrypt
- Unique login name and email validation
- SQLite database for local development
- Swagger API documentation

### Frontend
- Responsive registration form
- Real-time form validation
- Password visibility toggle
- Success/error message display
- Matches wireframe design exactly

## Validation Rules

- **Login Name:** Required, max 50 characters, must be unique
- **First Name:** Required, max 100 characters
- **Last Name:** Required, max 100 characters
- **Email:** Required, valid email format, max 255 characters, must be unique
- **Password:** Required, minimum 8 characters
- **Confirm Password:** Required, must match password

## Database Schema

**Users Table:**
- Id (GUID, Primary Key)
- LoginName (string, unique)
- FirstName (string)
- LastName (string)
- Email (string, unique)
- PasswordHash (string)
- CreatedAt (datetime)
- UpdatedAt (datetime)

## Development Notes

### Backend
- The database file (register.db) will be created in the backend directory
- CORS is configured to allow requests from `http://localhost:4200`
- In production, change the connection string to use SQL Server or PostgreSQL

### Frontend
- The API URL is configured in `registration.service.ts`
- Update the API URL if your backend runs on a different port
- The form uses Angular Reactive Forms for validation

## Testing the Application

1. Start the backend: `cd backend && dotnet run`
2. Start the frontend: `cd frontend && npm start`
3. Open `http://localhost:4200` in your browser
4. Fill out the registration form and submit

## Troubleshooting

### Backend Issues
- If you get database errors, ensure migrations have been applied
- Check that the connection string in `appsettings.json` is correct
- Verify all NuGet packages are installed

### Frontend Issues
- If you see TypeScript errors, run `npm install` to install dependencies
- Check that the API URL in `registration.service.ts` matches your backend URL
- Ensure CORS is configured correctly in the backend

## Future Enhancements

- Email verification
- Password strength meter
- Social login integration
- Rate limiting
- JWT authentication
- Profile management
