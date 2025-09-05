import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface CentreSpeculation {
  id: string;
  activation: string;
  isActif: boolean;
  fkCentre: string;
  fkSpeculation: string;
  centreLabel?: string;
  speculationLabel?: string;
}

@Injectable({ providedIn: 'root' })
export class CentreSpeculationService {
  private baseUrl = `${environment.apiBaseUrl}/centrespeculations`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<CentreSpeculation[]> {
    return this.http.get<CentreSpeculation[]>(this.baseUrl);
  }

  getById(id: string): Observable<CentreSpeculation> {
    return this.http.get<CentreSpeculation>(`${this.baseUrl}/${id}`);
  }

  create(payload: Omit<CentreSpeculation, 'id'>): Observable<CentreSpeculation> {
    return this.http.post<CentreSpeculation>(this.baseUrl, payload);
  }

  update(id: string, payload: CentreSpeculation): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
