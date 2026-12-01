# 📝 Simple Notes — Full-Stack App (.NET Core + React + PostgreSQL)

A full-stack web application for managing simple notes with user authentication and full CRUD operations, built following **Clean Architecture** principles and **Test-Driven Development (TDD)** without Entity Framework, Dapper, or Mediator.

## 📌 User Story

> *"As a registered user, I want to sign in to the application so I can create, view, edit, and delete my simple notes quickly and stay organized, keeping my data isolated from other users with a clean web interface."*

## 🏗️ Architecture & Technical Constraints

The solution (`SimpleNotes.slnx`) is organized around separation of concerns and dependency inversion across the API, business logic, data access, tests, and frontend:

* **`SimpleNotes.Api`**: ASP.NET Core Web API project containing:
  * `Controllers/`: HTTP endpoints for authentication/users and notes CRUD, delegating work to application/business services.
  * `Services/`: Business logic, input/domain validation, per-user ownership checks, and authentication workflows, decoupled from HTTP details and raw SQL/database drivers (invoked directly without the *Mediator* pattern).
  * `Models/`: Domain entities, DTOs, and repository/service abstractions.
  * `Data/`: PostgreSQL data access using **ADO.NET (`Npgsql`)** with explicit parameterized queries, plus password hashing and token handling. Does not use **Entity Framework** or **Dapper**.
  * `Program.cs` & `appsettings*.json`: Dependency injection wiring, authentication/middleware configuration, and PostgreSQL connection settings.
* **`SimpleNotes.Tests`**: Unit test project built with a **TDD** approach covering business logic, data access, and API endpoints/controllers.
* **`web/simple-notes`**: Responsive **React + TypeScript** web frontend (`App.tsx`, `main.tsx`, `src/pages`, `src/services`, `src/assets`) with clean component and state organization for sign-in and note CRUD operations.

## 🗄️ Data Model (PostgreSQL)

The PostgreSQL schema enables the `pgcrypto` extension and defines two tables (`users` and `notes`) with seeded demo user credentials:

```sql
CREATE EXTENSION IF NOT EXISTS pgcrypto;

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(100) UNIQUE NOT NULL,
    name VARCHAR(50) NOT NULL,
    password_hash TEXT NOT NULL
);

CREATE TABLE notes (
    id SERIAL PRIMARY KEY,
    note_title VARCHAR(100) NOT NULL,
    note_content TEXT,
    creation_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    owner_id INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE
);
```

### Summary of Tables & Columns

1. **`users`**
   * `id` (`SERIAL PRIMARY KEY`): Unique integer user identifier.
   * `username` (`VARCHAR(100) UNIQUE NOT NULL`): Unique username/email used to sign in.
   * `name` (`VARCHAR(50) NOT NULL`): User's display name.
   * `password_hash` (`TEXT NOT NULL`): Bcrypt password hash generated via `crypt(..., gen_salt('bf'))`.

2. **`notes`**
   * `id` (`SERIAL PRIMARY KEY`): Unique integer note identifier.
   * `note_title` (`VARCHAR(100) NOT NULL`): Title of the note.
   * `note_content` (`TEXT`): Optional body text of the note.
   * `creation_date` (`TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP`): Timestamp when the note was created.
   * `owner_id` (`INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE`): Foreign key referencing `users(id)` and cascading deletes when a user is removed.

## 🔌 Main API Endpoints

### Authentication & Users

* `POST /api/auth/login` — Authenticates an existing user (`username`, password) set a cookie.

### Notes (Protected CRUD)

* `GET /api/notes/getall` — Lists notes owned by the authenticated user (`owner_id`).
* `POST /api/notes/create` — Creates a new note (`note_title`, `note_content`) for the authenticated user.
* `PUT /api/notes/update` — Updates an existing note (`id`, `note_title`, `note_content`) owned by the authenticated user.
* `DELETE /api/notes/delete` — Deletes a note (`id`) owned by the authenticated user.

## 🔐 Seeded Data & Demo Credentials

## ⚙️ Prerequisites

* [.NET SDK](https://dotnet.microsoft.com/) (8.0 or later)
* [Node.js](https://nodejs.org/) (18 or later) and `npm`
* [PostgreSQL](https://www.postgresql.org/) (local installation or Docker container)

## 🚀 Setup & Running Locally

### 1. Clone the repository

```bash
git clone <repository-url>
cd <repository-folder>
```

### 2. Configure and initialize PostgreSQL

Create the database and execute the schema and user seed script:

```bash
psql -U postgres -c "CREATE DATABASE simplenotes_db;"
psql -U postgres -d simplenotes_db -f database/init.sql
```

### 3. Configure and run the Backend (.NET Core)

Configure your PostgreSQL connection string and authentication settings in `SimpleNotes.Api/appsettings.Development.json` (or environment variables), then run:

```bash
cd SimpleNotes.Api
dotnet restore
dotnet run
```

The API will start on the configured local port (for example, `https://localhost:7001` or `http://localhost:5000`).

### 4. Run unit tests

From the solution root (`SimpleNotes.slnx`):

```bash
dotnet test
```

### 5. Configure and run the Frontend (React + TypeScript)

In a separate terminal:

```bash
cd web/simple-notes
npm install
npm run dev
```

Open the local URL shown by Vite/React (for example, `http://localhost:5173`) in your browser.

## 📁 Repository Layout

```text
├── SimpleNotes.Api/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── Properties/
│   ├── Services/
│   ├── Program.cs
│   ├── SimpleNotes.Api.csproj
│   ├── SimpleNotes.Api.http
│   ├── appsettings.json
│   └── appsettings.Development.json
├── SimpleNotes.Tests/
├── SimpleNotes.slnx
└── web/
    └── simple-notes/
        ├── public/
        ├── src/
        │   ├── assets/
        │   ├── pages/
        │   ├── services/
        │   ├── App.css
        │   ├── App.tsx
        │   ├── index.css
        │   └── main.tsx
        ├── index.html
        ├── eslint.config.js
        └── README.md
```
