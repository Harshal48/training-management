import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { adminGuard } from './guards/admin.guard';
import { LoginPage } from './pages/login.page';
import { MyTrainingsPage } from './pages/my-trainings.page';
import { AdminTrainingsPage } from './pages/admin-trainings.page';
import { AdminAssignmentsPage } from './pages/admin-assignments.page';
import { AdminMonitorPage } from './pages/admin-monitor.page';
import { AdminUsersPage } from './pages/admin-users.page';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'login' },

  { path: 'login', component: LoginPage },
  { path: 'my-trainings', component: MyTrainingsPage, canActivate: [authGuard] },

  { path: 'admin/trainings', component: AdminTrainingsPage, canActivate: [adminGuard] },
  { path: 'admin/users', component: AdminUsersPage, canActivate: [adminGuard] },
  { path: 'admin/assignments', component: AdminAssignmentsPage, canActivate: [adminGuard] },
  { path: 'admin/monitor', component: AdminMonitorPage, canActivate: [adminGuard] },

  { path: '**', redirectTo: 'login' }
];
