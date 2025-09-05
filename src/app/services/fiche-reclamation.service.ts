import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface FicheReclamation {
  id: string;
  isActif: boolean;
  lot: number;
  quantite: number;
  description: string;
  dateReclamation: Date;
  dateCloture: Date;
  dateReponseReclamat: Date;
  dateReponseCommen: Date;
  consultReponse: string;
  dateConsultationReponse: Date;
  commentaireAudit: string;
  reponseReclamation: string;
  dateReception: Date;
  numeroCamion: number;
  numeroBatiment: number;
  respsaisie: string;

  fkCentreSpeculation: string;
  centreLabel?: string;

  fkRec_soustype: string;
  recSousTypeLabel?: string;

  fkUsine: string;
  usineName?: string;
}

@Injectable({ providedIn: 'root' })
export class FicheReclamationService {
  private baseUrl = `${environment.apiBaseUrl}/fichereclamations`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<FicheReclamation[]> {
    return this.http.get<FicheReclamation[]>(this.baseUrl);
  }

  getById(id: string): Observable<FicheReclamation> {
    return this.http.get<FicheReclamation>(`${this.baseUrl}/${id}`);
  }

  create(payload: Omit<FicheReclamation, 'id'>): Observable<FicheReclamation> {
    return this.http.post<FicheReclamation>(this.baseUrl, payload);
  }

  update(id: string, payload: FicheReclamation): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  softDelete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
