import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize, timeout } from 'rxjs';
import { LabApi } from '../../core/lab-api';
import { Session } from '../../core/session';

@Component({
  standalone: true, imports: [ReactiveFormsModule],
  template: `
    <div class="heading"><h1>Research profile</h1>
      <button class="secondary" (click)="session.end()">Sign out</button>
    </div>
    <form class="panel profile-form" [formGroup]="form" (ngSubmit)="save()">
      <h2>{{ session.user()?.email }}</h2>
      <label>Display name<input formControlName="displayName" maxlength="100" /></label>
      <label>Research area<input formControlName="researchArea" maxlength="500" /></label>
      @if (form.invalid) { <p class="error">Enter a display name.</p> }
      <div class="row">
        <button class="primary" [disabled]="form.invalid || !form.dirty || busy()">{{ busy() ? 'Saving…' : 'Save changes' }}</button>
        @if (message()) { <span role="status">{{ message() }}</span> }
      </div>
    </form>`
})
export class ProfilePage {
  readonly session = inject(Session);
  private readonly api = inject(LabApi);
  private readonly destroy = inject(DestroyRef);
  readonly busy = signal(false);
  readonly message = signal('');
  readonly form = inject(FormBuilder).nonNullable.group({
    displayName: [this.session.user()!.displayName, [Validators.required, Validators.pattern(/\S/)]],
    researchArea: [this.session.user()!.researchArea]
  });

  save() {
    if (this.form.invalid || this.busy()) return;
    const data = this.form.getRawValue();
    this.form.disable();
    this.busy.set(true);
    this.message.set('');
    this.api.updateProfile(data.displayName.trim(), data.researchArea.trim()).pipe(
      timeout(15000), takeUntilDestroyed(this.destroy),
      finalize(() => { this.busy.set(false); this.form.enable(); })
    ).subscribe({
      next: profile => {
        this.session.update(profile);
        this.form.reset({ displayName: profile.displayName, researchArea: profile.researchArea });
        this.message.set('Profile saved.');
      },
      error: () => this.message.set('Could not save changes. Please retry.')
    });
  }
}
