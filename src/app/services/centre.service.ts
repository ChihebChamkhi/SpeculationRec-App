import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface Centre {
  id: string;
  label: string;
  code: string;
  isActif: boolean;
}

@Injectable({ providedIn: 'root' })
export class CentreService {
  private baseUrl = `${environment.apiBaseUrl}/centres`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Centre[]> {
    return this.http.get<Centre[]>(this.baseUrl);
  }

  getById(id: string): Observable<Centre> {
    return this.http.get<Centre>(`${this.baseUrl}/${id}`);
  }

  create(payload: Omit<Centre,'id'>): Observable<Centre> {
    return this.http.post<Centre>(this.baseUrl, payload);
  }

  update(id: string, payload: Centre): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
