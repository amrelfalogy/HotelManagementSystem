import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthResponse, LoginRequest, RegisterRequest } from '../models/auth';
import { User } from '../models/user';

const TOKEN_STORAGE_KEY = 'hotel_management_token';
const USER_STORAGE_KEY = 'hotel_management_user';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  
  private userSubject: BehaviorSubject<User | null>;

  constructor(
    private http: HttpClient, 
    private router: Router
  ) {
    this.userSubject = new BehaviorSubject<User | null>(this.readUser());
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${environment.baseUrl}/api/Auth/login`, request)
      .pipe(tap((response) => this.storeSession(response)));
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${environment.baseUrl}/api/Auth/register`, request)
      .pipe(tap((response) => this.storeSession(response)));
  }

  getToken(): string | null {
    return localStorage.getItem(TOKEN_STORAGE_KEY);
  }

  getCurrentUser(): User | null {
    return this.userSubject.value;
  }

  isAuthenticated(): boolean {
    return Boolean(this.getToken());
  }

  logout(): void {
    localStorage.removeItem(TOKEN_STORAGE_KEY);
    localStorage.removeItem(USER_STORAGE_KEY);
    this.userSubject.next(null);
    void this.router.navigate(['/login']);
  }

  private storeSession(response: AuthResponse): void {
    const user: User = {
      id: response.user.id,
      fullName: response.user.fullName,
      email: response.user.email,
      token: response.token,
    };

    localStorage.setItem(TOKEN_STORAGE_KEY, response.token);
    localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(user));
    this.userSubject.next(user);
  }

  private readUser(): User | null {
    const storedUser = localStorage.getItem(USER_STORAGE_KEY);

    if (!storedUser) {
      return null;
    }

    try {
      return JSON.parse(storedUser) as User;
    } catch {
      localStorage.removeItem(USER_STORAGE_KEY);
      return null;
    }
  }
}