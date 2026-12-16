import { Component, Injectable, inject } from '@angular/core';
import { DecimalPipe, PercentPipe, TitleCasePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { toObservable } from '@angular/core/rxjs-interop';
import { filter, switchMap, take } from 'rxjs';
import { WorkspaceStore } from '../../core/workspace.store';
import { LabApi } from '../../core/lab-api';
import { RemoteQuery } from '../../core/remote';
import { RequestStatusComponent } from '../../shared/request-status.component';

@Injectable()
export class RankingStore {
  private readonly api = inject(LabApi);
  private readonly pending = toObservable(inject(WorkspaceStore).savingId);
  // A researcher may open this page before the last rating has reached MongoDB.
  readonly ranking = new RemoteQuery(
    () => this.pending.pipe(filter(id => id === null), take(1), switchMap(() => this.api.recommendations())),
    'Could not load recommendations. Check the API connection and try again.'
  );
}

@Component({
  standalone: true, providers: [RankingStore],
  imports: [RouterLink, DecimalPipe, PercentPipe, TitleCasePipe, RequestStatusComponent],
  templateUrl: './recommendations.page.html'
})
export class RecommendationsPage {
  readonly ranking = inject(RankingStore).ranking;
}
