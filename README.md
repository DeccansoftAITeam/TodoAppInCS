# Todo App

This project contains a Python FastAPI backend and a React frontend for a simple todo application.

## Prerequisites

- Python 3.10+
- Node.js 18+
- npm

## Backend (Python / FastAPI)

1. Open a terminal and navigate to the backend folder:
   ```bash
   cd backend
   ```

2. Create and activate a virtual environment (Windows PowerShell):
   ```powershell
   py -m venv .venv
   .\.venv\Scripts\Activate.ps1
   ```

3. Install the Python dependencies:
   ```bash
   pip install -r requirements.txt
   ```

4. Start the backend server:
   ```bash
   uvicorn main:app --reload
   ```

5. The API will be available at:
   - http://127.0.0.1:8000
   - Health check: http://127.0.0.1:8000/api/health

## Frontend (React / Vite)

1. Open a second terminal and navigate to the frontend folder:
   ```bash
   cd frontend
   ```

2. Install the frontend dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm run dev
   ```

4. The frontend will be available at:
   - http://localhost:5173

## Running Both Together

- Start the backend first.
- Then start the frontend in a separate terminal.
- Open http://localhost:5173 in your browser to use the app.

## Notes

- The frontend expects the backend API to be running on port 8000.
- If you use a different port or host, update the API configuration in the frontend code accordingly.
