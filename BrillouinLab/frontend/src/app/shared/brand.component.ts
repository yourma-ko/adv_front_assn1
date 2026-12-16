import { Component } from '@angular/core';

@Component({
  selector: 'lab-brand',
  standalone: true,
  template: `
    <span class="brand">
      <svg viewBox="0 0 36 36" width="34" height="34" aria-hidden="true">
        <rect width="36" height="36" rx="10" fill="#254ec8"/>
        <path d="M5 20h4l3-9 4 16 4-20 4 17 2-8 2 4h3" fill="none" stroke="white"
          stroke-linecap="round" stroke-linejoin="round" stroke-width="2.1"/>
      </svg>Brillouin Lab
    </span>`
})
export class BrandComponent {}
