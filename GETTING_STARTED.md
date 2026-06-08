﻿# Getting Started Guide - Healthcare Application

## 🚀 QUICK START - RUN BACKEND IMMEDIATELY (Choose One Option)

### **Option 1: Visual Studio / Rider IDE (EASIEST)**
1. Open `HealthcareApp.sln` in Visual Studio 2022 or Rider
2. Right-click `HealthcareApp.API` → Set as Startup Project
3. Press `F5` to run
4. API opens at `http://localhost:5000` (Swagger at `/swagger`)

### **Option 2: Command Line**
```bash
cd F:\projects\RIDER-C#-NET-Projects\src\Backend\Presentation\HealthcareApp.API
dotnet run
```
API runs on `http://localhost:5000`

### **Option 3: Run Batch Script (Windows)**
```bash
F:\projects\RIDER-C#-NET-Projects\RUN-BACKEND.bat
```

✅ **That's it!** The API is running with an in-memory database.

---

## Prerequisites Installation

### Windows

#### 1. Install .NET 9 SDK
```bash
# Using Chocolatey
choco install dotnet-sdk-9.0

# OR download from: https://dotnet.microsoft.com/download
```

#### 2. Install PostgreSQL
```bash
# Using Chocolatey
choco install postgresql

# During installation, remember the postgres password
# Default: localhost:5432
```

#### 3. Install Node.js
```bash
# Using Chocolatey
choco install nodejs

# Verify
node --version  # v18.0.0 or later
npm --version   # v9.0.0 or later
```

#### 4. Install Docker (Optional, for containerized deployment)
```bash
# Download Docker Desktop: https://www.docker.com/products/docker-desktop
```

---

## Project Structure

```
HealthcareApp/
├── src/
│   ├── Backend/
│   │   ├── Domain/                    # Entities, value objects, enums
│   │   ├── Application/               # CQRS, services, DTOs
│   │   ├── Infrastructure/            # DbContext, configurations
│   │   ├── Presentation/              # API, controllers
│   │   └── Tests/                     # Unit tests
│   └── Frontend/
│       └── healthcare-app/            # Next.js 14 application
├── HealthcareApp.sln                  # Solution file
├── docker-compose.yml                 # Docker orchestration
├── README.md                          # Project documentation
├── API_SPECIFICATION.md               # API endpoints & examples
└── GETTING_STARTED.md                 # This file
```

---

## Backend Setup

### Step 1: Navigate to Backend Directory
```bash
cd src/Backend/Presentation/HealthcareApp.API
```

### Step 2: Configure Database Connection

Open `appsettings.json` and update:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=healthcare_db;Username=postgres;Password=YOUR_POSTGRES_PASSWORD"
  },
  "JwtSettings": {
    "Secret": "your-super-secret-jwt-key-min-32-characters-required-for-hs256-algorithm",
    "Issuer": "HealthcareApp",
    "Audience": "HealthcareAppUser",
    "ExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  }
}
```

### Step 3: Create Database
```bash
# Ensure PostgreSQL is running
# Create database using pgAdmin or command:
psql -U postgres -c "CREATE DATABASE healthcare_db;"
```

### Step 4: Run Migrations
```bash
# From the HealthcareApp.API directory
dotnet ef database update --project ../Infrastructure/HealthcareApp.Infrastructure

# This will:
# - Create all tables
# - Create indexes
# - Set up relationships
```

### Step 5: Start Backend Server
```bash
dotnet run

# Server starts at:
# - HTTP: http://localhost:5000
# - HTTPS: https://localhost:5001
# - Swagger: https://localhost:5001/swagger
```

✅ Backend is running!

---

## Frontend Setup

### Step 1: Navigate to Frontend Directory
```bash
cd src/Frontend/healthcare-app
```

### Step 2: Install Dependencies
```bash
npm install
```

### Step 3: Configure Environment Variables

Create `.env.local`:
```env
NEXT_PUBLIC_API_URL=https://localhost:5001
NEXT_PUBLIC_API_TIMEOUT=30000
```

### Step 4: Start Development Server
```bash
npm run dev
```

Frontend starts at: `http://localhost:3000`

### Step 5: Open in Browser
```
http://localhost:3000
```

✅ Frontend is running!

---

## Testing the Application

### 1. Create Account

1. Go to http://localhost:3000/register
2. Fill in form:
   - **Email**: patient@example.com
   - **Password**: SecurePass123!
   - **Role**: Patient (select from dropdown)

3. Click Register

### 2. Login
- Email: patient@example.com
- Password: SecurePass123!

### 3. Test Patient Features
- View dashboard
- View profile
- Book appointment with available doctors
- View appointment history

### 4. Register as Doctor
1. Register new account with role "Doctor"
2. Fill in specialization and license number
3. Doctor will be in "Pending" approval status

### 5. Test Doctor Features (after approval)
- Manage availability
- View appointments
- Add visit reports

