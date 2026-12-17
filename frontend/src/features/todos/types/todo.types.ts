export const TodoStatus = {
  Pending: 1,
  InProgress: 2,
  Completed: 3,
} as const;
export type TodoStatus = (typeof TodoStatus)[keyof typeof TodoStatus];

export const TodoPriority = {
  Low: 1,
  Medium: 2,
  High: 3,
} as const;
export type TodoPriority = (typeof TodoPriority)[keyof typeof TodoPriority];
export interface Todo {
  id: string;
  userId: string;
  title: string;
  description: string | null;
  status: TodoStatus;
  priority: TodoPriority;
  dueDate: string | null;
  isDeleted: boolean;
  deletedAt: string | null;
  createdAt: string;
  updatedAt: string;
  completedAt: string | null;
}
export interface CreateTodoRequest {
  title: string;
  description?: string;
  priority: TodoPriority;
  dueDate?: string | null;
}
export interface UpdateTodoRequest {
  title: string;
  description?: string;
  priority: TodoPriority;
  status: TodoStatus;
  dueDate?: string | null;
}

export interface TodoQueryParameters {
  page: number;
  pageSize: number;
  search?: string;
  status?: TodoStatus;
  priority?: TodoPriority;
  sortBy?: string;
  sortDirection?: "asc" | "desc";
}
