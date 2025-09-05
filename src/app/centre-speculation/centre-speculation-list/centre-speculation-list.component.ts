import { Component, OnInit } from '@angular/core';
import Swal from 'sweetalert2';
import { CentreSpeculation, CentreSpeculationService } from '../../services/centre-speculation.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-centre-speculation-list',
  templateUrl: './centre-speculation-list.component.html',
  styleUrls: ['./centre-speculation-list.component.scss']
})
export class CentreSpeculationListComponent implements OnInit {
  centreSpeculations: CentreSpeculation[] = [];
  loading = false;

  constructor(
    private service: CentreSpeculationService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.service.getAll().subscribe({
      next: data => { this.centreSpeculations = data; this.loading = false; },
      error: err => { this.loading = false; console.error(err); }
    });
  }

  add(): void { this.router.navigate(['/centre-speculation-form']); }

  edit(c: CentreSpeculation): void { this.router.navigate(['/centre-speculation-form', c.id]); }

  delete(c: CentreSpeculation): void {
    Swal.fire({
      title: `Désactiver ce Centre?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler'
    }).then(result => {
      if (result.isConfirmed) {
        this.service.softDelete(c.id).subscribe({
          next: () => {
            Swal.fire({ icon: 'success', title: 'CentreSpeculation désactivé', timer: 2000, showConfirmButton: false });
            this.fetch();
          },
          error: err => {
            Swal.fire({ icon: 'error', title: 'Suppression échouée', text: err?.message || '' });
            console.error(err);
          }
        });
      }
    });
  }
}
