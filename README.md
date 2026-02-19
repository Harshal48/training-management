# Training Management Web Application

Tech stack (simple):
- Frontend: Angular
- Backend: .NET 6 Web API
- Database: SQL Server (EF Core)

## How to run (local)

### 1) Start the backend API

Open a terminal in this folder and run:

```bash
cd backend/TrainingManagement.Api
dotnet run
```

The API will start on:
- `http://localhost:5000`

Swagger (API docs):
- `http://localhost:5000/swagger`

Database:
- Default: SQL Server Express `SQLEXPRESS` on your machine
- If you want a zero-install DB for quick demo, edit `backend/TrainingManagement.Api/appsettings.json`:
  - `Database:Provider` = `Sqlite`
  - `ConnectionStrings:DefaultConnection` = `Data Source=training-management.db`

Seeded demo users:
- Admin: `admin` / `Admin@123`
- User: `user` / `User@123`

## Adding real users

Login as `admin` and go to:
- Admin → Users

You can create new users (User/Admin) and then they can log in normally.

### 2) Start the Angular frontend

```bash
cd frontend
npm install
ng serve
```

Open:
- `http://localhost:4200`

## What the app does (requirements)

### Authentication & Authorization
- Login using username + password
- JWT authentication
- Role-based access:
  - Admin
  - Normal User

### Trainings (Admin)
- Create / update / delete trainings
- Training fields:
  - Training Name
  - Training URL
  - Training Mode (Instructor Led / Virtual)
  - Platform
  - Expected Start Date
  - Expected End Date

### User-Training Mapping (Admin)
- Assign trainings to users
- Remove trainings from users

### Training Status Monitoring
- Users can update their own training status
- Admin can view the status of all trainings across all users

