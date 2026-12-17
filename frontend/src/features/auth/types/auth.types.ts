export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  UserId: string;
  name: string;
  email: string;
  accessToken: string;
  expireAt: string;
}
