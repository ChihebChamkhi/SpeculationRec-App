import { Component, OnInit } from '@angular/core';
import Swal from 'sweetalert2';
import { SousType, SousTypeService } from '../../services/sous-type.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-sous-type-list',
  templateUrl: './sous-type-list.component.html',
  styleUrls: ['./sous-type-list.component.scss']
})
export class SousTypeListComponent implements OnInit {
  sousTypes: SousType[] = [];
  loading = false;

  constructor(
    private service: SousTypeService,
    private router: Router
  ) {}

  ngOnInit(): void { this.fetch(); }

  fetch(): void {
    this.loading = true;
    this.service.getAll().subscribe({
      next: data => { this.sousTypes = data; this.loading = false; },
      error: err => { this.loading = false; console.error(err); }
    });
  }

  addSousType(): void { this.router.navigate(['/sous-type-form']); }

  editSousType(st: SousType): void { this.router.navigate(['/sous-type-form', st.id]); }

  deleteSousType(st: SousType): void {
    Swal.fire({
      title: `Désactiver ${st.label}?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler'
    }).then(result => {
      if (result.isConfirmed) {
        this.service.softDelete(st.id).subscribe({
          next: () => {
            Swal.fire({ icon: 'success', title: 'SousType désactivé', timer: 2000, showConfirmButton: false });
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
