import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../services/api.service';
import { TrainingDto, UserSummaryDto } from '../models/models';

@Component({
  standalone: true,
  selector: 'app-admin-assignments-page',
  imports: [CommonModule, FormsModule],
  template: `
    <div class="page">
      <h2>Admin: Manage User Assignments</h2>
      <p class="muted">Assign trainings to users and remove them.</p>

      <div class="error" *ngIf="error">{{ error }}</div>
      <div class="ok" *ngIf="message">{{ message }}</div>

      <div class="panel">
        <h3>Assign training</h3>

        <div class="row">
          <label>
            User
            <select [(ngModel)]="selectedUserId">
              <option [ngValue]="''">-- Select User --</option>
              <option *ngFor="let u of users" [ngValue]="u.id">
                {{ u.userName }} ({{ u.role }})
              </option>
            </select>
          </label>

          <label>
            Training
            <select [(ngModel)]="selectedTrainingId">
              <option [ngValue]="''">-- Select Training --</option>
              <option *ngFor="let t of trainings" [ngValue]="t.id">{{ t.name }}</option>
            </select>
          </label>

          <button type="button" (click)="assign()">Assign</button>
        </div>
      </div>

      <div class="panel">
        <h3>Remove assignment</h3>
        <div class="row">
          <label>
            User
            <select [(ngModel)]="removeUserId">
              <option [ngValue]="''">-- Select User --</option>
              <option *ngFor="let u of users" [ngValue]="u.id">
                {{ u.userName }} ({{ u.role }})
              </option>
            </select>
          </label>

          <label>
            Training
            <select [(ngModel)]="removeTrainingId">
              <option [ngValue]="''">-- Select Training --</option>
              <option *ngFor="let t of trainings" [ngValue]="t.id">{{ t.name }}</option>
            </select>
          </label>

          <button type="button" class="danger" (click)="remove()">Remove</button>
        </div>
      </div>
    </div>
  `,
  styles: [
    `
      .page {
        padding: 16px;
      }
      .muted {
        margin-top: -6px;
        color: #666;
      }
      .panel {
        background: #fff;
        border: 1px solid #eee;
        border-radius: 10px;
        padding: 12px;
        margin-top: 12px;
      }
      .row {
        display: grid;
        grid-template-columns: 1fr 1fr auto;
        gap: 10px;
        align-items: end;
      }
      label {
        display: grid;
        gap: 6px;
        font-size: 14px;
      }
      select {
        padding: 8px;
        border: 1px solid #ccc;
        border-radius: 8px;
        font-size: 14px;
      }
      button {
        padding: 8px 12px;
        border: 0;
        border-radius: 8px;
        background: #1976d2;
        color: #fff;
        cursor: pointer;
        font-size: 14px;
        height: 36px;
      }
      button.danger {
        background: #b00020;
      }
      .error {
        color: #b00020;
        margin-top: 10px;
      }
      .ok {
        color: #1b5e20;
        margin-top: 10px;
      }

      @media (max-width: 900px) {
        .row {
          grid-template-columns: 1fr;
        }
        button {
          width: 100%;
        }
      }
    `
  ]
})
export class AdminAssignmentsPage {
  private readonly api = inject(ApiService);

  users: UserSummaryDto[] = [];
  trainings: TrainingDto[] = [];

  selectedUserId = '';
  selectedTrainingId = '';

  removeUserId = '';
  removeTrainingId = '';

  error = '';
  message = '';

  constructor() {
    this.load();
  }

  load() {
    this.error = '';
    this.message = '';

    this.api.getUsers().subscribe({
      next: (res) => (this.users = res ?? []),
      error: () => (this.error = 'Failed to load users (Admin only).')
    });

    this.api.getTrainings().subscribe({
      next: (res) => (this.trainings = res ?? []),
      error: () => (this.error = 'Failed to load trainings.')
    });
  }

  assign() {
    this.error = '';
    this.message = '';
    if (!this.selectedUserId || !this.selectedTrainingId) {
      this.error = 'Please select user and training.';
      return;
    }

    this.api.assignTraining({ userId: this.selectedUserId, trainingId: this.selectedTrainingId }).subscribe({
      next: () => (this.message = 'Assigned successfully.'),
      error: () => (this.error = 'Assign failed.')
    });
  }

  remove() {
    this.error = '';
    this.message = '';
    if (!this.removeUserId || !this.removeTrainingId) {
      this.error = 'Please select user and training.';
      return;
    }

    this.api.removeAssignment(this.removeUserId, this.removeTrainingId).subscribe({
      next: () => (this.message = 'Removed successfully.'),
      error: () => (this.error = 'Remove failed (maybe not assigned).')
    });
  }
}

