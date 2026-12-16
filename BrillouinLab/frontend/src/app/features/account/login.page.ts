import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize, timeout } from 'rxjs';
import { Session } from '../../core/session';
import { LabApi } from '../../core/lab-api';
import { BrandComponent } from '../../shared/brand.component';

@Component({
  standalone: true, imports: [ReactiveFormsModule, BrandComponent],
  template: `
    <main class="login">
      <form class="panel login-box" [formGroup]="form" (ngSubmit)="submit()">
        <lab-brand />
        <h1>Researcher sign in</h1>
        <p>Review image processing methods and your ratings.</p>
        <label>Email address<input formControlName="email" type="email" autocomplete="username" /></label>
        <label>Password<input formControlName="password" type="password" autocomplete="current-password" /></label>
        @if (error()) { <p class="error" role="alert">{{ error() }}</p> }
        <button class="primary" [disabled]="form.invalid || busy()">{{ busy() ? 'Signing in…' : 'Sign in' }}</button>
        <button type="button" class="secondary" [disabled]="busy()" (click)="demo()">Use demo account</button>
      </form>
    </main>`
})
export class LoginPage {
  private readonly api = inject(LabApi);
  private readonly session = inject(Session);
  private readonly destroy = inject(DestroyRef);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]], password: ['', Validators.required]
  });

  demo() {
    this.form.setValue({ email: 'demo@lab.test', password: 'Research!2026' });
    this.submit();
  }

  submit() {
    if (this.form.invalid || this.busy()) return;
    const {email, password} = this.form.getRawValue();
    this.busy.set(true);
    this.error.set('');
    this.api.login(email.trim(), password).pipe(
      timeout(15000), takeUntilDestroyed(this.destroy), finalize(() => this.busy.set(false))
    ).subscribe({
      next: result => this.session.start(result),
      error: err => this.error.set(err.status === 401 ? 'Incorrect email or password.' : 'Sign-in failed. Check the API connection.')
    });
  }
}
