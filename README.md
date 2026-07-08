# Church Manager API - Backend .NET Core

Complete church management system backend with multi-module architecture, RBAC, and JWT authentication.

## 🏛️ Project Overview

- **Framework**: .NET 8 Core
- **Database**: SQL Server 2022
- **API**: RESTful with JWT authentication
- **Architecture**: Modular (5 modules across 3 phases)
- **Deployment**: Docker Compose

## 📦 Current Status - Phase 3 Complete ✅

### Phases Implemented
- **Phase 0**: RBAC & Authentication Foundation (Utilisateur, Profil, Permission, Fonctionnalite)
- **Phase 1**: Members & Persons Enrichment (Membre, Personne, PersonnePhysique)
- **Phase 2**: Organisations Enrichment (Organisation, TypeOrganisation, MembreOrganisation)
- **Phase 3**: Events Module (Evenement, TypeEvenement, EvenementParticipant) ✅ COMPLETE

### Remaining
- **Phase 4**: General Settings Module (ParametreGeneral CRUD)
- **Phase 5**: Advanced Features (Integration Tests, Reporting)

## 🗂️ Project Structure

```
Church Manager/
├── ChurchManager.Api/                   # Main API project
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── PersonnesController.cs
│   │   ├── MembresController.cs
│   │   ├── OrganisationsController.cs
│   │   └── EvenementsController.cs      # Phase 3
│   ├── Models/
│   │   ├── Auth/                        # RBAC entities
│   │   ├── Core/                        # Reference tables (Sexe, TypeEvenement, etc)
│   │   ├── Events/                      # Evenement, EvenementParticipant, Phase 3
│   │   └── Members/                     # Membre, Personne entities
│   ├── Data/
│   │   ├── ChurchManagerContext.cs      # EF Core DbContext
│   │   └── DbInitializer.cs             # Seed data
│   ├── Dtos/                            # Data transfer objects
│   ├── Services/                        # Business logic
│   └── Program.cs                       # Startup configuration
├── ChurchManager.Api.IntegrationTests/  # Test project
├── docker-compose.yml                   # Docker orchestration
├── Dockerfile                           # API container
└── Church_Manager_API.postman_collection.json  # Postman collection
```

## 🚀 Quick Start

### Prerequisites
- Docker & Docker Compose
- .NET 8 SDK (for local development)
- Postman (for API testing)

### Setup

```bash
# Navigate to project
cd "c:\Mes Projets\Church Maagement"

# Start Docker containers
docker-compose up -d

# Verify containers running
docker-compose ps

# Check API health
curl http://localhost:8080/api/auth/login
```

### First Request - Login

```json
POST http://localhost:8080/api/auth/login
Content-Type: application/json

{
  "email": "admin@church.com",
  "password": "AdminPass@123"
}
```

**Response**:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2026-07-07T21:30:20.700Z"
}
```

Copy token and add to requests:
```
Authorization: Bearer <token>
```

## 📡 API Endpoints

### Authentication
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/login` | Login & get JWT token |
| POST | `/api/auth/logout` | Logout |
| GET | `/api/auth/me` | Current user info |

### Members (Phase 1)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/membres` | All members (paginated) |
| GET | `/api/membres/{id}` | Member details |
| POST | `/api/membres` | Create member |
| PUT | `/api/membres/{id}` | Update member |
| DELETE | `/api/membres/{id}` | Delete member |

### Persons
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/personnes` | All persons |
| GET | `/api/personnes/{id}` | Person details |
| POST | `/api/personnes` | Create person |
| PUT | `/api/personnes/{id}` | Update person |
| DELETE | `/api/personnes/{id}` | Delete person |

### Organisations (Phase 2)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/organisations` | All organisations |
| GET | `/api/organisations/{id}` | Organisation details |
| POST | `/api/organisations` | Create organisation |
| PUT | `/api/organisations/{id}` | Update organisation |
| DELETE | `/api/organisations/{id}` | Delete organisation |
| POST | `/api/organisations/{id}/members` | Assign member |
| GET | `/api/organisations/{id}/members` | List members |

