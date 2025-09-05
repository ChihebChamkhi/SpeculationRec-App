import { Component, OnInit } from '@angular/core';
import { UtilisateurService, Utilisateur } from '../../services/utilisateur.service';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-utilisateur-list',
  templateUrl: './utilisateur-list.component.html',
  styleUrls: ['./utilisateur-list.component.scss']
})
export class UtilisateurListComponent implements OnInit {
  users: Utilisateur[] = [];
  loading = false;

  constructor(
    private utilisateurService: UtilisateurService,
    private router: Router,
    private snack: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.utilisateurService.getAll().subscribe({
      next: data => { this.users = data; this.loading = false; },
      error: err => { this.loading = false; console.error(err); }
    });
  }

  addUser(): void {
    this.router.navigate(['/utilisateur-form']); // Add mode
  }

  editUser(u: Utilisateur): void {
    this.router.navigate(['/utilisateur-form', u.id]); // Edit mode
  }


  deleteUser(u: Utilisateur): void {
    Swal.fire({
      title: `Désactiver ${u.nomPrenom}?`,
     
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler',
      reverseButtons: true
    }).then((result) => {
      if (result.isConfirmed) {
        this.utilisateurService.softDelete(u.id).subscribe({
          next: () => {
            Swal.fire('Désactivé!', 'L\'utilisateur a été désactivé.', 'success');
            this.fetch();
          },
          error: err => {
            Swal.fire('Erreur!', 'La suppression a échoué.', 'error');
            console.error(err);
          }
        });
      }
    });
  }







}
