import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Component({
  standalone: true,
  selector: 'app-login-page',
  imports: [CommonModule, FormsModule],
  template: `
    <div class="card">
      <h2>Training Management</h2>
      <p class="muted">Login with your User ID and Password</p>

      <form (ngSubmit)="onSubmit()" #f="ngForm">
        <label>
          User Name
          <input name="userName" [(ngModel)]="userName" required />
        </label>

        <label>
          Password
          <input name="password" [(ngModel)]="password" type="password" required />
        </label>

        <button type="submit" [disabled]="f.invalid || loading">
          {{ loading ? 'Logging in...' : 'Login' }}
        </button>
      </form>

      <div class="error" *ngIf="error">{{ error }}</div>

      <div class="hint">
        <div><b>Demo users</b></div>
        <div>admin / Admin@123</div>
        <div>user / User@123</div>
      </div>
    </div>
  `,
  styles: [
    `
      .card {
        max-width: 420px;
        margin: 40px auto;
        padding: 20px;
        border: 1px solid #ddd;
        border-radius: 10px;
        background: #fff;
      }
      h2 {
        margin: 0 0 6px;
      }
      .muted {
        margin: 0 0 16px;
        color: #666;
        font-size: 14px;
      }
      form {
        display: grid;
        gap: 12px;
      }
      label {
        display: grid;
        gap: 6px;
        font-size: 14px;
      }
      input {
        padding: 10px;
        border: 1px solid #ccc;
        border-radius: 8px;
        font-size: 14px;
      }
      button {
        padding: 10px;
        border: 0;
        border-radius: 8px;
        background: #1976d2;
        color: #fff;
        font-size: 14px;
        cursor: pointer;
      }
      button:disabled {
        opacity: 0.6;
        cursor: not-allowed;
      }
      .error {
        margin-top: 12px;
        color: #b00020;
        font-size: 14px;
      }
      .hint {
        margin-top: 14px;
        padding-top: 14px;
        border-top: 1px dashed #ddd;
        color: #444;
        font-size: 13px;
      }
    `
  ]
})
export class LoginPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  userName = '';
  password = '';

  loading = false;
  error = '';

  onSubmit() {
    this.error = '';
    this.loading = true;

    this.auth.login({ userName: this.userName, password: this.password }).subscribe({
      next: () => {
        this.loading = false;
        const role = this.auth.role;
        this.router.navigateByUrl(role === 'Admin' ? '/admin/trainings' : '/my-trainings');
      },
      error: () => {
        this.loading = false;
        this.error = 'Login failed. Please check username/password.';
      }
    });
  }
}

