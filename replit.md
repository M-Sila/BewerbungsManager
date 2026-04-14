# Bewerbungsmanager

## Overview

A professional multi-user job application tracking web app (portfolio project) built in a pnpm monorepo.

## Architecture

### Backend (`artifacts/bewerbungsmanager-api/`)
- **Framework**: ASP.NET Core Web API (.NET 10)
- **Database**: PostgreSQL via EF Core (Npgsql)
- **Auth**: JWT access tokens + refresh tokens (stored in `RefreshTokens` table)
- **Port**: .NET listens on 5001; Node.js proxy (port 8080) forwards all requests
- **Start**: `bash artifacts/bewerbungsmanager-api/start.sh` (starts .NET in background, waits for /api/healthz, then starts Node proxy)
- **Roles**: `Admin` and `User`

### Frontend (`artifacts/bewerbungsmanager/`)
- **Framework**: React + Vite (TypeScript)
- **Routing**: wouter
- **Data fetching**: @tanstack/react-query
- **UI**: Tailwind CSS + shadcn/Radix UI components
- **API Client**: Generated types/hooks at `lib/api-client-react/` (do NOT edit generated files in `src/generated/`)
- **Auth**: JWT stored in localStorage keys `bm_access_token` and `bm_refresh_token`

### Node.js Proxy (`artifacts/api-server/`)
- Express server with `http-proxy-middleware`
- Proxies all requests from port 8080 → port 5001 (.NET)
- Runs as part of `start.sh`

## Key Technical Details

### Port Setup
- .NET: 5001 (ASPNETCORE_URLS=http://0.0.0.0:5001)
- Node proxy: 8080 (the Replit-managed port)
- Frontend Vite dev server: auto-assigned by Replit

### Database Schema
All tables created with raw SQL in `DataSeeder.cs`. EF Core uses these tables directly.
Key tables: Users, RefreshTokens, Applications, ApplicationTags, ApplicationAttachments, Documents, CoverLetterTemplates, GeneratedCoverLetters, AuditLogs, AiUsageLogs, IntegrationAccounts, IntegrationSyncLogs

### Seeded Credentials
- Admin: `admin@bewerbungsmanager.de` / `Admin123!`
- User 1: `max@example.de` / `User123!` (14 applications)
- User 2: `anna@example.de` / `User123!` (5 applications)

### API Client Mutation Signatures
All generated mutation hooks use `{ data: BodyType<T> }` wrapper:
- `loginMutation.mutateAsync({ data: { email, password } })`
- `registerMutation.mutateAsync({ data: { firstName, lastName, email, password } })`
- `logoutMutation.mutateAsync({ data: { refreshToken } })`
- `createMutation.mutateAsync({ data: formData })`
- `updateMutation.mutateAsync({ id: string, data: formData })`
- `deleteMutation.mutateAsync({ id: string })`

### Query Option Signatures (note: `getGetApplicationQueryOptions` takes id directly)
- `getGetApplicationQueryOptions(id: string)` — NOT `{ id }`
- `getGetDashboardSummaryQueryOptions(options?)` — no id parameter
- `getGetProfileQueryOptions(options?)` — no id parameter

### Vite Config Deduplication
`vite.config.ts` includes `dedupe: ["react", "react-dom", "@tanstack/react-query"]` to prevent duplicate React/React Query instances from the workspace library package.

## Routes
- `/login` — Login page (public)
- `/register` — Register page (public)
- `/` — Dashboard (protected)
- `/applications` — Applications list (protected)
- `/applications/new` — New application form (protected)
- `/applications/:id` — Application detail/edit (protected)
- `/profile` — User profile (protected)
- `/admin` — Admin panel (protected, Admin role only)

## API Endpoints
- `POST /api/auth/login` — Login
- `POST /api/auth/register` — Register
- `POST /api/auth/logout` — Logout
- `POST /api/auth/refresh` — Refresh token
- `GET /api/applications` — List applications (paginated)
- `POST /api/applications` — Create application
- `GET /api/applications/:id` — Get application
- `PUT /api/applications/:id` — Update application
- `DELETE /api/applications/:id` — Delete application
- `GET /api/dashboard/summary` — Dashboard stats
- `GET /api/profile` — Get profile
- `PUT /api/profile` — Update profile
- `POST /api/profile/change-password` — Change password
- `GET /api/admin/stats` — Admin statistics
- `GET /api/admin/users` — List all users
- `POST /api/admin/users/:id/toggle-active` — Toggle user active status
- `POST /api/admin/users/:id/role` — Change user role
- `GET /api/healthz` — Health check
