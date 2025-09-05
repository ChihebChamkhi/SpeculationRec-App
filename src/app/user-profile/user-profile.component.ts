import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AuthService } from '../services/auth.service';
import { UtilisateurService, Utilisateur } from '../services/utilisateur.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-user-profile',
  templateUrl: './user-profile.component.html',
  styleUrls: ['./user-profile.component.css']
})
export class UserProfileComponent implements OnInit {
  user!: Utilisateur;
  profileForm!: FormGroup;
  hidePassword = true;

  constructor(
    private authService: AuthService,
    private utilisateurService: UtilisateurService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.loadUser();
  }

  private loadUser() {
    const username = this.authService.getUsername();
    if (!username) return;

    // Fetch all users and find the current one
    this.utilisateurService.getAll().subscribe(users => {
      const foundUser = users.find(u => u.nomPrenom === username);
      if (foundUser) {
        this.user = foundUser;
        this.initForm();
      } else {
        Swal.fire('Erreur', 'Utilisateur introuvable', 'error');
      }
    });
  }

  private initForm() {
    this.profileForm = this.fb.group({
      nomPrenom: [this.user.nomPrenom, Validators.required],
      adresseMessagerie: [this.user.adresseMessagerie, [Validators.required, Validators.email]],
      matricule: [{ value: this.user.matricule, disabled: true }],
      password: ['', [
        Validators.required,
        Validators.pattern(/^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$/)
      ]],
      passwordConfirm: ['', Validators.required],
      role: [{ value: this.user.role, disabled: true }],
      isActif: [{ value: this.user.isActif, disabled: true }]
    });
  }

  updateProfile() {
    if (this.profileForm.invalid) {
      Swal.fire('Erreur', 'Veuillez remplir correctement tous les champs requis', 'error');
      return;
    }

    const formValues = this.profileForm.getRawValue();

    if (formValues.password && formValues.password !== formValues.passwordConfirm) {
      Swal.fire('Erreur', 'Les mots de passe ne correspondent pas', 'error');
      return;
    }

    const updatedUser: Utilisateur = {
      ...this.user,
      nomPrenom: formValues.nomPrenom,
      adresseMessagerie: formValues.adresseMessagerie,
      matricule: this.user.matricule,
      password: formValues.password || this.user.password,
      role: this.user.role,
      isActif: this.user.isActif
    };

    this.utilisateurService.update(this.user.id, updatedUser).subscribe({
      next: () => {
        // Assign locally since service returns void
        this.user = { ...updatedUser };
        this.initForm(); // Reinitialize the form with updated values
        Swal.fire('Succès', 'Profil mis à jour avec succès', 'success');
      },
      error: () => Swal.fire('Erreur', 'Erreur lors de la mise à jour du profil', 'error')
    });
  }
}
