import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface Utilisateur {
  id: string;
  isActif: boolean;
  nomPrenom: string;
  matricule: string;
  password: string;
  role: string;               // backend sends enum as string (you enabled JsonStringEnumConverter)
  adresseMessagerie: string;  // email
}

@Injectable({ providedIn: 'root' })
export class UtilisateurService {
  private baseUrl = `${environment.apiBaseUrl}/utilisateur`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Utilisateur[]> {
    return this.http.get<Utilisateur[]>(this.baseUrl);
  }

  getById(id: string): Observable<Utilisateur> {
    return this.http.get<Utilisateur>(`${this.baseUrl}/${id}`);
  }

  create(payload: Omit<Utilisateur,'id'>): Observable<Utilisateur> {
    return this.http.post<Utilisateur>(this.baseUrl, payload);
  }

  update(id: string, payload: Utilisateur): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
