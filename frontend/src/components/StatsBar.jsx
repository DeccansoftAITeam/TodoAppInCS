function Stat({ value, label, accent }) {
  return (
    <div className="stat">
      <span className={`stat-value ${accent || ""}`}>{value}</span>
      <span className="stat-label">{label}</span>
    </div>
  );
}

export default function StatsBar({ stats }) {
  const pct = stats.total ? Math.round((stats.completed / stats.total) * 100) : 0;

  return (
    <section className="stats-bar" aria-label="Task statistics">
      <Stat value={stats.total} label="Total" />
      <Stat value={stats.pending} label="Pending" accent="accent-pending" />
      <Stat value={stats.completed} label="Completed" accent="accent-done" />
      <div className="stat stat-progress">
        <span className="stat-value accent-done">{pct}%</span>
        <span className="stat-label">Done</span>
        <div className="progress-track" aria-hidden="true">
          <div className="progress-fill" style={{ width: `${pct}%` }} />
        </div>
      </div>
    </section>
  );
}