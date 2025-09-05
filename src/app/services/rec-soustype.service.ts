import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface RecSousType {
  id: string;
  isActif: boolean;
  fkSousType: string;
  sousTypeLabel?: string;
  fkTypeReclamation: string;
  typeReclamationLabel?: string;
}

@Injectable({ providedIn: 'root' })
export class RecSousTypeService {
  private baseUrl = `${environment.apiBaseUrl}/recsoustypes`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<RecSousType[]> {
    return this.http.get<RecSousType[]>(this.baseUrl);
  }

  getById(id: string): Observable<RecSousType> {
    return this.http.get<RecSousType>(`${this.baseUrl}/${id}`);
  }

  create(payload: Omit<RecSousType,'id'>): Observable<RecSousType> {
    return this.http.post<RecSousType>(this.baseUrl, payload);
  }

  update(id: string, payload: RecSousType): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
