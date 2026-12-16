import { Component, inject } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { WorkspaceStore } from '../../core/workspace.store';
import { RequestStatusComponent } from '../../shared/request-status.component';
import { CoverageChartComponent } from './coverage-chart.component';

@Component({
  standalone: true, imports: [CoverageChartComponent, RequestStatusComponent, DecimalPipe, RouterLink],
  template: `
    <div class="heading">
      <div><h1>Research overview</h1><p>Your progress across image processing methods</p></div>
      <a class="primary" routerLink="/methods">Explore methods <span aria-hidden="true">→</span></a>
    </div>
    @if (store.state().status === 'success') {
      <div class="metrics">
        <article class="panel"><h3>Methods rated</h3>
          <strong data-testid="rated">{{ store.stats().rated }}</strong><span> / {{ store.snapshot().methods.length }}</span>
        </article>
        <article class="panel"><h3>Average rating</h3>
          <strong data-testid="average">{{ (store.stats().average | number:'1.2-2') ?? '—' }}</strong><span> / 5</span>
        </article>
        <article class="panel"><h3>Unrated methods</h3>
          <strong>{{ store.stats().remaining }}</strong><a class="link" routerLink="/recommendations">See ranking →</a>
        </article>
      </div>
      <div class="columns">
        <section class="panel"><lab-coverage-chart [groups]="store.stats().categories" /></section>
        <section class="panel"><h2>Recent ratings</h2><p>Latest score per method</p>
          @for (rating of store.snapshot().ratings.slice(0, 4); track rating.methodId) {
            <a class="recent" routerLink="/methods" [queryParams]="{q: rating.name}">
              <span>{{ rating.name }}</span><span class="score">{{ rating.rating }} / 5</span>
            </a>
          } @empty { <p>Rate a method to see it here.</p> }
        </section>
      </div>
    } @else {
      <lab-request-status [state]="store.state()" loading="Loading methods and ratings…" (retry)="store.reload()" />
    }`
})
export class OverviewPage {
  readonly store = inject(WorkspaceStore);
}