### 6. Admin Features
- Create admin account
- Access admin panel
- Manage users

---

## API Testing with Postman

### Import Collection

1. Get the Postman collection:
   ```bash
   # Will be generated at: docs/healthcare-api.postman_collection.json
   ```

2. Open Postman > Import > Select the JSON file

3. Set environment variables:
   - `base_url`: https://localhost:5001
   - `access_token`: (automatically set after login)
   - `refresh_token`: (automatically set after login)

### Test Endpoints

1. **Register**
   - POST `/api/auth/register`

2. **Login**
   - POST `/api/auth/login`
   - Token saved automatically

3. **Create Appointment**
   - POST `/api/appointments`

4. **List Appointments**
   - GET `/api/appointments/patient/list`

---

## Docker Deployment

### Build and Run with Docker Compose

```bash
# From project root
docker-compose up -d

# Services:
# - API: http://localhost:5001
# - Frontend: http://localhost:3000
# - PostgreSQL: localhost:5432
# - Redis: localhost:6379
```

### Check Logs
```bash
docker-compose logs -f api
docker-compose logs -f frontend
```

### Stop Services
```bash
docker-compose down
```

---

## Troubleshooting

### PostgreSQL Connection Error
```
Error: Unable to connect to database
```

**Solution:**
1. Verify PostgreSQL is running
2. Check credentials in appsettings.json
3. Ensure database exists:
   ```bash
   psql -U postgres -l | grep healthcare_db
   ```

### Port Already in Use
```
Error: Address already in use
```

**Solution:**
```bash
# Kill process on port
# Windows
netstat -ano | findstr :5001
taskkill /PID <PID> /F

# Mac/Linux
lsof -i :5001
kill -9 <PID>
```

### JWT Token Invalid
```
Error: Invalid token or signature
```

**Solution:**
1. Ensure JWT Secret is same in appsettings.json
2. Token expiration check (15 minutes)
3. Try refreshing token using refresh endpoint

### Build Errors
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Frontend Not Connecting to API
```
Error: Failed to fetch from API
```

**Solution:**
1. Verify API is running on port 5001
2. Check NEXT_PUBLIC_API_URL in `.env.local`
3. Ensure CORS is enabled in API
4. Check browser console for errors (F12)

---

## Development Workflow

### Adding a New Feature

1. **Create Domain Entity** (if needed)
   ```
   src/Backend/Domain/HealthcareApp.Domain/Entities/
   ```

2. **Create CQRS Handlers**
   ```
   src/Backend/Application/HealthcareApp.Application/Features/
   ```

3. **Create API Endpoint**
   ```
   src/Backend/Presentation/HealthcareApp.API/Controllers/
   ```

4. **Create Database Migration**
   ```bash
   dotnet ef migrations add AddNewFeature
   dotnet ef database update
   ```

5. **Create Frontend Component**
   ```
   src/Frontend/healthcare-app/app/components/
   ```

---

## Performance Optimization

### Backend
- Enable query optimization in EF Core
- Add database indexes for frequently queried fields
- Implement caching with Redis
- Use async/await properly

### Frontend
- Code splitting with dynamic imports
- Image optimization with Next.js Image component
- Lazy loading for lists
- Debounce API calls

---

## Security Checklist

- [x] JWT tokens with expiration
- [x] Password hashing with BCrypt
- [x] HTTPS/TLS in production
- [x] CORS configured properly
- [x] Input validation on all endpoints
- [x] Role-based authorization
- [ ] Rate limiting (TODO: Phase 2)
- [ ] API key for third-party integrations (TODO)
- [ ] GDPR compliance for data handling (TODO)

---

## Useful Commands

```bash
# Backend Commands
dotnet build                                      # Build solution
dotnet run                                        # Run API
dotnet test                                       # Run tests
dotnet ef migrations add {MigrationName}         # Add migration
dotnet ef database update                         # Apply migrations
dotnet ef database rollback                       # Rollback migration

# Frontend Commands
npm install                                       # Install dependencies
npm run dev                                       # Development server
npm run build                                     # Production build
npm run lint                                      # Lint code
npm test                                          # Run tests

# Docker Commands
docker-compose up -d                              # Start services
docker-compose down                               # Stop services
docker-compose logs -f {service}                  # View logs
docker-compose exec api dotnet ef database update # Run migrations in container
```

---

## Next Steps

1. ✅ Backend setup complete
2. ✅ Frontend setup complete
3. ⏭️ Test all features
4. ⏭️ Deploy to staging environment
5. ⏭️ Load testing and optimization
6. ⏭️ Production deployment

---

## Support & Resources

- **Documentation**: See `README.md`
- **API Spec**: See `API_SPECIFICATION.md`
- **Issues**: Create GitHub issue
- **Questions**: Open discussion forum

---

**Happy coding! 🚀**

Last Updated: 2026-02-09
Version: 1.0.0

