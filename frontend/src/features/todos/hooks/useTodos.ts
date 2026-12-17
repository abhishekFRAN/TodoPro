import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { todoService } from "../services/todoService";
import type {
  CreateTodoRequest,
  TodoQueryParameters,
  UpdateTodoRequest,
} from "../types/todo.types";

export const todoKeys = {
  all: ["todos"] as const,
  lists: () => [...todoKeys.all, "list"] as const,
  list: (parameters: TodoQueryParameters) =>
    [...todoKeys.lists(), parameters] as const,
};

export function useTodos(parameters: TodoQueryParameters) {
  return useQuery({
    queryKey: todoKeys.list(parameters),
    queryFn: () => todoService.getAll(parameters),
  });
}

export function useCreateTodo() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (request: CreateTodoRequest) => todoService.create(request),

    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: todoKeys.lists(),
      });
    },
  });
}

export function useUpdateTodo() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, request }: { id: string; request: UpdateTodoRequest }) =>
      todoService.update(id, request),

    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: todoKeys.lists(),
      });
    },
  });
}

export function useDeleteTodo() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => todoService.delete(id),

    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: todoKeys.lists(),
      });
    },
  });
}

export const useTrash = (parameters: TodoQueryParameters) => {
  return useQuery({
    queryKey: ["todos", "trash", parameters],
    queryFn: () => todoService.getTrash(parameters),
  });
};

export const useRestoreTodo = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => todoService.restore(id),
    onSuccess: async () => {
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: ["todos"] }),
      ]);
    },
  });
};

export const usePermanentDeleteTodo = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => todoService.permanentDelete(id),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: ["todos"] });
    },
  });
};