### Events (Phase 3) ✅
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/evenements` | All events (paginated) |
| GET | `/api/evenements/{id}` | Event details |
| POST | `/api/evenements` | Create event |
| PUT | `/api/evenements/{id}` | Update event |
| DELETE | `/api/evenements/{id}` | Delete event |
| POST | `/api/evenements/{id}/participants` | Add participant |
| GET | `/api/evenements/{id}/participants` | List participants |
| GET | `/api/evenements/{id}/participants/{participantId}` | Participant details |
| PUT | `/api/evenements/{id}/participants/{participantId}` | Update participant |
| DELETE | `/api/evenements/{id}/participants/{participantId}` | Remove participant |

### Reference Data
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/typeevenements` | Event types (7 seeded) |
| GET | `/api/typeorganisations` | Organisation types |
| GET | `/api/sexes` | Gender/Sex options |
| GET | `/api/situationsmatrimoniales` | Marital status |
| GET | `/api/modecontacts` | Contact modes |

## 🗄️ Database Schema

### Core Tables
- **Personne** - Base person entity (TPT inheritance)
- **PersonnePhysique** - Individual details
- **PersonneMorale** - Organization details
- **Membre** - Church membership
- **Organisation** - Departments/ministries

### Phase 3 Tables (Events)
- **TypeEvenement** - Event classification (CULTE, CONF, PRIERE, etc)
- **Evenement** - Event with 50+ properties
- **EvenementParticipant** - Attendance tracking

### Security Tables
- **Utilisateur** - User account
- **Profil** - Role/permission group
- **Permission** - Granular actions (CREATE, READ, UPDATE, DELETE)
- **Fonctionnalite** - Feature/module access
- **ProfilPermission** - Role → Permission mapping
- **ProfilFonctionnalite** - Role → Feature mapping

### Reference Tables
- Sexe, SituationMatrimoniale, ModeContact
- TypeOrganisation
- Devise, CategorieSocioProfessionnelle
- ParametreGeneral

## 🔐 Authentication & Authorization

### JWT Implementation
- **Token Duration**: 24 hours (configurable)
- **Claims**: UserId, Email, Roles, Permissions
- **Header Format**: `Authorization: Bearer <token>`

### RBAC (Role-Based Access Control)
- **SuperAdmin** - Full access
- **Pasteur** - Leadership features
- **Secrétaire** - Administrative tasks
- **Comptable** - Financial management
- **Membre** - Limited member view

### Policies
- `CanRead` - Read access to resources
- `CanCreate` - Create new resources
- `CanUpdate` - Modify resources
- `CanDelete` - Delete resources

Applied via `[Authorize(Policy = "CanCreate")]`

## 📚 Using Postman Collection

### Import
1. File → Import → Select `Church_Manager_API.postman_collection.json`
2. Set environment variable `base_url` = `http://localhost:8080`

### Workflow
1. Execute **Authentication → Login**
2. Copy token from response
3. Set `{{token}}` environment variable
4. Use other endpoints with automatic token insertion

### Example Workflow - Create Event
```
1. GET /api/typeevenements → select type ID
2. GET /api/organisations → select org ID
3. POST /api/evenements → create with IDs
4. POST /api/evenements/{id}/participants → add members
5. GET /api/evenements/{id} → verify creation
```

## 🛠️ Local Development

### Build
```bash
dotnet build ChurchManager.Api/ChurchManager.Api.csproj
```

### Migrations
```bash
# Generate migration
dotnet ef migrations add Phase3_EventsModule --project ChurchManager.Api

# Apply migration
dotnet ef database update --project ChurchManager.Api

# View migrations
dotnet ef migrations list --project ChurchManager.Api
```

### Run Locally (without Docker)
```bash
# Set connection string in appsettings.json
dotnet run --project ChurchManager.Api
```

### Tests
```bash
dotnet test ChurchManager.Api.IntegrationTests
```

## 🐳 Docker Commands

```bash
# Start containers
docker-compose up -d

# Stop containers
docker-compose down

# View logs
docker logs churchmanager-api
docker logs churchmanager-sql

# Rebuild
docker-compose up -d --build

# Status
docker-compose ps
```

