import { Component, OnInit } from '@angular/core';
import { FicheReclamation, FicheReclamationService } from '../../services/fiche-reclamation.service';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-fiche-reclamation-list',
  templateUrl: './fiche-reclamation-list.component.html',
  styleUrls: ['./fiche-reclamation-list.component.scss']
})
export class FicheReclamationListComponent implements OnInit {
  fiches: FicheReclamation[] = [];
  loading = false;

  constructor(
    private ficheService: FicheReclamationService,
    private router: Router,
    private snack: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.ficheService.getAll().subscribe({
      next: data => { this.fiches = data; this.loading = false; },
      error: err => { this.loading = false; console.error(err); }
    });
  }

  addFiche(): void {
    this.router.navigate(['/fiche-reclamation-form']);
  }

  editFiche(f: FicheReclamation): void {
    this.router.navigate(['/fiche-reclamation-form', f.id]);
  }

  deleteFiche(f: FicheReclamation): void {
    Swal.fire({
      title: 'Désactiver cette fiche ?',
     
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler'
    }).then(result => {
      if (result.isConfirmed) {
        this.ficheService.softDelete(f.id).subscribe({
          next: () => {
            Swal.fire('Désactivé', 'Fiche désactivée', 'success');
            this.fetch();
          },
          error: err => {
            Swal.fire('Erreur', 'Suppression échouée', 'error');
            console.error(err);
          }
        });
      }
    });
  }
  
}
