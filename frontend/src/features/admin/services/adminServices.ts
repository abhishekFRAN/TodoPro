import axiosInstance from "../../../services/api/axiosInstance";
import type { ApiResponse } from "../../../app/api.types";
import type { AdminStats, AdminUser } from "../types/admin.types";

function unwrap<T>(response: { data: ApiResponse<T> }): T {
  const body = response.data;

  if (!body.status || body.result == null) {
    throw new Error(body.message || "Admin request failed.");
  }

  return body.result;
}

export const adminService = {
  async getDashboard(): Promise<AdminStats> {
    const response =
      await axiosInstance.get<ApiResponse<AdminStats>>("/admin/dashboard");

    return unwrap(response);
  },

  async getUsers(search?: string): Promise<AdminUser[]> {
    const response = await axiosInstance.get<ApiResponse<AdminUser[]>>(
      "/admin/users",
      { params: { search } }
    );

    return unwrap(response);
  },

  async updateRole(userId: string, role: "USER" | "ADMIN"): Promise<boolean> {
    const response = await axiosInstance.patch<ApiResponse<boolean>>(
      `/admin/users/${userId}/role`,
      { role }
    );

    return unwrap(response);
  },

  async updateStatus(userId: string, isActive: boolean): Promise<boolean> {
    const response = await axiosInstance.patch<ApiResponse<boolean>>(
      `/admin/users/${userId}/status`,
      { isActive }
    );

    return unwrap(response);
  },
};
