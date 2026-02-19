import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../services/api.service';
import { CreateTrainingRequest, TrainingDto, TrainingMode } from '../models/models';

@Component({
  standalone: true,
  selector: 'app-admin-trainings-page',
  imports: [CommonModule, FormsModule],
  template: `
    <div class="page">
      <h2>Admin: Training Management</h2>
      <p class="muted">Create, update, and delete trainings.</p>

      <div class="grid">
        <div class="panel">
          <h3>{{ editingId ? 'Edit Training' : 'Add Training' }}</h3>

          <div class="error" *ngIf="error">{{ error }}</div>

          <form (ngSubmit)="save()" #f="ngForm" class="form">
            <label>
              Training Name
              <input name="name" [(ngModel)]="form.name" required />
            </label>

            <label>
              Training URL
              <input name="url" [(ngModel)]="form.url" required />
            </label>

            <label>
              Training Mode
              <select name="mode" [(ngModel)]="form.mode" required>
                <option [ngValue]="1">Instructor Led</option>
                <option [ngValue]="2">Virtual</option>
              </select>
            </label>

            <label>
              Platform
              <input name="platform" [(ngModel)]="form.platform" required />
            </label>

            <label>
              Expected Start Date
              <input name="start" type="date" [(ngModel)]="form.expectedStartDate" required />
            </label>

            <label>
              Expected End Date
              <input name="end" type="date" [(ngModel)]="form.expectedEndDate" required />
            </label>

            <div class="buttons">
              <button type="submit" [disabled]="f.invalid">{{ editingId ? 'Update' : 'Create' }}</button>
              <button type="button" class="secondary" (click)="reset()">Clear</button>
            </div>
          </form>
        </div>

        <div class="panel">
          <h3>Trainings</h3>
          <table *ngIf="items.length; else empty">
            <thead>
              <tr>
                <th>Name</th>
                <th>Mode</th>
                <th>Start</th>
                <th>End</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let it of items">
                <td>
                  <div class="title">{{ it.name }}</div>
                  <div class="small">{{ it.platform }}</div>
                </td>
                <td>{{ modeLabel(it.mode) }}</td>
                <td>{{ dateOnly(it.expectedStartDate) }}</td>
                <td>{{ dateOnly(it.expectedEndDate) }}</td>
                <td class="actions">
                  <button type="button" class="secondary" (click)="edit(it)">Edit</button>
                  <button type="button" class="danger" (click)="remove(it)">Delete</button>
                </td>
              </tr>
            </tbody>
          </table>
          <ng-template #empty>
            <div class="empty">No trainings found.</div>
          </ng-template>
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
      .grid {
        display: grid;
        grid-template-columns: 380px 1fr;
        gap: 14px;
        align-items: start;
        margin-top: 12px;
      }
      .panel {
        background: #fff;
        border: 1px solid #eee;
        border-radius: 10px;
        padding: 12px;
      }
      .form {
        display: grid;
        gap: 10px;
      }
      label {
        display: grid;
        gap: 6px;
        font-size: 14px;
      }
      input,
      select {
        padding: 8px;
        border: 1px solid #ccc;
        border-radius: 8px;
        font-size: 14px;
      }
      .buttons {
        display: flex;
        gap: 8px;
        margin-top: 4px;
      }
      button {
        padding: 8px 10px;
        border: 0;
        border-radius: 8px;
        background: #1976d2;
        color: #fff;
        cursor: pointer;
        font-size: 14px;
      }
      button.secondary {
        background: #e9eef5;
        color: #123;
      }
      button.danger {
        background: #b00020;
      }
      table {
        width: 100%;
        border-collapse: collapse;
        margin-top: 10px;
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
      .actions {
        display: flex;
        gap: 8px;
        justify-content: flex-end;
        white-space: nowrap;
      }
      .empty {
        margin-top: 10px;
        padding: 10px;
        border: 1px dashed #ddd;
        border-radius: 8px;
        background: #fff;
      }
      .error {
        color: #b00020;
        margin-bottom: 8px;
      }

      @media (max-width: 900px) {
        .grid {
          grid-template-columns: 1fr;
        }
      }
    `
  ]
})
export class AdminTrainingsPage {
  private readonly api = inject(ApiService);

  items: TrainingDto[] = [];
  error = '';

  editingId: string | null = null;

  form: CreateTrainingRequest = {
    name: '',
    url: '',
    mode: 2 as TrainingMode,
    platform: '',
    expectedStartDate: this.today(),
    expectedEndDate: this.today()
  };

  constructor() {
    this.load();
  }

  load() {
    this.error = '';
    this.api.getTrainings().subscribe({
      next: (res) => (this.items = res ?? []),
      error: () => (this.error = 'Failed to load trainings. Make sure API is running and you are Admin.')
    });
  }

  save() {
    this.error = '';
    const body = { ...this.form };
    if (!body.expectedStartDate || !body.expectedEndDate) {
      this.error = 'Start/End dates are required.';
      return;
    }

    if (this.editingId) {
      this.api.updateTraining(this.editingId, body).subscribe({
        next: () => {
          this.reset();
          this.load();
        },
        error: (e: any) => {
          const msg = e?.error?.message ?? 'Save failed.';
          this.error = msg;
        }
      });
      return;
    }

    this.api.createTraining(body).subscribe({
      next: () => {
        this.reset();
        this.load();
      },
      error: (e: any) => {
        const msg = e?.error?.message ?? 'Save failed.';
        this.error = msg;
      }
    });
  }

  edit(it: TrainingDto) {
    this.editingId = it.id;
    this.form = {
      name: it.name,
      url: it.url,
      mode: it.mode,
      platform: it.platform,
      expectedStartDate: this.dateOnly(it.expectedStartDate),
      expectedEndDate: this.dateOnly(it.expectedEndDate)
    };
  }

  remove(it: TrainingDto) {
    this.error = '';
    if (!confirm(`Delete training "${it.name}"?`)) return;
    this.api.deleteTraining(it.id).subscribe({
      next: () => this.load(),
      error: () => (this.error = 'Delete failed.')
    });
  }

  reset() {
    this.editingId = null;
    this.form = {
      name: '',
      url: '',
      mode: 2 as TrainingMode,
      platform: '',
      expectedStartDate: this.today(),
      expectedEndDate: this.today()
    };
  }

  modeLabel(mode: number) {
    return mode === 1 ? 'Instructor Led' : 'Virtual';
  }

  dateOnly(iso: string) {
    return iso ? iso.slice(0, 10) : '';
  }

  private today() {
    return new Date().toISOString().slice(0, 10);
  }
}

