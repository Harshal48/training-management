export type Role = 'Admin' | 'User';

export interface LoginRequest {
  userName: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  userName: string;
  role: Role;
}

export interface UserSummaryDto {
  id: string;
  userName: string;
  role: Role;
}

export interface CreateUserRequest {
  userName: string;
  password: string;
  role: Role;
}

export type TrainingMode = 1 | 2; // 1=InstructorLed, 2=Virtual
export type TrainingStatus = 1 | 2 | 3; // 1=NotStarted, 2=InProgress, 3=Completed

export interface TrainingDto {
  id: string;
  name: string;
  url: string;
  mode: TrainingMode;
  platform: string;
  expectedStartDate: string;
  expectedEndDate: string;
}

export interface CreateTrainingRequest {
  name: string;
  url: string;
  mode: TrainingMode;
  platform: string;
  expectedStartDate: string;
  expectedEndDate: string;
}

export interface UpdateTrainingRequest extends CreateTrainingRequest {}

export interface UserTrainingDto {
  trainingId: string;
  trainingName: string;
  trainingUrl: string;
  mode: TrainingMode;
  platform: string;
  expectedStartDate: string;
  expectedEndDate: string;
  status: TrainingStatus;
  assignedAtUtc: string;
  updatedAtUtc: string | null;
}

export interface UpdateMyTrainingStatusRequest {
  status: TrainingStatus;
}

export interface AssignTrainingRequest {
  userId: string;
  trainingId: string;
}

export interface AdminTrainingStatusRowDto {
  userId: string;
  userName: string;
  role: Role;
  trainingId: string;
  trainingName: string;
  status: TrainingStatus;
  assignedAtUtc: string;
  updatedAtUtc: string | null;
}

