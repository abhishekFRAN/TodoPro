import axiosInstance from "../../../services/api/axiosInstance";
import type { ApiResponse, PageResult } from "../../../app/api.types";

import type {
  Todo,
  CreateTodoRequest,
  UpdateTodoRequest,
  TodoQueryParameters,
} from "../types/todo.types";

function unwrap<T>(response: ApiResponse<T>): T {
  if (!response.status || response.result == null) {
    const message =
      response.errors
        ?.map((error: { message: any }) => error.message)
        .join(", ") ||
      response.message ||
      "Request failed.";

    throw new Error(message);
  }

  return response.result;
}

export const todoService = {
  async getAll(parameters: TodoQueryParameters): Promise<PageResult<Todo>> {
    const response = await axiosInstance.get<ApiResponse<PageResult<Todo>>>(
      "/todos",
      { params: parameters }
    );

    return unwrap(response.data);
  },

  async create(request: CreateTodoRequest): Promise<Todo> {
    const response = await axiosInstance.post<ApiResponse<Todo>>(
      "/todos",
      request
    );

    return unwrap(response.data);
  },

  async update(id: string, request: UpdateTodoRequest): Promise<boolean> {
    const response = await axiosInstance.put<ApiResponse<boolean>>(
      `/todos/${id}`,
      request
    );

    return unwrap(response.data);
  },

  async delete(id: string): Promise<boolean> {
    const response = await axiosInstance.delete<ApiResponse<boolean>>(
      `/todos/${id}`
    );

    return unwrap(response.data);
  },
};
