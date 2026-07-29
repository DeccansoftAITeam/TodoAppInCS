"""CRUD operations for Todo items."""
from typing import List, Optional

from sqlalchemy.orm import Session

import models
import schemas


def get_todo(db: Session, todo_id: int) -> Optional[models.Todo]:
    return db.query(models.Todo).filter(models.Todo.id == todo_id).first()


def get_todos(
    db: Session,
    skip: int = 0,
    limit: int = 100,
    completed: Optional[bool] = None,
    priority: Optional[str] = None,
) -> List[models.Todo]:
    query = db.query(models.Todo)
    if completed is not None:
        query = query.filter(models.Todo.completed == completed)
    if priority is not None:
        query = query.filter(models.Todo.priority == priority)
    return query.order_by(models.Todo.created_at.desc()).offset(skip).limit(limit).all()


def create_todo(db: Session, todo: schemas.TodoCreate) -> models.Todo:
    db_todo = models.Todo(**todo.model_dump())
    db.add(db_todo)
    db.commit()
    db.refresh(db_todo)
    return db_todo


def update_todo(db: Session, todo_id: int, updates: schemas.TodoUpdate) -> Optional[models.Todo]:
    db_todo = get_todo(db, todo_id)
    if db_todo is None:
        return None
    update_data = updates.model_dump(exclude_unset=True)
    for field, value in update_data.items():
        setattr(db_todo, field, value)
    db.commit()
    db.refresh(db_todo)
    return db_todo


def delete_todo(db: Session, todo_id: int) -> bool:
    db_todo = get_todo(db, todo_id)
    if db_todo is None:
        return False
    db.delete(db_todo)
    db.commit()
    return True


def get_stats(db: Session) -> schemas.TodoStats:
    todos = db.query(models.Todo).all()
    total = len(todos)
    completed = sum(1 for t in todos if t.completed)
    by_priority = {"low": 0, "medium": 0, "high": 0}
    for t in todos:
        if t.priority in by_priority:
            by_priority[t.priority] += 1
    return schemas.TodoStats(
        total=total,
        completed=completed,
        pending=total - completed,
        low=by_priority["low"],
        medium=by_priority["medium"],
        high=by_priority["high"],
    )