import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { API_BASE_URL } from '../api.config';
import {
  AdminTrainingStatusRowDto,
  AssignTrainingRequest,
  CreateUserRequest,
  CreateTrainingRequest,
  TrainingDto,
  UpdateMyTrainingStatusRequest,
  UpdateTrainingRequest,
  UserSummaryDto,
  UserTrainingDto
} from '../models/models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = inject(API_BASE_URL);

  getTrainings() {
    return this.http.get<TrainingDto[]>(`${this.apiBaseUrl}/api/trainings`);
  }

  createTraining(body: CreateTrainingRequest) {
    return this.http.post<TrainingDto>(`${this.apiBaseUrl}/api/trainings`, body);
  }

  updateTraining(id: string, body: UpdateTrainingRequest) {
    return this.http.put<void>(`${this.apiBaseUrl}/api/trainings/${id}`, body);
  }

  deleteTraining(id: string) {
    return this.http.delete<void>(`${this.apiBaseUrl}/api/trainings/${id}`);
  }

  getUsers() {
    return this.http.get<UserSummaryDto[]>(`${this.apiBaseUrl}/api/users`);
  }

  createUser(body: CreateUserRequest) {
    return this.http.post<UserSummaryDto>(`${this.apiBaseUrl}/api/users`, body);
  }

  assignTraining(body: AssignTrainingRequest) {
    return this.http.post<void>(`${this.apiBaseUrl}/api/admin/assignments`, body);
  }

  removeAssignment(userId: string, trainingId: string) {
    return this.http.delete<void>(
      `${this.apiBaseUrl}/api/admin/assignments?userId=${encodeURIComponent(userId)}&trainingId=${encodeURIComponent(trainingId)}`
    );
  }

  getMyTrainings() {
    return this.http.get<UserTrainingDto[]>(`${this.apiBaseUrl}/api/my/trainings`);
  }

  updateMyTrainingStatus(trainingId: string, body: UpdateMyTrainingStatusRequest) {
    return this.http.put<void>(`${this.apiBaseUrl}/api/my/trainings/${trainingId}/status`, body);
  }

  getAdminStatus() {
    return this.http.get<AdminTrainingStatusRowDto[]>(`${this.apiBaseUrl}/api/admin/monitor/status`);
  }
}

