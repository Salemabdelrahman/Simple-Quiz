import { Routes } from '@angular/router';
import { authGuard, noAuthGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  // Redirect root to dashboard
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },

  // ------------------------------------- Auth routes - Public pages --------------------------------------
  {
    path: 'auth',
    canActivate: [noAuthGuard], // Guard to prevent access if already logged in
    children: [
      {
        path: 'login',
        loadComponent: () => import('./features/auth/login/login').then((m) => m.Login),
      },
      {
        path: 'register',
        loadComponent: () => import('./features/auth/register/register').then((m) => m.Register),
      },
    ],
  },

  // --------------------------- Protected Routes — AuthGuard - Dashboard --------------------------
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./features/dashboard/dashboard').then((m) => m.Dashboard),
  },

  // ------------------------- Quiz => ( active , result/:id , history ) --------------------------------
  {
    path: 'quiz',
    canActivate: [authGuard],
    children: [
      // Active
      {
        path: 'active',
        loadComponent: () => import('./features/active/active').then((m) => m.Active),
      },
      // Result
      {
        path: 'result/:id',
        loadComponent: () =>
          import('./features/quiz/quiz-result/quiz-result').then((m) => m.QuizResult),
      },
      // History
      {
        path: 'history',
        loadComponent: () =>
          import('./features/quiz/quiz-history/quiz-history').then((m) => m.QuizHistory),
      },
    ],
  },

  //  ---------------------- profile page ----------------------
  {
    path: 'profile',
    canActivate: [authGuard],
    loadComponent: () => import('./features/profile/profile').then((m) => m.Profile),
  },

  //  ---------------------- Wildcard route for 404 - Not Found ----------------------
  {
    path: '**',
    loadComponent: () => import('./shared/components/not-found/not-found').then((m) => m.NotFound),
  },
];
