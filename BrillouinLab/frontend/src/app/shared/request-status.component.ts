import { Component, input, output } from '@angular/core';
import { Remote } from '../core/remote';

@Component({
  selector: 'lab-request-status',
  standalone: true,
  template: `
    @if (state(); as result) {
      @if (result.status === 'loading') {
        <section class="panel request" role="status">
          <span class="spinner"></span><strong>{{ loading() }}</strong>
        </section>
      } @else if (result.status === 'error') {
        <section class="panel request" role="alert">
          <strong>{{ result.message }}</strong><button class="primary" (click)="retry.emit()">Retry</button>
        </section>
      }
    }`
})
export class RequestStatusComponent {
  readonly state = input.required<Remote<unknown>>();
  readonly loading = input.required<string>();
  readonly retry = output<void>();
}
