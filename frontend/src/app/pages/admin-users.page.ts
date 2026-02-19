import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../services/api.service';
import { CreateUserRequest, Role, UserSummaryDto } from '../models/models';

@Component({
  standalone: true,
  selector: 'app-admin-users-page',
  imports: [CommonModule, FormsModule],
  template: `
    <div class="page">
      <h2>Admin: Users</h2>
      <p class="muted">Create users so they can log in.</p>

      <div class="error" *ngIf="error">{{ error }}</div>
      <div class="ok" *ngIf="message">{{ message }}</div>

      <div class="panel">
        <h3>Add User</h3>
        <form class="row" (ngSubmit)="create()" #f="ngForm">
          <label>
            User Name
            <input name="userName" [(ngModel)]="form.userName" required />
          </label>

          <label>
            Password
            <input name="password" [(ngModel)]="form.password" type="password" required minlength="6" />
          </label>

          <label>
            Role
            <select name="role" [(ngModel)]="form.role" required>
              <option [ngValue]="'User'">User</option>
              <option [ngValue]="'Admin'">Admin</option>
            </select>
          </label>

          <button type="submit" [disabled]="f.invalid">Create</button>
        </form>
      </div>

      <div class="panel">
        <div class="panelHeader">
          <h3>All Users</h3>
          <button type="button" class="secondary" (click)="load()">Refresh</button>
        </div>

        <table *ngIf="users.length; else empty">
          <thead>
            <tr>
              <th>User Name</th>
              <th>Role</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let u of users">
              <td>{{ u.userName }}</td>
              <td>{{ u.role }}</td>
            </tr>
          </tbody>
        </table>

        <ng-template #empty>
          <div class="empty">No users found.</div>
        </ng-template>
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
      .panelHeader {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 10px;
      }
      .row {
        display: grid;
        grid-template-columns: 1fr 1fr 160px auto;
        gap: 10px;
        align-items: end;
        margin-top: 8px;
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
      button.secondary {
        background: #e9eef5;
        color: #123;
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
      .error {
        color: #b00020;
        margin-top: 10px;
      }
      .ok {
        color: #1b5e20;
        margin-top: 10px;
      }
      .empty {
        margin-top: 10px;
        padding: 10px;
        border: 1px dashed #ddd;
        border-radius: 8px;
        background: #fff;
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
export class AdminUsersPage {
  private readonly api = inject(ApiService);

  users: UserSummaryDto[] = [];
  error = '';
  message = '';

  form: CreateUserRequest = {
    userName: '',
    password: '',
    role: 'User' as Role
  };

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
  }

  create() {
    this.error = '';
    this.message = '';

    const body: CreateUserRequest = {
      userName: this.form.userName.trim(),
      password: this.form.password,
      role: this.form.role
    };

    this.api.createUser(body).subscribe({
      next: () => {
        this.message = 'User created successfully.';
        this.form = { userName: '', password: '', role: 'User' as Role };
        this.load();
      },
      error: (e: any) => {
        this.error = e?.error?.message ?? 'Create user failed.';
      }
    });
  }
}

