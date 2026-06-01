import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { catchError, throwError } from 'rxjs';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const token = authService.getToken();

  // Clone the request to add the Authorization header if token exists
  const authReq = token
    ? req.clone({
        // clone the request to add the Authorization header
        setHeaders: {
          Authorization: `Bearer ${token}`,
        },
      })
    : req; // If no token, proceed with the original request

  return next(authReq).pipe(
    // Handle errors globally
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        // Unauthorized - token might be invalid or expired
        authService.logout(); // Clear session and state
        router.navigate(['/auth/login']); // Redirect to login page
      }
      return throwError(() => error); // Propagate the error
    }),
  );
};
