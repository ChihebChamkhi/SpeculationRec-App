import { Component, OnInit } from '@angular/core';
import Swal from 'sweetalert2';
import { TypeReclamation, TypeReclamationService } from '../../services/type-reclamation.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-type-reclamation-list',
  templateUrl: './type-reclamation-list.component.html',
  styleUrls: ['./type-reclamation-list.component.scss']
})
export class TypeReclamationListComponent implements OnInit {
  types: TypeReclamation[] = [];
  loading = false;

  constructor(
    private service: TypeReclamationService,
    private router: Router
  ) {}

  ngOnInit(): void { this.fetch(); }

  fetch(): void {
    this.loading = true;
    this.service.getAll().subscribe({
      next: data => { this.types = data; this.loading = false; },
      error: err => { console.error(err); this.loading = false; }
    });
  }

  add(): void { this.router.navigate(['/type-reclamation-form']); }

  edit(t: TypeReclamation): void { this.router.navigate(['/type-reclamation-form', t.id]); }

  delete(t: TypeReclamation): void {
    Swal.fire({
      title: `Désactiver ${t.label}?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler'
    }).then(result => {
      if (result.isConfirmed) {
        this.service.softDelete(t.id).subscribe({
          next: () => {
            Swal.fire({ icon: 'success', title: 'TypeReclamation désactivé', timer: 2000, showConfirmButton: false });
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
