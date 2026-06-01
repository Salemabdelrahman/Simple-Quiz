import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService); // Get the AuthService instance using inject
  const router = inject(Router); // Get the Router instance using inject

  if (auth.isLoggedIn()) return true; // User is authenticated, allow access

  router.navigate(['/auth/login']); // User is not authenticated, redirect to login page
  return false;
};

// Guard to Auth Pages, checks if user is logged in, if not redirects to login page
export const noAuthGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isLoggedIn()) return true; // User is not authenticated, allow access to auth pages

  router.navigate(['/dashboard']); // User is authenticated, redirect to home page
  return false;
};
