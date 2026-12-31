export interface AuthUser {
  id: number;
  name: string;
  email: string;
  role: string;
  createdAt?: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
}

export interface LoginResponse {
  message: string;
  token: string;
  expiresAt: string;
  user: AuthUser;
}

export interface RegisterResponse {
  message: string;
  user: AuthUser;
}

export interface CurrentUserResponse {
  id: string;
  name: string;
  email: string;
  role: string;
}
