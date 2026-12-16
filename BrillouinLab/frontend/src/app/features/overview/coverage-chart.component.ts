import { Component, input } from '@angular/core';
import { TitleCasePipe } from '@angular/common';
import { summarize } from '../../core/metrics';

@Component({
  selector: 'lab-coverage-chart', standalone: true, imports: [TitleCasePipe],
  template: `
    <h2>Rating coverage</h2>
    <p>Methods rated in each category</p>
    @for (group of groups(); track group.name) {
      <div class="bar-label"><span>{{ group.name | titlecase }}</span>
        <strong>{{ group.count }} of {{ group.total }}</strong>
      </div>
      <div class="track" role="meter" [attr.aria-label]="group.name" [attr.aria-valuenow]="group.count"
           [attr.aria-valuemax]="group.total" aria-valuemin="0">
        <div [style.width.%]="group.percent"></div>
      </div>
    } @empty { <p>The catalog is empty.</p> }`
})
export class CoverageChartComponent {
  readonly groups = input.required<ReturnType<typeof summarize>['categories']>();
}
