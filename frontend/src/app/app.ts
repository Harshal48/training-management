import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-root',
  imports: [CommonModule, RouterOutlet, RouterLink],
  templateUrl: './shell.html',
  styleUrl: './app.css'
})
export class App {
  private readonly auth = inject(AuthService);

  protected readonly title = signal('Training Management');
  protected readonly state = this.auth.state;

  protected readonly userName = computed(() => {
    const s = this.state();
    return s.isAuthenticated ? s.userName : '';
  });

  protected readonly role = computed(() => {
    const s = this.state();
    return s.isAuthenticated ? s.role : '';
  });

  protected readonly isAdmin = computed(() => {
    const s = this.state();
    return s.isAuthenticated && s.role === 'Admin';
  });

  logout() {
    this.auth.logout();
  }
}
