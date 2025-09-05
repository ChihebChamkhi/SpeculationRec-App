import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface Article {
  id: string;
  label: string;
  isActif: boolean;
  fkSpeculation: string;
  speculationLabel?: string;
}

@Injectable({ providedIn: 'root' })
export class ArticleService {
  private baseUrl = `${environment.apiBaseUrl}/articles`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Article[]> {
    return this.http.get<Article[]>(this.baseUrl);
  }

  getById(id: string): Observable<Article> {
    return this.http.get<Article>(`${this.baseUrl}/${id}`);
  }

  create(payload: Omit<Article,'id'>): Observable<Article> {
    return this.http.post<Article>(this.baseUrl, payload);
  }

  update(id: string, payload: Article): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
