import { DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable, Subject, catchError, defer, map, of, startWith, switchMap, timeout } from 'rxjs';

export type Remote<T> =
  | { status: 'loading' }
  | { status: 'success'; data: T }
  | { status: 'error'; message: string };

// Create in an injection context. A retry cancels the previous read.
export class RemoteQuery<T> {
  private readonly refresh = new Subject<void>();
  private readonly value = signal<Remote<T>>({ status: 'loading' });
  readonly state = this.value.asReadonly();

  constructor(fetch: () => Observable<T>, message: string) {
    this.refresh.pipe(
      startWith(undefined),
      switchMap(() => defer(fetch).pipe(
        timeout(15000),
        map(data => ({ status: 'success' as const, data })),
        catchError(() => of({ status: 'error' as const, message })),
        startWith({ status: 'loading' as const })
      )),
      takeUntilDestroyed(inject(DestroyRef))
    ).subscribe(next => this.value.set(next));
  }

  reload() { this.refresh.next(); }

  update(change: (value: T) => T) {
    this.value.update(state => state.status === 'success'
      ? { status: 'success', data: change(state.data) } : state);
  }
}
