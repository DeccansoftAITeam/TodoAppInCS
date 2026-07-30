const STATUS_TABS = [
  { key: "all", label: "All" },
  { key: "pending", label: "Active" },
  { key: "completed", label: "Done" },
];

const PRIORITIES = [
  { key: "all", label: "All" },
  { key: "low", label: "Low" },
  { key: "medium", label: "Medium" },
  { key: "high", label: "High" },
];

export default function Filters({ filter, onChange, stats, onClearCompleted }) {
  return (
    <div className="filters">
      <div className="tabs" role="tablist" aria-label="Status filter">
        {STATUS_TABS.map((t) => (
          <button
            key={t.key}
            role="tab"
            aria-selected={filter.completed === t.key}
            className={`tab ${filter.completed === t.key ? "tab-active" : ""}`}
            onClick={() => onChange({ ...filter, completed: t.key })}
          >
            {t.label}
          </button>
        ))}
      </div>

      <div className="filter-actions">
        <select
          className="select"
          value={filter.priority}
          onChange={(e) => onChange({ ...filter, priority: e.target.value })}
          aria-label="Filter by priority"
        >
          {PRIORITIES.map((p) => (
            <option key={p.key} value={p.key}>
              Priority: {p.label}
            </option>
          ))}
        </select>

        <input
          className="form-input filter-category-input"
          type="text"
          value={filter.category === "all" ? "" : filter.category}
          placeholder="Filter: category"
          maxLength={64}
          onChange={(e) => {
            const value = e.target.value.trim();
            onChange({ ...filter, category: value === "" ? "all" : value });
          }}
          aria-label="Filter by category"
        />

        {stats.completed > 0 && (
          <button className="btn btn-ghost" onClick={onClearCompleted}>
            Clear done ({stats.completed})
          </button>
        )}
      </div>
    </div>
  );
}