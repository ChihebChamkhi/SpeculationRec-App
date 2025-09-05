import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { UtilisateurService, Utilisateur } from '../../services/utilisateur.service';
import Swal from 'sweetalert2';

export enum Role {
  Admin = 0,
  DirecteurCentre = 1,
  DirecteurUsine = 2
}

@Component({
  selector: 'app-utilisateur-form',
  templateUrl: './utilisateur-form.component.html',
  styleUrls: ['./utilisateur-form.component.scss']
})
export class UtilisateurFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;
  hidePassword = true;

  roles = [
    { label: 'Admin', value: Role.Admin },
    { label: 'DirecteurCentre', value: Role.DirecteurCentre },
    { label: 'DirecteurUsine', value: Role.DirecteurUsine }
  ];

  constructor(
    private fb: FormBuilder,
    private utilisateurService: UtilisateurService,
    private router: Router,
    private route: ActivatedRoute,
    private snack: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      nomPrenom: ['', Validators.required],
      matricule: ['', Validators.required],
      adresseMessagerie: ['', [Validators.required, Validators.email]],
      role: [null, Validators.required],
      password: ['', [
        Validators.required,
        Validators.pattern(/^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$/)
      ]],
      passwordConfirm: ['', Validators.required], 
      isActif: [true]
    });

    this.id = this.route.snapshot.paramMap.get('id') || '';
    if (this.id) {
      this.isEdit = true;
      this.loading = true;
      this.utilisateurService.getById(this.id).subscribe({
        next: (user) => {
          const numericRole =
            this.roles.find(r => r.label === user.role)?.value ??
            (typeof user.role === 'number' ? user.role : null);

          this.form.patchValue({ ...user, role: numericRole });
          this.loading = false;
        },
        error: () => { this.loading = false; }
      });
    }
  }

  submit(): void {
    if (this.form.invalid) return;
  
    const raw = this.form.value;
  
    if (raw.password !== raw.passwordConfirm) {
      Swal.fire({
        icon: 'error',
        title: 'Erreur',
        text: 'Les mots de passe ne correspondent pas.'
      });
      this.loading = false;
      return;
    }
  
    this.loading = true;
  
    const payload: Utilisateur = {
      id: this.id || undefined,
      nomPrenom: raw.nomPrenom,
      matricule: raw.matricule,
      adresseMessagerie: raw.adresseMessagerie,
      role: raw.role,
      isActif: raw.isActif,
      password: raw.password
    };
  
    if (this.isEdit) {
      // --- UPDATE ---
      this.utilisateurService.update(this.id, payload).subscribe({
        next: () => {
          Swal.fire({
            icon: 'success',
            title: 'Utilisateur modifié!',
            showConfirmButton: false,
            timer: 1500
          });
          this.router.navigate(['/utilisateurs']);
        },
        error: (err) => {
          Swal.fire({
            icon: 'error',
            title: 'Erreur',
            text: 'Impossible de modifier l\'utilisateur.'
          });
          console.error(err);
          this.loading = false;
        }
      });
    } else {
      // --- CREATE ---
      if (!payload.password || payload.password.trim() === '') {
        Swal.fire({
          icon: 'error',
          title: 'Erreur',
          text: 'Le mot de passe est requis.'
        });
        this.loading = false;
        return;
      }
  
      this.utilisateurService.create(payload).subscribe({
        next: () => {
          Swal.fire({
            icon: 'success',
            title: 'Utilisateur ajouté!',
            showConfirmButton: false,
            timer: 1500
          });
          this.router.navigate(['/utilisateurs']);
        },
        error: (err) => {
          Swal.fire({
            icon: 'error',
            title: 'Erreur',
            text: 'Impossible d\'ajouter l\'utilisateur.'
          });
          console.error(err);
          this.loading = false;
        }
      });
    }
  }
  



  
  cancel(): void {
    this.router.navigate(['/utilisateurs']);
  }
}
