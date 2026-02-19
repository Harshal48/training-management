import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const adminGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const s = auth.state();
  if (!s.isAuthenticated) return router.parseUrl('/login');
  if (s.role === 'Admin') return true;

  return router.parseUrl('/my-trainings');
};

