# Healthcare Application - Production-Grade Full-Stack Solution

Une application healthcare complète avec architecture Clean Architecture, CQRS, JWT Auth, et infrastructure Docker.

## 📋 Architecture

### Backend (ASP.NET Core 9)
- **Domain Layer**: Entités, énums, types de valeur
- **Application Layer**: CQRS avec MediatR, DTOs, services
- **Infrastructure Layer**: DbContext, configurations EF Core, services
- **Presentation Layer**: API REST avec authentification JWT

### Frontend (Next.js 14)
- Authentification et gestion des tokens
- Tableaux de bord par rôle (Admin, Doctor, Patient)
- Gestion des rendez-vous
- Interfaces réactives avec Tailwind CSS

### Database
- PostgreSQL avec Entity Framework Core
- Migrations et soft delete
- Indexes optimisés

## 🚀 Guide de Démarrage

### Prérequis
- .NET 9 SDK
- Node.js 18+
- PostgreSQL 13+
- Docker & Docker Compose (optionnel)

### Setup Backend

```bash
cd src/Backend/Presentation/HealthcareApp.API

# Configuration de la base de données
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=healthcare_db;Username=postgres;Password=postgres"

# Migrations
dotnet ef database update

# Démarrer le serveur
dotnet run
```

L'API sera disponible à `https://localhost:5001`
Swagger UI: `https://localhost:5001/swagger`

### Setup Frontend

```bash
cd src/Frontend/healthcare-app

npm install
npm run dev
```

L'app frontend sera disponible à `http://localhost:3000`

## 🔐 Authentification

### JWT Flow
1. **Login** → Récupère access token (15 min) + refresh token (7 jours)
2. **Requests** → Utilise access token dans Authorization header
3. **Refresh** → Échange refresh token pour nouveau access token
4. **Logout** → Révoque les refresh tokens

### Exemple Request
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "patient@example.com",
    "password": "Password123!"
  }'
```

Response:
```json
{
  "success": true,
  "message": "Login successful",
  "user": {
    "id": "uuid",
    "firstName": "John",
    "lastName": "Doe",
    "email": "patient@example.com",
    "role": "Patient"
  },
  "accessToken": "eyJhbGc...",
  "refreshToken": "refresh_token_string"
}
```

## 📚 API Endpoints

### Auth
- `POST /api/auth/login` - Login
- `POST /api/auth/register` - Register
- `POST /api/auth/refresh-token` - Refresh token
- `POST /api/auth/logout` - Logout

### Appointments
- `POST /api/appointments` - Create (Patient)
- `GET /api/appointments/{id}` - Get details
- `GET /api/appointments/patient/list` - Patient's appointments
- `GET /api/appointments/doctor/list` - Doctor's appointments
- `PUT /api/appointments/{id}/status` - Update status (Doctor)
- `DELETE /api/appointments/{id}` - Cancel

### Patients
- `GET /api/patients/{id}` - Get profile
- `PUT /api/patients/{id}` - Update profile
- `GET /api/patients/{id}/medical-records` - Get medical history

### Doctors
- `GET /api/doctors` - List doctors
- `GET /api/doctors/{id}` - Get profile
- `POST /api/doctors/{id}/availability` - Create availability slot

## 🐳 Docker Deployment

```bash
# Build et lancer avec Docker Compose
docker-compose up -d

# Services
- API: http://localhost:5001
- Frontend: http://localhost:3000
- PostgreSQL: localhost:5432
- Redis: localhost:6379 (optionnel)
```

## 📊 Database Schema

### Entities
- **User** - Utilisateurs (Admin, Doctor, Patient)
- **Doctor** - Profils docteurs avec spécialisation
- **Patient** - Profils patients avec historique médical
- **Appointment** - Rendez-vous
- **AvailabilitySlot** - Créneaux disponibles
- **MedicalRecord** - Dossiers médicaux
- **VisitReport** - Rapports de visite
- **Prescription** - Ordonnances
- **Attachment** - Documents attachés
- **RefreshToken** - Tokens de rafraîchissement

## 🔄 CQRS Pattern

### Commands
```csharp
CreateAppointmentCommand
UpdateAppointmentStatusCommand
CancelAppointmentCommand
```

### Queries
```csharp
GetAppointmentByIdQuery
GetPatientAppointmentsQuery
GetDoctorAppointmentsQuery
```

## 🛡️ Security

✅ JWT authentication avec access/refresh tokens
✅ Password hashing avec BCrypt
✅ CORS configuration
✅ Role-based authorization
✅ Input validation avec FluentValidation
✅ Soft delete pour audit trail
✅ HTTPS-only
✅ SqlInjection protection (EF Core parameterized)

## 📱 Frontend Features

### Patient Dashboard
- Voir profil et historique médical
- Rechercher et réserver rendez-vous
- Voir rendez-vous passés et futurs
- Télécharger documents

### Doctor Dashboard
- Gérer disponibilités
- Voir rendez-vous assignés
- Créer rapports de visite
- Ajouter ordonnances

### Admin Dashboard
- Gérer utilisateurs
- Approuver docteurs
- Statistiques générales

## 🧪 Testing

```bash
# Backend tests
cd src/Backend/Tests
dotnet test

# Frontend tests  
cd src/Frontend/healthcare-app
npm test
```

## 📈 Scalability & Future

### Phase 2
- [ ] Redis caching
- [ ] Real-time notifications avec SignalR
- [ ] File storage avec S3
- [ ] Rate limiting avancée
- [ ] Analytics dashboard
- [ ] Email notifications
- [ ] SMS reminders

### Phase 3
- [ ] Microservices architecture
- [ ] Kubernetes deployment
- [ ] Advanced search/filtering
- [ ] Video consultations
- [ ] Mobile app

## 🤝 Contributing

1. Fork le projet
2. Créer une branche feature
3. Commit les changements
4. Push et créer une PR

## 📄 License

MIT License

## Support

Pour les issues ou questions, créer une issue GitHub.

---

**Built with ❤️ using Clean Architecture, CQRS, JWT, and Next.js**

