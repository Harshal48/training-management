import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../services/api.service';
import { AdminTrainingStatusRowDto } from '../models/models';

@Component({
  standalone: true,
  selector: 'app-admin-monitor-page',
  imports: [CommonModule],
  template: `
    <div class="page">
      <h2>Admin: Training Status Monitoring</h2>
      <p class="muted">View the status of all trainings across all users.</p>

      <div class="error" *ngIf="error">{{ error }}</div>

      <table *ngIf="rows.length; else empty">
        <thead>
          <tr>
            <th>User</th>
            <th>Training</th>
            <th>Status</th>
            <th>Assigned</th>
            <th>Updated</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let r of rows">
            <td>
              <div class="title">{{ r.userName }}</div>
              <div class="small">{{ r.role }}</div>
            </td>
            <td>{{ r.trainingName }}</td>
            <td>{{ statusLabel(r.status) }}</td>
            <td>{{ dateTime(r.assignedAtUtc) }}</td>
            <td>{{ r.updatedAtUtc ? dateTime(r.updatedAtUtc) : '-' }}</td>
          </tr>
        </tbody>
      </table>

      <ng-template #empty>
        <div class="empty">No assignments yet.</div>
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
      }
      .small {
        color: #666;
        font-size: 12px;
        margin-top: 2px;
      }
      .error {
        color: #b00020;
        margin-top: 10px;
      }
      .empty {
        margin-top: 12px;
        padding: 10px;
        background: #fff;
        border: 1px dashed #ddd;
        border-radius: 8px;
      }
    `
  ]
})
export class AdminMonitorPage {
  private readonly api = inject(ApiService);

  rows: AdminTrainingStatusRowDto[] = [];
  error = '';

  constructor() {
    this.load();
  }

  load() {
    this.error = '';
    this.api.getAdminStatus().subscribe({
      next: (res) => (this.rows = res ?? []),
      error: () => (this.error = 'Failed to load monitoring status (Admin only).')
    });
  }

  statusLabel(status: number) {
    if (status === 1) return 'Not Started';
    if (status === 2) return 'In Progress';
    return 'Completed';
  }

  dateTime(iso: string) {
    return iso ? iso.replace('T', ' ').slice(0, 19) : '';
  }
}

