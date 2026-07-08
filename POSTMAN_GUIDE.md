# Church Manager API - Postman Collection Guide

## Overview
Complete Postman collection for Church Manager API with all Phase 1-3 endpoints + Authentication.

## Fichier Collection
- **File**: `Church_Manager_API.postman_collection.json`
- **Import in Postman**: File → Import → Select JSON file

## Setup Instructions

### 1. Import Collection
1. Open Postman
2. Click **Import** button
3. Select **Church_Manager_API.postman_collection.json**
4. Collection will appear in left sidebar

### 2. Set Environment Variables
- **base_url**: `http://localhost:8080` (default, adjust if different)
- **token**: Leave empty initially, will be set after login

### 3. First Request - Login
1. Navigate to **Authentication → Login**
2. Default credentials:
   - Email: `admin@church.com`
   - Password: `AdminPass@123`
3. Click **Send**
4. Copy the `token` from response
5. Click **Environments** (top right)
6. Set `token` variable with copied value

---

## API Endpoints Structure

### Authentication (0 endpoints - already available)
- `POST /api/auth/login` - Login & get JWT token
- `POST /api/auth/logout` - Logout
- `GET /api/auth/me` - Get current user info

### Members - Phase 1
- `GET /api/membres` - Get all members (paginated)
- `GET /api/membres/{id}` - Get member by ID
- `POST /api/membres` - Create new member
- `PUT /api/membres/{id}` - Update member
- `DELETE /api/membres/{id}` - Delete member

### Persons
- `GET /api/personnes` - Get all persons
- `GET /api/personnes/{id}` - Get person by ID
- `POST /api/personnes` - Create person
- `PUT /api/personnes/{id}` - Update person
- `DELETE /api/personnes/{id}` - Delete person

### Organisations - Phase 2
- `GET /api/organisations` - Get all organisations
- `GET /api/organisations/{id}` - Get organisation by ID
- `POST /api/organisations` - Create organisation
- `PUT /api/organisations/{id}` - Update organisation
- `DELETE /api/organisations/{id}` - Delete organisation
- `POST /api/organisations/{id}/members` - Assign member
- `GET /api/organisations/{id}/members` - Get org members

### Events - Phase 3
- `GET /api/evenements` - Get all events
- `GET /api/evenements/{id}` - Get event by ID
- `POST /api/evenements` - Create event
- `PUT /api/evenements/{id}` - Update event
- `DELETE /api/evenements/{id}` - Delete event
- `POST /api/evenements/{id}/participants` - Add participant
- `GET /api/evenements/{id}/participants` - Get participants
- `GET /api/evenements/{id}/participants/{participantId}` - Get participant
- `PUT /api/evenements/{id}/participants/{participantId}` - Update participant
- `DELETE /api/evenements/{id}/participants/{participantId}` - Remove participant

### Reference Data
- `GET /api/typeevenements` - Event types
- `GET /api/typeorganisations` - Organisation types
- `GET /api/sexes` - Gender/Sex reference data
- `GET /api/situationsmatrimoniales` - Marital status options
- `GET /api/modecontacts` - Contact mode types

---

## Sample Workflows

### Workflow 1: Create Complete Member Record
1. **Create Person** → POST /api/personnes
   - Response contains `personneId`
2. **Create Member** → POST /api/membres
   - Link to `personneId` from step 1

### Workflow 2: Create Event & Add Participants
1. **Create Event** → POST /api/evenements
   - Response contains `evenementId`
2. **Add Participants** → POST /api/evenements/{id}/participants
   - Repeat for multiple participants
3. **Get Participants** → GET /api/evenements/{id}/participants
   - Verify all added

### Workflow 3: Organize Members in Department
1. **Get Organisations** → GET /api/organisations (find target org)
2. **Get All Members** → GET /api/membres
3. **Assign Member** → POST /api/organisations/{id}/members
   - Link member to organisation

---

## Authentication Requirements
- **All endpoints** require JWT Bearer token in header:
  ```
  Authorization: Bearer <token>
  ```
- Token expires after configured duration (default 24 hours)
- Login again if receiving 401 Unauthorized

## Error Handling
- **400 Bad Request**: Check request body format & required fields
- **401 Unauthorized**: Token missing or expired, login again
- **403 Forbidden**: Insufficient permissions for this role
- **404 Not Found**: Resource ID doesn't exist
- **500 Internal Server Error**: Server error, check Docker logs

## Testing Best Practices
1. **Always login first** before other requests
2. **Test GET endpoints** before POST to verify data exists
3. **Use IDs from responses** for subsequent requests
4. **Check pagination** parameters (skip=0, take=50)
5. **Verify timestamps** are in ISO 8601 format

## Common Issues & Solutions

### "Connection refused" on http://localhost:8080
- Verify Docker containers are running: `docker-compose ps`
- Rebuild if needed: `docker-compose up -d`
- Wait 10-15 seconds for API to start

### "401 Unauthorized" on all requests
- Login first: `POST /api/auth/login`
- Copy token and set in environment variable
- Verify "Authorization" header format: `Bearer <token>`

### "400 Bad Request" on POST/PUT
- Check request body format (raw JSON)
- Verify all required fields are present
- Use sample request bodies from collection as template

---

## Server Details
- **URL**: http://localhost:8080
- **Database**: SQL Server (mssql)
- **Port**: 8080
- **Container**: churchmanager-api
- **Status Check**: `docker logs churchmanager-api`

## Next Steps
- Customize request bodies for your test data
- Create test scripts in Postman (Pre-request/Tests tabs)
- Set up automated test runs with Newman
- Export results for CI/CD pipeline
