import { Injectable } from '@angular/core';
import { UtilisateurService, Utilisateur } from './utilisateur.service';
import { Observable, of } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  constructor(private utilisateurService: UtilisateurService) {}

  login(usernameOrEmail: string, password: string): Observable<Utilisateur | null> {
    return this.utilisateurService.getAll().pipe(
      map(users => {
        const user = users.find(u =>
          (u.nomPrenom === usernameOrEmail || u.adresseMessagerie === usernameOrEmail)
          && u.password === password
        );
        if (user) {
          localStorage.setItem('userRole', user.role);
          localStorage.setItem('username', user.nomPrenom);
          return user;
        }
        return null;
      })
    );
  }

  unlock(password: string): Observable<boolean> {
    const username = localStorage.getItem('username');
    if (!username) return of(false);
    return this.utilisateurService.getAll().pipe(
      map(users => {
        const user = users.find(u => u.nomPrenom === username && u.password === password);
        return !!user;
      })
    );
  }

  logout(): void {
    localStorage.removeItem('username');
    localStorage.removeItem('userRole');
  }

  getRole(): string | null {
    return localStorage.getItem('userRole');
  }

  getUsername(): string | null {
    return localStorage.getItem('username');
  }
}
