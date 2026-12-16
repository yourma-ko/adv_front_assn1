import { Component, inject } from '@angular/core';
import { TitleCasePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WorkspaceStore } from '../../core/workspace.store';
import { RatingComponent } from '../../shared/rating.component';
import { RequestStatusComponent } from '../../shared/request-status.component';
import { CatalogFilter } from './catalog-filter';

@Component({
  standalone: true, providers: [CatalogFilter],
  imports: [FormsModule, RatingComponent, RequestStatusComponent, TitleCasePipe],
  templateUrl: './methods.page.html'
})
export class MethodsPage {
  readonly store = inject(WorkspaceStore);
  readonly filter = inject(CatalogFilter);
}
