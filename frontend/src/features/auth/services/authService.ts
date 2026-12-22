import axiosInstance from "../../../services/api/axiosInstance";
import type { ApiResponse } from "../../../app/api.types";

import type {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
} from "../types/auth.types";

async function unwrapAuthResponse(
  request: Promise<{ data: ApiResponse<AuthResponse> }>
): Promise<AuthResponse> {
  const response = await request;

  const body = response.data;

  if (!body.status || !body.result) {
    const message =
      body.errors?.map((error) => error.message).join(", ") ||
      body.message ||
      "Authentication failed.";

    throw new Error(message);
  }

  return body.result;
}

export const authService = {
  register(request: RegisterRequest) {
    return unwrapAuthResponse(
      axiosInstance.post<ApiResponse<AuthResponse>>("/auth/register", request)
    );
  },

  login(request: LoginRequest) {
    return unwrapAuthResponse(
      axiosInstance.post<ApiResponse<AuthResponse>>("/auth/login", request)
    );
  },

  getMe() {
    return unwrapAuthResponse(
      axiosInstance.get<ApiResponse<AuthResponse>>("/auth/me")
    );
  },

  async logout() {
    await axiosInstance.post("/auth/logout", {});
  },
};
