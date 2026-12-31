import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';
import {
  AuthUser,
  CurrentUserResponse,
  LoginRequest,
  LoginResponse,
  RegisterRequest,
  RegisterResponse,
} from '../models/auth.models';

const TOKEN_STORAGE_KEY = 'swiftbus_auth_token';
const USER_STORAGE_KEY = 'swiftbus_auth_user';
const EXPIRES_STORAGE_KEY = 'swiftbus_auth_expires';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/auth`;

  private readonly tokenSignal = signal<string | null>(this.loadValidToken());
  private readonly userSignal = signal<AuthUser | null>(this.loadStoredUser());

  readonly token = this.tokenSignal.asReadonly();
  readonly currentUser = this.userSignal.asReadonly();
  readonly isAuthenticated = computed(() => Boolean(this.tokenSignal() && this.userSignal()));
  readonly isAdmin = computed(() => this.userSignal()?.role?.toLowerCase() === 'admin');
  readonly isCustomer = computed(() => this.isAuthenticated() && !this.isAdmin());

  register(payload: RegisterRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(`${this.baseUrl}/register`, payload);
  }

  login(payload: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.baseUrl}/login`, payload).pipe(
      tap((response) => {
        this.persistSession(response.token, response.user, response.expiresAt);
      })
    );
  }

  getCurrentUser(): Observable<CurrentUserResponse> {
    return this.http.get<CurrentUserResponse>(`${this.baseUrl}/me`).pipe(
      tap((me) => {
        const parsedId = Number(me.id);
        const existing = this.userSignal();
        const updated: AuthUser = {
          id: Number.isNaN(parsedId) ? (existing?.id ?? 0) : parsedId,
          name: me.name,
          email: me.email,
          role: me.role,
          createdAt: existing?.createdAt,
        };
        this.userSignal.set(updated);
        localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(updated));
      })
    );
  }

  logout(): void {
    this.tokenSignal.set(null);
    this.userSignal.set(null);
    localStorage.removeItem(TOKEN_STORAGE_KEY);
    localStorage.removeItem(USER_STORAGE_KEY);
    localStorage.removeItem(EXPIRES_STORAGE_KEY);
  }

  hasValidToken(): boolean {
    const token = this.tokenSignal();
    if (!token) {
      return false;
    }
    const expiresAt = localStorage.getItem(EXPIRES_STORAGE_KEY);
    if (expiresAt && new Date(expiresAt).getTime() <= Date.now()) {
      this.logout();
      return false;
    }
    return true;
  }

  private persistSession(token: string, user: AuthUser, expiresAt: string): void {
    localStorage.setItem(TOKEN_STORAGE_KEY, token);
    localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(user));
    localStorage.setItem(EXPIRES_STORAGE_KEY, expiresAt);
    this.tokenSignal.set(token);
    this.userSignal.set(user);
  }

  private loadValidToken(): string | null {
    const token = localStorage.getItem(TOKEN_STORAGE_KEY);
    const expiresAt = localStorage.getItem(EXPIRES_STORAGE_KEY);
    if (!token) {
      return null;
    }
    if (expiresAt && new Date(expiresAt).getTime() <= Date.now()) {
      localStorage.removeItem(TOKEN_STORAGE_KEY);
      localStorage.removeItem(USER_STORAGE_KEY);
      localStorage.removeItem(EXPIRES_STORAGE_KEY);
      return null;
    }
    return token;
  }

  private loadStoredUser(): AuthUser | null {
    if (!this.loadValidToken()) {
      return null;
    }
    const raw = localStorage.getItem(USER_STORAGE_KEY);
    if (!raw) {
      return null;
    }
    try {
      return JSON.parse(raw) as AuthUser;
    } catch {
      localStorage.removeItem(USER_STORAGE_KEY);
      return null;
    }
  }
}
