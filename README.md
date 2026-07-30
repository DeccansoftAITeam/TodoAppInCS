# MyTaskManager — Todo App

My anytime assistant for tracking my tasks, built with a **React + Vite** frontend and a **FastAPI + SQLite** backend.

## Features

- Create, edit, toggle, and delete tasks
- Per-task priority (low / medium / high) and optional description
- Filter by status (all / active / done) and by priority
- Live stats bar with completion progress
- Clean, responsive, accessible UI

## Project layout

```
TodosInCS/
├── backend/        FastAPI app (SQLite via SQLAlchemy)
│   ├── main.py         FastAPI routes
│   ├── crud.py         DB operations
│   ├── models.py       ORM models
│   ├── schemas.py      Pydantic schemas
│   ├── database.py     Session/engine setup
│   └── requirements.txt
└── frontend/       React + Vite SPA
    └── src/
        ├── App.jsx
        ├── api.js
        ├── index.css
        └── components/
```

## Prerequisites

- **Python 3.11 or newer** — verified on 3.14 (use Python 3.11–3.13 if you hit wheel/compile issues on the very newest 3.14)
- **Node.js 18+** and npm

> The backend runs inside an isolated Python virtual environment so it never touches your global Python install. Steps for Windows (PowerShell/CMD), macOS, and Linux are shown below.

## Running the backend (FastAPI + SQLite)

### 1. Create a virtual environment

Open a terminal in the project root and navigate into `backend`:

```bash
cd backend
```

Create the virtual environment named `.venv`:

```bash
python -m venv .venv
```

### 2. Activate the virtual environment

**Windows — PowerShell:**

```powershell
.\.venv\Scripts\Activate.ps1
```

> If PowerShell blocks the script, enable scripts for your session once:
> ```powershell
> Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
> ```

**Windows — Command Prompt (cmd):**

```cmd
.venv\Scripts\activate.bat
```

**macOS / Linux (bash, zsh):**

```bash
source .venv/bin/activate
```

You'll know it worked when the prompt is prefixed with `(.venv)`.

### 3. Install the backend dependencies (inside the venv)

```bash
python -m pip install --upgrade pip
pip install -r requirements.txt
```

### 4. Start the FastAPI server

```bash
uvicorn main:app --reload --port 8000
```

You should see output like:

```
INFO:     Uvicorn running on http://127.0.0.1:8000 (Press CTRL+C to quit)
INFO:     Application startup complete.
```

- The SQLite database file `todos.db` is created automatically in `backend/` on first run.
- Interactive API docs (Swagger UI): http://localhost:8000/docs
- ReDoc docs: http://localhost:8000/redoc

> Leave this terminal running. Open a **second terminal** for the frontend.

## Running the frontend (React + Vite)

### 1. Install dependencies

In a new terminal, from the project root:

```bash
cd frontend
npm install
```

### 2. Start the dev server

```bash
npm run dev
```

### 3. Open the app

Vite prints a local URL (default): http://localhost:5173 — open it in your browser.

> The frontend talks to the backend at `http://localhost:8000/api`. The backend's CORS
> config already allows `http://localhost:5173`, so no extra setup is needed.

## Running the C# backend (ASP.NET Core + SQLite)

The `csharp-backend/` folder contains the same todo API implemented in C# with ASP.NET Core,
Entity Framework Core, and SQLite. It exposes the same `/api/todos*` endpoints and JSON shape
as the Python backend, so the React frontend works with either implementation.

### 1. Start the C# backend

From the project root:

```bash
cd csharp-backend
dotnet restore          # first time only
dotnet run
```

The API listens on `http://localhost:8000`.

### 2. Start the frontend

In a second terminal:

```bash
cd frontend
npm install             # first time only
npm run dev -- --port 5174
```

If port `5173` is already in use, Vite will automatically fall back to another port such as
`5174`. Open the URL shown in the terminal.

### 3. Verify the app

Open the frontend in your browser and confirm it can load todo data from the C# API at
`http://localhost:8000`.

## Full quick-start (copy-paste)

**Windows — PowerShell (two terminals):**

