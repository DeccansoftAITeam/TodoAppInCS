const API_BASE = "http://localhost:8000/api";

async function request(path, options = {}) {
  // Make HTTP request to API endpoint with JSON content-type header and merge any additional options
  const res = await fetch(`${API_BASE}${path}`, {
    headers: { "Content-Type": "application/json" },
    ...options,
  });
  // Return null for successful requests with no content (204 status)
  if (res.status === 204) return null;
  if (!res.ok) {
    let detail = `Request failed (${res.status})`;
    try {
      const data = await res.json();
      detail = data.detail || detail;
    } catch (_) {
      /* ignore non-json error body */
    }
    throw new Error(detail);
  }
  return res.json();
}

export async function fetchTodos(filters = {}) {
  const params = new URLSearchParams();
  if (filters.completed !== undefined && filters.completed !== "all") {
    if (filters.completed === "completed") params.set("completed", "true");
    if (filters.completed === "pending") params.set("completed", "false");
  }
  if (filters.priority && filters.priority !== "all") {
    params.set("priority", filters.priority);
  }
  if (filters.category && filters.category !== "all") {
    params.set("category", filters.category);
  }
  const query = params.toString();
  return request(`/todos${query ? `?${query}` : ""}`);
}

export async function fetchStats() {
  return request("/todos/stats");
}

export async function createTodo(todo) {
  return request("/todos", {
    method: "POST",
    body: JSON.stringify(todo),
  });
}

export async function updateTodo(id, updates) {
  return request(`/todos/${id}`, {
    method: "PUT",
    body: JSON.stringify(updates),
  });
}

export async function deleteTodo(id) {
  return request(`/todos/${id}`, { method: "DELETE" });
}