import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { Observable } from 'rxjs';
import {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  UserProfile,
  UpdateProfileRequest,
  ChangePasswordRequest,
} from '../models/auth.models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly API = 'https://localhost:7237/api/auth';
  private readonly TOKEN_KEY = 'sq_token';
  private readonly USER_KEY = 'sq_user';

  // Using Angular's signal alternative to BehaviorSubject for reactive state management
  private _currentUser = signal<AuthResponse | null>(this.loadUser());

  // computed — calculated automatically from _currentUser
  readonly currentUser = this._currentUser.asReadonly(); // To prevent external mutation
  readonly isLoggedIn = computed(() => this._currentUser() !== null);
  readonly userRole = computed(() => this._currentUser()?.role || '');
  readonly userFullName = computed(() =>
    `${this._currentUser()?.firstName ?? ''} ${this._currentUser()?.lastName ?? ''}`.trim(),
  );

  constructor(
    private http: HttpClient,
    private router: Router,
  ) { }

  // -------------- Methods for Authentication --------------
  register(data: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.API}/register`, data)
      .pipe(tap((response) => this.saveSession(response)));
  }

  login(data: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.API}/login`, data)
      .pipe(tap((response) => this.saveSession(response)));
  }

  getProfile(): Observable<UserProfile> {
    return this.http.get<UserProfile>(`${this.API}/me`);
  }

  updateProfile(data: UpdateProfileRequest): Observable<void> {
    return this.http.put<void>(`${this.API}/me`, data);
  }

  changePassword(data: ChangePasswordRequest): Observable<void> {
    return this.http.put<void>(`${this.API}/change-password`, data);
  }

  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.USER_KEY);
    this._currentUser.set(null);
    this.router.navigate(['/auth/login']);
  }

  updateCurrentUser(firstName: string, lastName: string): void {
    const current = this._currentUser();
    if (current) {
      const updatedUser = { ...current, firstName, lastName };
      localStorage.setItem(this.USER_KEY, JSON.stringify(updatedUser));
      this._currentUser.set(updatedUser);
    }
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  // ======== Private ========
  private saveSession(res: AuthResponse): void {
    localStorage.setItem(this.TOKEN_KEY, res.token);
    localStorage.setItem(this.USER_KEY, JSON.stringify(res));
    this._currentUser.set(res);
  }

  private loadUser(): AuthResponse | null {
    try {
      const raw = localStorage.getItem(this.USER_KEY);
      return raw ? (JSON.parse(raw) as AuthResponse) : null;
    } catch {
      return null;
    }
  }
}
