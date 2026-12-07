export interface LoginRequest {
  email: string;
  password: string;
}

export interface UserProfile {
  id: number;
  fullName: string;
  email: string;
  role: 'Admin' | 'Supervisor' | 'Technician' | 'Requester' | string;
  defaultSiteId: number | null;
}

export interface AuthResponse {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
  refreshToken: string;
  user: UserProfile;
}

export interface CreateUserRequest {
  fullName: string;
  email: string;
  password: string;
  roleId: number;
  defaultSiteId: number | null;
  phoneNumber: string | null;
}

export interface UpdateUserRequest {
  fullName: string;
  roleId: number;
  defaultSiteId: number | null;
  phoneNumber: string | null;
  isActive: boolean;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}
