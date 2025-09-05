import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface Speculation {
  id?: string;
  label: string;
  code: string;
  fkUtilisateur: string;
  utilisateurNomPrenom?: string;
  isActif: boolean;
}

@Injectable({ providedIn: 'root' })
export class SpeculationService {
  private baseUrl = `${environment.apiBaseUrl}/speculations`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Speculation[]> {
    return this.http.get<Speculation[]>(this.baseUrl);
  }

  getById(id: string): Observable<Speculation> {
    return this.http.get<Speculation>(`${this.baseUrl}/${id}`);
  }

  create(payload: Speculation): Observable<Speculation> {
    return this.http.post<Speculation>(this.baseUrl, payload);
  }

  update(id: string, payload: Speculation): Observable<Speculation> {
    return this.http.put<Speculation>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
