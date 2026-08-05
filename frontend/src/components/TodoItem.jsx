import { useState } from "react";

export default function TodoItem({ todo, onToggle, onUpdate, onDelete, priorityMeta, categoryMeta }) {
  const [editing, setEditing] = useState(false);
  const [title, setTitle] = useState(todo.title);
  const [description, setDescription] = useState(todo.description || "");
  const [priority, setPriority] = useState(todo.priority);
  const [category, setCategory] = useState(todo.category);

  const save = () => {
    onUpdate(todo.id, {
      title: title.trim(),
      description: description.trim(),
      priority,
      category,
    });
    setEditing(false);
  };

  const cancel = () => {
    setTitle(todo.title);
    setDescription(todo.description || "");
    setPriority(todo.priority);
    setCategory(todo.category);
    setEditing(false);
  };

  const meta = priorityMeta[todo.priority];
  const categoryInfo = categoryMeta[todo.category];

  if (editing) {
    return (
      <li className={`todo-item todo-editing priority-${todo.priority}`}>
        <input
          className="edit-input"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          autoFocus
        />
        <textarea
          className="edit-input edit-textarea"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          rows={2}
          placeholder="Description"
        />
        <div className="edit-controls">
          <select
            className="select select-sm"
            value={priority}
            onChange={(e) => setPriority(e.target.value)}
          >
            <option value="low">Low</option>
            <option value="medium">Medium</option>
            <option value="high">High</option>
          </select>
          <select
            className="select select-sm"
            value={category}
            onChange={(e) => setCategory(e.target.value)}
            aria-label="Category"
          >
            {Object.entries(categoryMeta).map(([value, { label }]) => (
              <option key={value} value={value}>
                {label}
              </option>
            ))}
          </select>
          <div className="edit-buttons">
            <button className="btn btn-primary btn-sm" onClick={save} disabled={!title.trim()}>
              Save
            </button>
            <button className="btn btn-ghost btn-sm" onClick={cancel}>
              Cancel
            </button>
          </div>
        </div>
      </li>
    );
  }

  return (
    <li className={`todo-item priority-${todo.priority} ${todo.completed ? "todo-done" : ""}`}>
      <button
        className="check"
        aria-label={todo.completed ? "Mark as not done" : "Mark as done"}
        aria-pressed={todo.completed}
        onClick={() => onToggle(todo)}
      >
        <svg width="14" height="14" viewBox="0 0 24 24" fill="none">
          <path
            d="M5 12.5l4 4 10-10"
            stroke="currentColor"
            strokeWidth="3"
            strokeLinecap="round"
            strokeLinejoin="round"
          />
        </svg>
      </button>

      <div className="todo-body">
        <div className="todo-top">
          <span className="todo-title">{todo.title}</span>
          <span className="priority-badge">
            <span className={`priority-dot ${meta.dotClass}`} />
            {meta.label}
          </span>
          <span className="category-badge">{categoryInfo.label}</span>
        </div>
        {todo.description && <p className="todo-desc">{todo.description}</p>}
        <span className="todo-date">{new Date(todo.created_at).toLocaleString()}</span>
      </div>

      <div className="todo-actions">
        <button className="icon-btn" aria-label="Edit task" onClick={() => setEditing(true)}>
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none">
            <path
              d="M4 20h4l10-10-4-4L4 16v4z M13.5 6.5l4 4"
              stroke="currentColor"
              strokeWidth="1.8"
              strokeLinecap="round"
              strokeLinejoin="round"
            />
          </svg>
        </button>
        <button className="icon-btn icon-btn-danger" aria-label="Delete task" onClick={() => onDelete(todo.id)}>
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none">
            <path
              d="M4 7h16 M9 7V4h6v3 M6 7l1 13h10l1-13"
              stroke="currentColor"
              strokeWidth="1.8"
              strokeLinecap="round"
              strokeLinejoin="round"
            />
          </svg>
        </button>
      </div>
    </li>
  );
}