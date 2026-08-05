import TodoItem from "./TodoItem.jsx";

export default function TodoList({ todos, loading, onToggle, onUpdate, onDelete, priorityMeta, categoryMeta }) {
  if (loading && todos.length === 0) {
    return (
      <ul className="todo-list">
        <li className="todo-empty">Loading tasks…</li>
      </ul>
    );
  }

  if (todos.length === 0) {
    return (
      <ul className="todo-list">
        <li className="todo-empty">
          <div className="empty-illustration" aria-hidden="true">✓</div>
          <p className="empty-title">Nothing here yet</p>
          <p className="empty-sub">Add a task above to get started.</p>
        </li>
      </ul>
    );
  }

  return (
    <ul className="todo-list">
      {todos.map((todo) => (
        <TodoItem
          key={todo.id}
          todo={todo}
          onToggle={onToggle}
          onUpdate={onUpdate}
          onDelete={onDelete}
          priorityMeta={priorityMeta}
          categoryMeta={categoryMeta}
        />
      ))}
    </ul>
  );
}