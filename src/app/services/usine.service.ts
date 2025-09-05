import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface Usine {
  id: string;
  nomUsine: string;
  fkUtilisateur: string;
  utilisateurNomPrenom?: string;
  isActif: boolean;
}

@Injectable({ providedIn: 'root' })
export class UsineService {
  private baseUrl = `${environment.apiBaseUrl}/usine`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Usine[]> {
    return this.http.get<Usine[]>(this.baseUrl);
  }

  getById(id: string): Observable<Usine> {
    return this.http.get<Usine>(`${this.baseUrl}/${id}`);
  }

  create(payload: Omit<Usine,'id'>): Observable<Usine> {
    return this.http.post<Usine>(this.baseUrl, payload);
  }

  update(id: string, payload: Usine): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
