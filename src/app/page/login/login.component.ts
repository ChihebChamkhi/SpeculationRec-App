import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  usernameOrEmail: string = '';
  password: string = '';
  hidePassword: boolean = true; // ✅ Added for show/hide toggle
  errorMessage: string = '';

  constructor(private authService: AuthService, private router: Router) {}

  loginBtn() {
    this.authService.login(this.usernameOrEmail, this.password).subscribe(user => {
      if (user) {
        const role = this.authService.getRole(); // Must return 'Admin', 'DirecteurCentre', or 'DirecteurUsine'

        // Redirect based on role
        switch(role) {
          case 'Admin':
            this.router.navigate(['/dashboard']);
            break;
          case 'DirecteurCentre':
            this.router.navigate(['/user-profile']); // Default page for DirecteurCentre
            break;
          case 'DirecteurUsine':
            this.router.navigate(['/user-profile']); // Default page for DirecteurUsine
            break;
          default:
            this.router.navigate(['/login']); // fallback if role is unknown
        }

      } else {
        this.errorMessage = 'Nom d’utilisateur ou mot de passe invalide';
      }
    }, err => {
      // Optional: handle network/server errors
      this.errorMessage = 'Erreur lors de la connexion, veuillez réessayer.';
      console.error(err);
    });
  }
}
