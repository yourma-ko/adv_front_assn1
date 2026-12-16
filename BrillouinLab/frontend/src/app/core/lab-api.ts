import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { EMPTY, expand, map, reduce } from 'rxjs';
import { Interaction, Login, Method, Page, Profile, Ranking, Rating } from './models';

@Injectable({ providedIn: 'root' })
export class LabApi {
  private readonly http = inject(HttpClient);

  login(email: string, password: string) {
    return this.http.post<Login>('/api/auth/login', { email, password });
  }

  updateProfile(displayName: string, researchArea: string) {
    return this.http.put<Profile>('/api/users/me', { displayName, researchArea });
  }

  methods() {
    const pageSize = 100;
    const pageAt = (page: number) =>
      this.http.get<Page<Method>>('/api/methods', { params: { page, pageSize } });
    return pageAt(1).pipe(
      expand((page, index) => page.items.length > 0 && (index + 1) * pageSize < page.totalCount
        ? pageAt(index + 2) : EMPTY),
      reduce((all, page) => all.concat(page.items), [] as Method[])
    );
  }

  ratings() {
    return this.http.get<Page<Rating>>('/api/interactions/ratings/me').pipe(map(page => page.items));
  }

  rate(methodId: string, rating: number) {
    return this.http.post<Interaction>('/api/interactions', { methodId, action: 'rating', rating });
  }

  recommendations() {
    return this.http.get<Ranking>('/api/recommendations/me', { params: { limit: 20 } });
  }
}