## 📊 Entity Relationships

### Phase 1 (Members)
```
Personne (1) ──→ (1) PersonnePhysique
     ↓
   Membre ──→ Organisation
```

### Phase 2 (Organisations)
```
Organisation ──→ TypeOrganisation
     ↑
MembreOrganisation ──→ Membre
```

### Phase 3 (Events)
```
Evenement ──→ TypeEvenement
  ↓      ↓
Org    Participants (EvenementParticipant)
```

### Security
```
Utilisateur ──→ Profil ──→ ProfilPermission ──→ Permission
                  ↓
            ProfilFonctionnalite ──→ Fonctionnalite
```

## 🔄 Data Seeding

On application startup, `DbInitializer` automatically seeds:
- 7 Event Types (CULTE, CONF, SEM, PRIERE, FORM, SOCIAL, REUNION)
- Admin user (email: admin@church.com, password: AdminPass@123)
- RBAC roles and permissions
- Reference data (Sexe, SituationMatrimoniale, ModeContact)

## 📝 Key Features

- ✅ JWT-based authentication
- ✅ Role-Based Access Control (RBAC)
- ✅ Multi-module architecture
- ✅ Entity Framework Core with migrations
- ✅ Soft-delete support (IsDeleted flag)
- ✅ Audit trail (CreatedBy, ModifiedBy timestamps)
- ✅ Pagination support
- ✅ Docker containerization
- ✅ Postman collection for testing
- ✅ Comprehensive error handling

## 🎯 Performance Considerations

- **Pagination** - Default skip=0, take=50 to prevent loading large datasets
- **Denormalized Counts** - NombreParticipantsConfirmes/Present calculated in DTO
- **Indexes** - Unique constraints on Code fields for fast lookups
- **Eager Loading** - Include() for navigation properties to avoid N+1 queries

## 🐛 Troubleshooting

### "Connection refused" on localhost:8080
- Verify Docker: `docker-compose ps`
- Wait 15 seconds for API startup
- Check logs: `docker logs churchmanager-api`

### "401 Unauthorized"
- Login first: `POST /api/auth/login`
- Verify token in Authorization header
- Check token hasn't expired (24 hours)

### "500 Internal Server Error"
- Check database connection: `docker logs churchmanager-sql`
- Verify migrations applied: `docker exec churchmanager-sql /opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P "AdminPass@123" -Q "SELECT * FROM __EFMigrationsHistory"`
- Review request body format

## 📖 Documentation

- **POSTMAN_GUIDE.md** - Detailed Postman usage & workflows
- **PHASE3_COMPLETE.md** - Phase 3 implementation summary
- **churchmng.md** - Original requirements & data model

## 🔄 Deployment

### Staging/Production
1. Configure connection string in `appsettings.Production.json`
2. Set JWT secret in environment variables
3. Run migrations: `dotnet ef database update`
4. Deploy Docker image to registry
5. Scale containers as needed

### Backup
```bash
# Backup SQL Server database
docker exec churchmanager-sql /opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P "AdminPass@123" -Q "BACKUP DATABASE [ChurchManager] TO DISK = '/var/opt/mssql/backup/church_manager.bak'"
```

## 📞 Support & Contribution

For issues, feature requests, or improvements:
1. Check existing documentation
2. Review Phase 3 complete summary
3. Test with Postman collection
4. Check Docker logs for errors

## 📅 Version History

- **v0.1.0** (2026-07-06) - Phase 3 Events Module + Postman Collection
  - Added Evenement, EvenementParticipant, TypeEvenement models
  - Implemented EvenementsController with 9 endpoints
  - Generated complete Postman collection (40+ requests)
  - Updated documentation

- **v0.0.3** - Phase 2 Organisations Enrichment
- **v0.0.2** - Phase 1 Members & Persons Enrichment  
- **v0.0.1** - RBAC & Authentication Foundation

## 📜 License

Proprietary - Church Management System

---

**Last Updated**: 2026-07-06 21:30 UTC  
**Status**: ✅ Phase 3 Complete - Ready for Testing & Phase 4 Planning
