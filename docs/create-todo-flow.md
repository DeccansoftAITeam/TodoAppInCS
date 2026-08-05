# Create Todo Data Flow

## Overview
When a user creates a new todo, the frontend form builds a payload and sends it to the backend API. FastAPI validates the payload, SQLAlchemy persists it to the database, and the frontend refreshes the list and stats.

## Sequence Diagram

```mermaid
sequenceDiagram
    autonumber
    actor User
    participant UI as React UI (TodoForm/App)
    participant Client as Frontend API Client (fetch)
    participant API as FastAPI Endpoint (/api/todos)
    participant Schema as Pydantic Validation (TodoCreate)
    participant CRUD as CRUD Layer (create_todo)
    participant ORM as SQLAlchemy ORM (Todo model)
    participant DB as Database (todos table)

    User->>UI: Fill title/description/priority and submit
    UI->>UI: Build payload + basic client checks
    UI->>Client: createTodo(payload)
    Client->>API: POST /api/todos (JSON)

    API->>Schema: Validate request body
    alt Validation fails
        Schema-->>API: Validation errors
        API-->>Client: 422 Unprocessable Entity
        Client-->>UI: Throw error
        UI-->>User: Show error alert
    else Validation passes
        Schema-->>API: TodoCreate object
        API->>CRUD: create_todo(db, todo)
        CRUD->>ORM: Todo(**todo.model_dump())
        CRUD->>DB: INSERT todo row
        CRUD->>DB: COMMIT
        CRUD->>DB: REFRESH inserted row
        DB-->>CRUD: Persisted row (id, timestamps)
        CRUD-->>API: Created Todo entity
        API-->>Client: 201 Created + TodoOut JSON
        Client-->>UI: Created todo data
        UI->>Client: Refresh list/stats (GET /todos, GET /todos/stats)
        Client-->>UI: Updated todos and stats
        UI-->>User: Render updated task list
    end
```

## Step-by-Step With Code Locations

1. User submits create form in `frontend/src/components/TodoForm.jsx` (handleSubmit).
2. Form sends payload through `onCreate` in `frontend/src/components/TodoForm.jsx`.
3. App handles creation in `frontend/src/App.jsx` using `handleCreate` and then `refresh`.
4. API client sends `POST /todos` in `frontend/src/api.js` via `createTodo`.
5. FastAPI route receives request in `backend/main.py` (`@app.post("/api/todos")`).
6. Pydantic validates body with `TodoCreate` in `backend/schemas.py`.
7. CRUD persists todo in `backend/crud.py` (`create_todo`).
8. ORM model maps DB columns in `backend/models.py` (`Todo`).
9. API responds with `TodoOut` in `backend/schemas.py`.
10. Frontend reloads list and stats in `frontend/src/App.jsx`.

## Key Code Snippets

### Frontend payload creation (TodoForm)

```jsx
await onCreate({
  title: title.trim(),
  description: description.trim(),
  priority,
  completed: false,
});
```

### Frontend API call (api.js)

```javascript
export async function createTodo(todo) {
  return request("/todos", {
    method: "POST",
    body: JSON.stringify(todo),
  });
}
```

### Backend route (FastAPI)

```python
@app.post("/api/todos", response_model=schemas.TodoOut, status_code=status.HTTP_201_CREATED)
def create_todo(todo: schemas.TodoCreate, db: Session = Depends(get_db)):
    return crud.create_todo(db, todo)
```

### Backend persistence (CRUD)

```python
def create_todo(db: Session, todo: schemas.TodoCreate) -> models.Todo:
    db_todo = models.Todo(**todo.model_dump())
    db.add(db_todo)
    db.commit()
    db.refresh(db_todo)
    return db_todo
```
