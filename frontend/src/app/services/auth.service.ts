import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { API_BASE_URL } from '../api.config';
import { LoginRequest, LoginResponse, Role } from '../models/models';
import { tap } from 'rxjs/operators';

type AuthState =
  | { isAuthenticated: false }
  | { isAuthenticated: true; token: string; userName: string; role: Role };

const STORAGE_KEY = 'tm_auth_v1';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = inject(API_BASE_URL);

  readonly state = signal<AuthState>(this.loadFromStorage());

  login(request: LoginRequest) {
    return this.http
      .post<LoginResponse>(`${this.apiBaseUrl}/api/auth/login`, request)
      .pipe(
        tap((res) => {
          const next: AuthState = {
            isAuthenticated: true,
            token: res.token,
            userName: res.userName,
            role: res.role
          };
          localStorage.setItem(STORAGE_KEY, JSON.stringify(next));
          this.state.set(next);
        })
      );
  }

  logout() {
    localStorage.removeItem(STORAGE_KEY);
    this.state.set({ isAuthenticated: false });
  }

  get token(): string | null {
    const s = this.state();
    return s.isAuthenticated ? s.token : null;
  }

  get role(): Role | null {
    const s = this.state();
    return s.isAuthenticated ? s.role : null;
  }

  private loadFromStorage(): AuthState {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      if (!raw) return { isAuthenticated: false };
      const parsed = JSON.parse(raw) as AuthState;
      if (!parsed || (parsed as any).isAuthenticated !== true) return { isAuthenticated: false };
      if (!(parsed as any).token) return { isAuthenticated: false };
      return parsed;
    } catch {
      return { isAuthenticated: false };
    }
  }
}