```powershell
# Terminal 1 — backend
cd backend
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install --upgrade pip
pip install -r requirements.txt
uvicorn main:app --reload --port 8000
```

```powershell
# Terminal 2 — frontend
cd frontend
npm install
npm run dev
```

**macOS / Linux (bash — two terminals):**

```bash
# Terminal 1 — backend
cd backend
python3 -m venv .venv
source .venv/bin/activate
python -m pip install --upgrade pip
pip install -r requirements.txt
uvicorn main:app --reload --port 8000
```

```bash
# Terminal 2 — frontend
cd frontend
npm install
npm run dev
```

## Stopping the app

- **Backend:** press `Ctrl+C` in the backend terminal. To leave the venv, run `deactivate`.
- **Frontend:** press `Ctrl+C` in the frontend terminal.

## Re-running later

You only create the venv and install dependencies once. After that, simply:

```bash
# Backend
cd backend
.\.venv\Scripts\Activate.ps1          # Windows PowerShell
# source .venv/bin/activate            # macOS/Linux
uvicorn main:app --reload --port 8000

# Frontend
cd frontend
npm run dev
```

## Alternative backend: C# / ASP.NET Core Web API

The `csharp-backend/` folder contains a fully equivalent backend written in **C# (ASP.NET Core)**
using **Entity Framework Core** and **SQLite**. It exposes the **same endpoints and JSON shape**
(snake_case `created_at`/`updated_at`) as the Python backend, so the React frontend works with
either backend unchanged — just pick which one you run on port 8000.

```
csharp-backend/
├── Program.cs                 App startup: EF Core, CORS, snake_case JSON, EnsureCreated
├── TodoApi.csproj             Project file (net10.0, EF Core Sqlite)
├── appsettings.json           SQLite connection string
├── Data/TodoContext.cs        EF Core DbContext
├── Models/Todo.cs             Todo entity
├── Dtos/TodoDtos.cs           Request/response DTOs
└── Controllers/
    ├── TodosController.cs     CRUD + stats endpoints
    └── HealthController.cs    /api/health
```

### Prerequisites

- **.NET SDK 9 or 10** — verify with `dotnet --version`

### Running the C# backend

> Stop the Python backend first if it's running on port 8000 (the two are alternatives and
> cannot bind the same port at the same time).

```bash
cd csharp-backend
dotnet restore          # first time only
dotnet build
dotnet run              # serves http://localhost:8000
```

- The SQLite database file `todos.db` is created automatically in `csharp-backend/` on first run.
- The default launch profile (`Properties/launchSettings.json`) binds `http://localhost:8000`
  to match the frontend's `API_BASE`.
- OpenAPI/Swagger-style doc is available in Development at http://localhost:8000/openapi/v1.json.

### Switching backends

Both backends implement the identical `/api/todos*` contract, so you only need to change which
process listens on port 8000 — no frontend changes required.

```bash
# Python backend
cd backend && (.venv active) && uvicorn main:app --reload --port 8000

# C# backend
cd csharp-backend && dotnet run
```

## API endpoints

| Method | Path | Description |
| --- | --- | --- |
| GET | `/api/todos` | List todos (optional filters: `completed`, `priority`) |
| GET | `/api/todos/stats` | Aggregate stats |
| POST | `/api/todos` | Create a todo |
| GET | `/api/todos/{id}` | Get a single todo |
| PUT | `/api/todos/{id}` | Update a todo |
| DELETE | `/api/todos/{id}` | Delete a todo |

## Troubleshooting

- **`pydantic-core` fails to build / `maturin` / Rust errors during `pip install`:**
  you're on a Python version (e.g. 3.14) with no prebuilt wheel for the pinned versions.
  Either use Python 3.11–3.13 for the venv (`py -3.11 -m venv .venv` on Windows),
  or `pip install --upgrade pydantic` to pull a version that ships a wheel for your Python.
- **PowerShell says `Activate.ps1 cannot be loaded because running scripts is disabled`:**
  run `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser` once.
- **`python: command not found` (macOS/Linux):** use `python3` instead.
- **Frontend can't reach the backend / CORS error:** make sure the backend is running on
  port 8000. The dev server must be `http://localhost:5173` (the origin the backend allows).