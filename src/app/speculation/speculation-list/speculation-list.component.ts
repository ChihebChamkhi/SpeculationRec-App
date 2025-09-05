import { Component, OnInit } from '@angular/core';
import { SpeculationService, Speculation } from '../../services/speculation.service';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-speculation-list',
  templateUrl: './speculation-list.component.html',
  styleUrls: ['./speculation-list.component.scss']
})
export class SpeculationListComponent implements OnInit {
  speculations: Speculation[] = [];
  loading = false;

  constructor(
    private speculationService: SpeculationService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.speculationService.getAll().subscribe({
      next: data => { this.speculations = data; this.loading = false; },
      error: err => { this.loading = false; console.error(err); }
    });
  }

  addSpeculation(): void {
    this.router.navigate(['/speculation-form']);
  }

  editSpeculation(s: Speculation): void {
    this.router.navigate(['/speculation-form', s.id]);
  }

  deleteSpeculation(s: Speculation): void {
    Swal.fire({
      title: `Désactiver ${s.label}?`,
    
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler',
      reverseButtons: true
    }).then((result) => {
      if (result.isConfirmed) {
        this.speculationService.softDelete(s.id).subscribe({
          next: () => {
            Swal.fire('Désactivée!', 'La spéculation a été désactivée.', 'success');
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
