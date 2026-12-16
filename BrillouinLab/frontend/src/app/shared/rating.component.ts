import { Component, input, output } from '@angular/core';

@Component({
  selector: 'lab-rating', standalone: true,
  template: `
    <div class="rating" role="group" [attr.aria-label]="'Rate ' + name()">
      @for (score of [1, 2, 3, 4, 5]; track score) {
        <button [disabled]="disabled()" [attr.aria-pressed]="value() === score"
          [attr.aria-label]="score + ' out of 5'" (click)="rated.emit(score)">{{ score }}</button>
      }
    </div>`
})
export class RatingComponent {
  readonly name = input.required<string>();
  readonly value = input<number>();
  readonly disabled = input(false);
  readonly rated = output<number>();
}
