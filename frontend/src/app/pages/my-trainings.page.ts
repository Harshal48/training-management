import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../services/api.service';
import { TrainingStatus, UserTrainingDto } from '../models/models';

@Component({
  standalone: true,
  selector: 'app-my-trainings-page',
  imports: [CommonModule, FormsModule],
  template: `
    <div class="page">
      <h2>My Trainings</h2>
      <p class="muted">Update your progress status.</p>

      <div class="error" *ngIf="error">{{ error }}</div>

      <table *ngIf="items.length; else empty">
        <thead>
          <tr>
            <th>Training</th>
            <th>Mode</th>
            <th>Platform</th>
            <th>Start</th>
            <th>End</th>
            <th>Status</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let it of items">
            <td>
              <div class="title">{{ it.trainingName }}</div>
              <a [href]="it.trainingUrl" target="_blank" rel="noreferrer">Open link</a>
            </td>
            <td>{{ modeLabel(it.mode) }}</td>
            <td>{{ it.platform }}</td>
            <td>{{ dateOnly(it.expectedStartDate) }}</td>
            <td>{{ dateOnly(it.expectedEndDate) }}</td>
            <td>
              <select [(ngModel)]="it.status" (change)="updateStatus(it)">
                <option [ngValue]="1">Not Started</option>
                <option [ngValue]="2">In Progress</option>
                <option [ngValue]="3">Completed</option>
              </select>
            </td>
          </tr>
        </tbody>
      </table>

      <ng-template #empty>
        <div class="empty">No trainings assigned yet.</div>
      </ng-template>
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
      table {
        width: 100%;
        border-collapse: collapse;
        margin-top: 12px;
        background: #fff;
        border: 1px solid #eee;
      }
      th,
      td {
        border-bottom: 1px solid #eee;
        padding: 10px;
        text-align: left;
        vertical-align: top;
        font-size: 14px;
      }
      th {
        background: #fafafa;
      }
      .title {
        font-weight: 600;
        margin-bottom: 4px;
      }
      select {
        padding: 6px;
      }
      .error {
        color: #b00020;
        margin-top: 10px;
      }
      .empty {
        margin-top: 14px;
        padding: 12px;
        background: #fff;
        border: 1px dashed #ddd;
      }
    `
  ]
})
export class MyTrainingsPage {
  private readonly api = inject(ApiService);

  items: UserTrainingDto[] = [];
  error = '';

  constructor() {
    this.load();
  }

  load() {
    this.error = '';
    this.api.getMyTrainings().subscribe({
      next: (res) => (this.items = res ?? []),
      error: () => (this.error = 'Failed to load trainings. Make sure API is running.')
    });
  }

  updateStatus(it: UserTrainingDto) {
    const status = it.status as TrainingStatus;
    this.api.updateMyTrainingStatus(it.trainingId, { status }).subscribe({
      next: () => {},
      error: () => (this.error = 'Failed to update status.')
    });
  }

  modeLabel(mode: number) {
    return mode === 1 ? 'Instructor Led' : 'Virtual';
  }

  dateOnly(iso: string) {
    return iso ? iso.slice(0, 10) : '';
  }
}

