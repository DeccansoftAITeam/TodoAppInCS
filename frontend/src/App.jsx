import { useCallback, useEffect, useState } from "react";
import Header from "./components/Header.jsx";
import StatsBar from "./components/StatsBar.jsx";
import TodoForm from "./components/TodoForm.jsx";
import TodoList from "./components/TodoList.jsx";
import Filters from "./components/Filters.jsx";
import * as api from "./api.js";

const PRIORITY_META = {
  low: { label: "Low", dotClass: "dot-low" },
  medium: { label: "Medium", dotClass: "dot-medium" },
  high: { label: "High", dotClass: "dot-high" },
};

const CATEGORY_META = {
  general: { label: "General" },
  personal: { label: "Personal" },
  official: { label: "Official" },
};

export default function App() {
  const [todos, setTodos] = useState([]);
  const [stats, setStats] = useState({ total: 0, completed: 0, pending: 0, low: 0, medium: 0, high: 0 });
  const [filter, setFilter] = useState({ completed: "all", priority: "all", category: "all" });
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [data, s] = await Promise.all([api.fetchTodos(filter), api.fetchStats()]);
      setTodos(data);
      setStats(s);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }, [filter]);

  useEffect(() => {
    refresh();
  }, [refresh]);

  const handleCreate = async (todo) => {
    await api.createTodo(todo);
    await refresh();
  };

  const handleToggle = async (todo) => {
    await api.updateTodo(todo.id, { completed: !todo.completed });
    await refresh();
  };

  const handleUpdate = async (id, updates) => {
    await api.updateTodo(id, updates);
    await refresh();
  };

  const handleDelete = async (id) => {
    await api.deleteTodo(id);
    await refresh();
  };

  const handleClearCompleted = async () => {
    const completedTodos = todos.filter((t) => t.completed);
    await Promise.all(completedTodos.map((t) => api.deleteTodo(t.id)));
    await refresh();
  };

  return (
    <div className="app-shell">
      <div className="app-card">
        <Header />
        <StatsBar stats={stats} />

        <TodoForm onCreate={handleCreate} priorityMeta={PRIORITY_META} categoryMeta={CATEGORY_META} />

        <Filters
          filter={filter}
          onChange={setFilter}
          stats={stats}
          onClearCompleted={handleClearCompleted}
          categoryMeta={CATEGORY_META}
        />

        {error && (
          <div className="alert" role="alert">
            {error}
          </div>
        )}

        <TodoList
          todos={todos}
          loading={loading}
          onToggle={handleToggle}
          onUpdate={handleUpdate}
          onDelete={handleDelete}
          priorityMeta={PRIORITY_META}
          categoryMeta={CATEGORY_META}
        />
      </div>
    </div>
  );
}