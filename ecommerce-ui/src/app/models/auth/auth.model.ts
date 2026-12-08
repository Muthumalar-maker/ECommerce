
export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthUser {
  userId: number;
  email: string;
  role: string;
  token: string;
}

export interface AuthResponse {
  message: string;
  data: AuthUser;
}
