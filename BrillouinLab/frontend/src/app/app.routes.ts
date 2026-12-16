import { inject } from '@angular/core';
import { CanActivateFn, Router, Routes } from '@angular/router';
import { Session } from './core/session';
import { ShellComponent } from './shell.component';

const signedIn: CanActivateFn = () =>
  !!inject(Session).user() || inject(Router).createUrlTree(['/login']);

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [() => !inject(Session).user() || inject(Router).createUrlTree(['/overview'])],
    loadComponent: () => import('./features/account/login.page').then(m => m.LoginPage)
  },
  {
    path: '', component: ShellComponent, canActivate: [signedIn], children: [
      { path: '', pathMatch: 'full', redirectTo: 'overview' },
      { path: 'overview', loadComponent: () => import('./features/overview/overview.page').then(m => m.OverviewPage) },
      { path: 'methods', loadComponent: () => import('./features/methods/methods.page').then(m => m.MethodsPage) },
      { path: 'recommendations', loadComponent: () => import('./features/recommendations/recommendations.page').then(m => m.RecommendationsPage) },
      { path: 'profile', loadComponent: () => import('./features/account/profile.page').then(m => m.ProfilePage) }
    ]
  },
  { path: '**', redirectTo: 'overview' }
];
