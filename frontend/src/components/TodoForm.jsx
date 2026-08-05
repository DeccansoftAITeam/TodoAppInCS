import { useState } from "react";

const PRIORITIES = ["low", "medium", "high"];

export default function TodoForm({ onCreate, priorityMeta, categoryMeta }) {
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [priority, setPriority] = useState("medium");
  const [category, setCategory] = useState("general");
  const [expanded, setExpanded] = useState(false);
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!title.trim()) return;
    setSubmitting(true);
    try {
      await onCreate({
        title: title.trim(),
        description: description.trim(),
        priority,
        category,
        completed: false,
      });
      setTitle("");
      setDescription("");
      setPriority("medium");
      setCategory("general");
      setExpanded(false);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <form className="todo-form" onSubmit={handleSubmit}>
      <div className="form-row">
        <input
          className="form-input"
          type="text"
          placeholder="Add a new task…"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          onFocus={() => setExpanded(true)}
        />
        <button type="submit" className="btn btn-primary" disabled={submitting || !title.trim()}>
          {submitting ? "Adding…" : "Add Task"}
        </button>
      </div>

      {expanded && (
        <div className="form-extras">
          <textarea
            className="form-input form-textarea"
            placeholder="Description (optional)"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            rows={2}
          />
          <div className="priority-picker" role="radiogroup" aria-label="Priority">
            {PRIORITIES.map((p) => (
              <button
                key={p}
                type="button"
                role="radio"
                aria-checked={priority === p}
                className={`priority-chip ${priority === p ? "priority-chip-active" : ""}`}
                onClick={() => setPriority(p)}
              >
                <span className={`priority-dot ${priorityMeta[p].dotClass}`} />
                {priorityMeta[p].label}
              </button>
            ))}
          </div>
          <select
            className="select"
            value={category}
            onChange={(e) => setCategory(e.target.value)}
            aria-label="Category"
          >
            {Object.entries(categoryMeta).map(([value, { label }]) => (
              <option key={value} value={value}>
                Category: {label}
              </option>
            ))}
          </select>
        </div>
      )}
    </form>
  );
}