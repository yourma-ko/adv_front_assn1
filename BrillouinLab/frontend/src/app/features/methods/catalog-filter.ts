import { Injectable, computed, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { WorkspaceStore } from '../../core/workspace.store';
import { filterMethods } from '../../core/metrics';

@Injectable()
export class CatalogFilter {
  private readonly store = inject(WorkspaceStore);
  readonly query = signal(inject(ActivatedRoute).snapshot.queryParamMap.get('q') ?? '');
  readonly category = signal('');
  readonly dimension = signal(0);
  readonly results = computed(() =>
    filterMethods(this.store.snapshot().methods, this.query(), this.category(), this.dimension()));

  reset() {
    this.query.set('');
    this.category.set('');
    this.dimension.set(0);
  }
}
