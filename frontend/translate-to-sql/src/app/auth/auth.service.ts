import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError, map, timeout } from 'rxjs/operators';

export type AuthResult = 'success' | 'invalid-credentials' | 'technical-error';

@Injectable({ providedIn: 'root' })
export class AuthService {
  readonly AUTH_TIMEOUT_MS = 10000;

  constructor(private http: HttpClient) {}

  login(email: string, password: string): Observable<AuthResult> {
    return this.http.post<{ success: boolean; message: string }>('/api/auth/login', { email, password })
      .pipe(
        timeout(this.AUTH_TIMEOUT_MS),
        map(res => (res.success ? 'success' : 'invalid-credentials')),
        catchError(err => {
          if (err.status === 401) return of<AuthResult>('invalid-credentials');
          return of<AuthResult>('technical-error');
        })
      );
  }
}