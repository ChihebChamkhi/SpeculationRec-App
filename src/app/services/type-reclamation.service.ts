import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface TypeReclamation {
  id: string;
  label: string;
  isActif: boolean;
}

@Injectable({ providedIn: 'root' })
export class TypeReclamationService {
  private baseUrl = `${environment.apiBaseUrl}/typereclamations`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<TypeReclamation[]> {
    return this.http.get<TypeReclamation[]>(this.baseUrl);
  }

  getById(id: string): Observable<TypeReclamation> {
    return this.http.get<TypeReclamation>(`${this.baseUrl}/${id}`);
  }

  create(payload: Omit<TypeReclamation, 'id'>): Observable<TypeReclamation> {
    return this.http.post<TypeReclamation>(this.baseUrl, payload);
  }

  update(id: string, payload: TypeReclamation): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
