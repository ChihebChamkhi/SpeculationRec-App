import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface Messagerie {
  id: string;
  isActif: boolean;
  fkUtilisateur: string;
  utilisateurNom?: string;
  fkSpeculation: string;
  speculationLabel?: string;
}

@Injectable({ providedIn: 'root' })
export class MessagerieService {
  private baseUrl = `${environment.apiBaseUrl}/messageries`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Messagerie[]> {
    return this.http.get<Messagerie[]>(this.baseUrl);
  }

  getById(id: string): Observable<Messagerie> {
    return this.http.get<Messagerie>(`${this.baseUrl}/${id}`);
  }

  create(payload: Omit<Messagerie, 'id'>): Observable<Messagerie> {
    return this.http.post<Messagerie>(this.baseUrl, payload);
  }

  update(id: string, payload: Messagerie): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
