import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Session } from './core/session';
import { WorkspaceStore } from './core/workspace.store';
import { BrandComponent } from './shared/brand.component';

@Component({
  selector: 'lab-shell',
  standalone: true,
  imports: [BrandComponent, RouterLink, RouterLinkActive, RouterOutlet],
  providers: [WorkspaceStore],
  template: `
    <header><div class="wrap top">
      <a routerLink="/overview"><lab-brand /></a>
      <nav aria-label="Workspace">
        <a routerLink="/overview" routerLinkActive="active" ariaCurrentWhenActive="page">Overview</a>
        <a routerLink="/methods" routerLinkActive="active" ariaCurrentWhenActive="page">Methods
          @if (store.state().status === 'success') {
            <span class="counter" data-testid="rated-count" title="Methods rated">{{ store.stats().rated }}</span>
          }
        </a>
        <a routerLink="/recommendations" routerLinkActive="active" ariaCurrentWhenActive="page">Recommendations</a>
      </nav>
      <a routerLink="/profile" class="profile-link" routerLinkActive="active" aria-label="Profile">
        <span class="avatar">{{ session.user()?.displayName?.charAt(0)?.toUpperCase() }}</span>
        <span>{{ session.user()?.displayName }}</span>
      </a>
    </div></header>
    <main class="wrap">
      @if (store.notice(); as message) {
        <div class="notice" [class.failure]="message.failed" role="status">
          {{ message.text }}
          <button (click)="store.clearNotice()" aria-label="Dismiss">×</button>
        </div>
      }
      <router-outlet />
    </main>`
})
export class ShellComponent {
  readonly session = inject(Session);
  readonly store = inject(WorkspaceStore);
}
