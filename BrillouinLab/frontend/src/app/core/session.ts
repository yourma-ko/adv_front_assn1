import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { Login, Profile } from './models';

@Injectable({ providedIn: 'root' })
export class Session {
  private readonly router = inject(Router);
  private readonly current = signal<Login | null>(null);
  readonly user = computed(() => this.current()?.user);
  readonly token = computed(() => this.current()?.accessToken);

  start(login: Login) {
    this.current.set(login);
    void this.router.navigateByUrl('/overview');
  }

  update(user: Profile) {
    this.current.update(s => s && { ...s, user });
  }

  end() {
    this.current.set(null);
    void this.router.navigateByUrl('/login');
  }
}

export const sessionInterceptor: HttpInterceptorFn = (request, next) => {
  const session = inject(Session);
  const token = session.token();
  if (!token || !request.url.startsWith('/api/') || request.url.startsWith('/api/auth/')) return next(request);
  const authenticated = request.clone({ setHeaders: { Authorization: 'Bearer ' + token } });
  return next(authenticated).pipe(tap({
    error: error => {
      if (error.status === 401 && token === session.token()) session.end();
    }
  }));
};
