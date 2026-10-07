# CinTags API

Backend service for **CinTags**, a film and TV series review platform. Users rate titles, write reviews, attach tags to their reviews and like other users' reviews. Films can be discovered by the tags the community uses in its reviews.

Built with ASP.NET Core Web API, Entity Framework Core and PostgreSQL. Authentication uses JWT, and film data can be imported from the OMDb API.

---

## Table of contents

- [Tech stack](#tech-stack)
- [Architecture](#architecture)
- [Project structure](#project-structure)
- [Getting started](#getting-started)
- [Configuration](#configuration)
- [Database and migrations](#database-and-migrations)
- [Authentication](#authentication)
- [API endpoints](#api-endpoints)
- [Business rules](#business-rules)
- [Data model](#data-model)
- [Error format](#error-format)
- [Known limitations and roadmap](#known-limitations-and-roadmap)

---

## Tech stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core Web API |
| ORM | Entity Framework Core (Npgsql provider) |
| Database | PostgreSQL |
| Authentication | JWT Bearer (HMAC-SHA256) |
| Password storage | PBKDF2 (SHA-256, 100,000 iterations, 16-byte salt) |
| External service | OMDb API (named client via `IHttpClientFactory`) |
| Documentation | Swagger / OpenAPI (with JWT support) |

## Architecture

The project follows a layered architecture. Each layer depends on the one below it only through interfaces, and all dependencies are registered with the DI container in `Program.cs`.

```
HTTP request
   │
   ▼
Controllers          → Request/response handling, authorization, HTTP status codes
   │  (DTO)
   ▼
Services  (BLL)      → Business rules, DTO ↔ entity mapping, OMDb integration
   │  (Entity)
   ▼
Repositories (DAL)   → EF Core queries
   │
   ▼
AppDbContext ──► PostgreSQL
```

- **Controllers** contain no business logic; they call services and translate results into HTTP responses.
- **Services** enforce business rules (e.g. one review per user per film, average rating updates).
- **Repositories** abstract data access; services never use the `DbContext` directly.
- **DTOs** are the public contract; entities are never returned from the API.
- Services and repositories are registered as `Scoped`; `JwtTokenGenerator` and `PasswordHasher` as `Singleton`.

## Project structure

```
Cintags.API/
├── Controllers/            # AuthController, UserController, FilmController, ReviewController, TagController
├── Services/
│   ├── Interfaces/         # IAuthService, IUserService, IFilmService, IReviewService, ITagService, IOmdbService
│   └── Implementations/
├── Repositories/
│   ├── Interfaces/         # IUserRepository, IFilmRepository, IReviewRepository, ITagRepository, IReviewLikeRepository
│   └── Implementations/
├── Models/                 # User, Film, Review, Tag, FilmTag, ReviewTag, ReviewLike
├── DTOs/
│   ├── Auth/               # RegisterDto, LoginDto, AuthResponseDto, UserDto, UpdateUserDto
│   ├── Film/               # FilmDto, CreateFilmDto, UpdateFilmDto, FilmSearchDto, OmdbFilmDto
│   ├── Review/             # ReviewDto, CreateReviewDto, UpdateReviewDto, ReviewSearchDto
│   └── Tag/                # TagDto, CreateTagDto, TagStatisticsDto, FilmTagStatDto
├── Data/                   # AppDbContext
├── Helpers/                # JwtTokenGenerator, PasswordHasher
├── Migrations/
├── appsettings.json
└── Program.cs
```

## Getting started

### Prerequisites

- .NET SDK (matching the `TargetFramework` in the `.csproj`)
- PostgreSQL 13+
- (Optional) EF Core CLI for creating migrations: `dotnet tool install --global dotnet-ef`
- An OMDb API key: <https://www.omdbapi.com/apikey.aspx>

### Steps

```bash
# 1. Clone the repository
git clone <repo-url>
cd Cintags.API

# 2. Restore dependencies
dotnet restore

# 3. Create the database in PostgreSQL
createdb cintags_db

# 4. Set secrets (see Configuration)
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=cintags_db;Username=postgres;Password=<password>"
dotnet user-secrets set "JwtSettings:SecretKey" "<random-key-at-least-32-characters>"

# 5. Run
dotnet run
```

Pending migrations are **applied automatically on startup** (`Database.MigrateAsync()`), so there is no need to run `dotnet ef database update` separately.

In the Development environment, the Swagger UI is available at `/swagger`. The port is shown in the console output or in `Properties/launchSettings.json`.

## Configuration

Settings are read from `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=cintags_db;Username=postgres;Password=<password>"
  },
  "JwtSettings": {
    "SecretKey": "<random-key-at-least-32-characters>",
    "Issuer": "CinTagsAPI",
    "Audience": "CinTagsClient",
    "ExpiryInMinutes": 1440
  },
  "OmdbSettings": {
    "ApiKey": "<omdb-api-key>"
  }
}
```

| Key | Description |
|---|---|
| `ConnectionStrings:DefaultConnection` | PostgreSQL connection string |
| `JwtSettings:SecretKey` | Token signing key. Must be at least 32 characters for HMAC-SHA256; the app will not start without it |
| `JwtSettings:Issuer` / `Audience` | Checked during token validation |
| `JwtSettings:ExpiryInMinutes` | Token lifetime (default 1440 min = 24 hours) |
| `OmdbSettings:ApiKey` | OMDb API key |

**CORS:** The `AllowFrontend` policy allows these origins: `http://localhost:5173`, `http://localhost:3000`, `http://localhost:5000`. Update the list in `Program.cs` for a different frontend URL.

## Database and migrations

Existing migrations:

| Migration | Contents |
|---|---|
| `InitialCreate` | Users, Films, Reviews, Tags, FilmTags, ReviewLikes tables |
| `AddProfileColorToUser` | Adds `ProfileColor` to users (default `#ffb8bf`) |
| `AddReviewTags` | `ReviewTags` table for the review–tag relationship |

To add a migration after changing the model:

```bash
dotnet ef migrations add <MigrationName>
dotnet ef database update   # or simply restart the app
```

## Authentication

1. Get a token from `POST /api/auth/register` or `POST /api/auth/login`.
2. Send it in the header of protected endpoints:
   ```
   Authorization: Bearer <token>
   ```
3. In Swagger, click **Authorize** (top right) and enter `Bearer <token>`.

The token carries the user ID (`sub`), email, username, first name and last name claims. Validation checks issuer, audience, signature and lifetime; `ClockSkew` is zero, so a token becomes invalid the moment it expires.

`POST /api/auth/logout` does not revoke anything on the server (JWT is stateless); the client is expected to discard the token.

### Example

```bash
curl -X POST http://localhost:<port>/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Doe",
    "username": "janedoe",
    "email": "jane@example.com",
    "password": "secret123"
  }'
```

Registration rules: first/last name 2–50 characters, username 3–50 characters, a valid email, password at least 6 characters. Username and email must be unique.

## API endpoints

🔒 = requires JWT. All routes are prefixed with `/api`.

### Auth — `/api/auth`

| Method | Path | Description |
|---|---|---|
| POST | `/register` | Register; returns token and user info |
| POST | `/login` | Log in; returns token |
| GET | `/me` 🔒 | Current user's details |
| POST | `/logout` 🔒 | Tells the client to discard the token |

### User — `/api/user`

| Method | Path | Description |
|---|---|---|
| GET | `/{userId}` | User details |
| GET | `/username/{username}` | Get by username |
| GET | `/search?username=` | Search by username |
| GET | `/` 🔒 | All users |
| PUT | `/{userId}` 🔒 | Update profile (own profile only; otherwise 403) |
| GET | `/{userId}/statistics` | Review count and watched count |
| DELETE | `/{userId}` 🔒 | Delete user |

### Film — `/api/film`

| Method | Path | Description |
|---|---|---|
| GET | `/?pageNumber=1&pageSize=20` | Films, newest first |
| GET | `/{filmId}` | Film details |
| GET | `/search?title=` | Title search (case-insensitive, partial match) |
| POST | `/search-by-tags` | Films that have **all** tags in the body (see Business rules) |
| GET | `/popular?count=10` | Top films by average rating |
| POST | `/fetch-omdb` | Import a film from OMDb by title; returns the existing record if present |
| POST | `/` 🔒 | Add a film manually |
| PUT | `/{filmId}` 🔒 | Update a film (only the fields sent are changed) |
| DELETE | `/{filmId}` 🔒 | Delete a film (its reviews are deleted too) |
| POST | `/{filmId}/tags` 🔒 | Add a tag to a film (body: `"tag-name"`) |
| DELETE | `/{filmId}/tags/{tagName}` 🔒 | Remove a tag from a film |
| GET | `/{filmId}/community-tags` | Tags used in the film's reviews, with usage counts |

`search-by-tags` example:

```bash
curl -X POST "http://localhost:<port>/api/film/search-by-tags?pageNumber=1&pageSize=20" \
  -H "Content-Type: application/json" \
  -d '["mind-bending", "slow-burn"]'
```

`fetch-omdb` example:

```bash
curl -X POST http://localhost:<port>/api/film/fetch-omdb \
  -H "Content-Type: application/json" \
  -d '{ "title": "Inception" }'
```

### Review — `/api/review`

| Method | Path | Description |
|---|---|---|
| GET | `/?pageNumber=1&pageSize=20` | All reviews |
| GET | `/{reviewId}` | Review details |
| GET | `/film/{filmId}` | Reviews for a film |
| GET | `/user/{userId}` | Reviews by a user |
| GET | `/user/{userId}/liked` | Reviews liked by a user |
| GET | `/top?count=4` | Most liked reviews |
| POST | `/` 🔒 | Create a review |
| PUT | `/{reviewId}` 🔒 | Update a review (author only) |
| DELETE | `/{reviewId}` 🔒 | Delete a review (author only) |
| POST | `/{reviewId}/like` 🔒 | Like |
| DELETE | `/{reviewId}/like` 🔒 | Remove like |

Read endpoints do not require a token; if one is sent, `isLikedByCurrentUser` is filled in for each review.

Create review example:

```bash
curl -X POST http://localhost:<port>/api/review \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "filmId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "rating": 85,
    "reviewText": "Brilliant editing, even better on a second watch.",
    "tags": ["mind-bending", "great-soundtrack"]
  }'
```

### Tag — `/api/tag`

| Method | Path | Description |
|---|---|---|
| GET | `/` | All tags |
| GET | `/{tagId}` | Tag details |
| GET | `/name/{tagName}` | Get by name |
| GET | `/popular?count=20` | Most used tags |
| GET | `/statistics` | Tag usage statistics |
| POST | `/` 🔒 | Create a tag |
| DELETE | `/{tagId}` 🔒 | Delete a tag |

## Business rules

- **One review per film:** A user can write only one review per film. Enforced in the service layer and guaranteed in the database by a unique index on `(UserId, FilmId)`.
- **Rating range:** `rating` is between 0 and 100.
- **Average rating:** When a review is created, updated or deleted, the film's `AverageRating` is recalculated (rounded to an integer).
- **Ownership:** Only the author can update or delete a review; only the owner can update a profile.
- **Tags are created on the fly:** If a review or film references a tag that does not exist, it is first added to `Tags`. When updating a review, sending `tags` replaces the whole list; omitting it leaves tags untouched.
- **Community tags:** A film's tags are derived primarily from the tags used in its reviews, ordered by frequency. If no review tags exist, tags attached directly to the film are shown.
- **Tag search (AND):** `search-by-tags` returns films whose review tags include **every** tag sent. Matching is case-insensitive; results are ordered by average rating.
- **No duplicate likes:** `(ReviewId, UserId)` is unique; a second like does not fail, it returns `"Already liked"`.
- **OMDb import:** A film with the same title is not fetched again. Year ranges such as `"2010–2015"` are parsed to the first year, runtime such as `"116 min"` to a number, and a placeholder image is used when there is no poster.
- **Cascading deletes:** Deleting a film or user removes its related reviews, likes and tag links.

## Data model

```
User 1──* Review *──1 Film
             │            │
             │ 1          │ 1
             *            *
         ReviewTag     FilmTag
             *            *
             │ 1          │ 1
             └──── Tag ───┘

User 1──* ReviewLike *──1 Review
```

| Table | Key fields | Constraints |
|---|---|---|
| `Users` | `UserId`, `Username`, `Email`, `PasswordHash`, `ProfileColor` | `Username` and `Email` unique |
| `Films` | `FilmId`, `Title`, `Genre`, `FilmType`, `Duration`, `Episode`, `AverageRating` | Index on `Title` |
| `Reviews` | `ReviewId`, `UserId`, `FilmId`, `Rating`, `ReviewText` | `(UserId, FilmId)` unique |
| `Tags` | `TagId`, `TagName` | `TagName` unique |
| `ReviewTags` | `ReviewId`, `TagId` | `(ReviewId, TagId)` unique |
| `FilmTags` | `FilmId`, `TagId` | `(FilmId, TagId)` unique |
| `ReviewLikes` | `ReviewId`, `UserId` | `(ReviewId, UserId)` unique |

All primary keys are `Guid`s; `CreatedAt` columns default to `CURRENT_TIMESTAMP` in the database.

## Error format

Errors are returned with a consistent JSON body:

```json
{ "message": "You have already reviewed this film" }
```

| Status | When |
|---|---|
| `400 Bad Request` | Validation error or business rule violation (e.g. duplicate review, existing film) |
| `401 Unauthorized` | Missing/invalid token, wrong credentials, modifying someone else's review |
| `403 Forbidden` | Updating someone else's profile |
| `404 Not Found` | Resource not found |
| `500 Internal Server Error` | Unexpected error; the body also includes an `error` field |
