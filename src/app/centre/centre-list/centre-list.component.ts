import { Component, OnInit } from '@angular/core';
import { Centre, CentreService } from '../../services/centre.service';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-centre-list',
  templateUrl: './centre-list.component.html',
  styleUrls: ['./centre-list.component.scss']
})
export class CentreListComponent implements OnInit {
  centres: Centre[] = [];
  loading = false;

  constructor(
    private centreService: CentreService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.centreService.getAll().subscribe({
      next: data => { this.centres = data; this.loading = false; },
      error: err => { this.loading = false; console.error(err); }
    });
  }

  addCentre(): void {
    this.router.navigate(['/centre-form']);
  }

  editCentre(c: Centre): void {
    this.router.navigate(['/centre-form', c.id]);
  }

  deleteCentre(c: Centre): void {
    Swal.fire({
      title: `Désactiver ${c.label}?`,
  
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler',
      reverseButtons: true
    }).then((result) => {
      if (result.isConfirmed) {
        this.centreService.softDelete(c.id).subscribe({
          next: () => {
            Swal.fire('Désactivé!', 'Le centre a été désactivé.', 'success');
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
