export interface LoginRequestDto {
  email: string;
  password: string;
}

export interface RegisterRequestDto {
  fullName: string;
  email: string;
  password: string;
  confirmPassword: string;
  phoneNumber?: string;
  licenceNumber?: string;
}

export interface ForgotPasswordRequestDto {
  email: string;
}

export interface ResetPasswordRequestDto {
  token: string;
  newPassword: string;
  confirmPassword: string;
}

export interface UserProfileDto {
  fullName: string;
  email: string;
  phoneNumber: string;
  photoUrl?: string | null;
  roleName: string;
  joinedAt?: string | null;
  currentScore?: number | null;
  riskLevel: number | string;
  licenceNumber?: string | null;
}

export interface LoginResponseDto {
  token: string;
  user: UserProfileDto;
  mustChangePassword: boolean;
}
