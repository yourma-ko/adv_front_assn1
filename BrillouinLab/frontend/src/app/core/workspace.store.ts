import { DestroyRef, Injectable, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize, forkJoin, timeout } from 'rxjs';
import { LabApi } from './lab-api';
import { Method } from './models';
import { RemoteQuery } from './remote';
import { summarize, upsertRating } from './metrics';

// One instance for the authenticated shell. It is destroyed when the user signs out.
@Injectable()
export class WorkspaceStore {
  private readonly api = inject(LabApi);
  private readonly destroy = inject(DestroyRef);
  private readonly query = new RemoteQuery(
    () => forkJoin({ methods: this.api.methods(), ratings: this.api.ratings() }),
    'Could not load methods and ratings. Check the API connection and try again.'
  );
  readonly state = this.query.state;
  private readonly writing = signal<string | null>(null);
  readonly savingId = this.writing.asReadonly();
  private readonly feedback = signal<{ text: string; failed: boolean } | null>(null);
  readonly notice = this.feedback.asReadonly();
  readonly snapshot = computed(() => {
    const response = this.state();
    return response.status === 'success' ? response.data : { methods: [], ratings: [] };
  });
  readonly stats = computed(() => summarize(this.snapshot().methods, this.snapshot().ratings));

  clearNotice() { this.feedback.set(null); }

  reload() {
    if (this.savingId()) return;
    this.clearNotice();
    this.query.reload();
  }

  rate(method: Method, score: number) {
    if (this.state().status !== 'success' || this.savingId() ||
        !Number.isInteger(score) || score < 1 || score > 5 || this.stats().byId.get(method.id) === score) return;
    this.writing.set(method.id);
    this.clearNotice();
    this.api.rate(method.id, score).pipe(
      timeout(15000),
      takeUntilDestroyed(this.destroy),
      finalize(() => this.writing.set(null))
    ).subscribe({
      next: response => {
        const saved = {
          methodId: response.methodId, rating: response.rating, updatedAt: response.createdAt,
          name: method.name, category: method.category
        };
        this.query.update(data => ({ ...data, ratings: upsertRating(data.ratings, saved) }));
        this.feedback.set({ text: method.name + ' rated ' + score + '/5.', failed: false });
      },
      error: () => this.feedback.set({
        text: 'The server did not confirm your rating. Refresh to check it before trying again.', failed: true
      })
    });
  }
}
