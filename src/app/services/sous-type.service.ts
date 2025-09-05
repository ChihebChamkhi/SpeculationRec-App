import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface SousType {
  id: string;
  label: string;
  isActif: boolean;
}

@Injectable({ providedIn: 'root' })
export class SousTypeService {
  private baseUrl = `${environment.apiBaseUrl}/soustypes`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<SousType[]> {
    return this.http.get<SousType[]>(this.baseUrl);
  }

  getById(id: string): Observable<SousType> {
    return this.http.get<SousType>(`${this.baseUrl}/${id}`);
  }

  create(payload: Omit<SousType, 'id'>): Observable<SousType> {
    return this.http.post<SousType>(this.baseUrl, payload);
  }

  update(id: string, payload: SousType): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
