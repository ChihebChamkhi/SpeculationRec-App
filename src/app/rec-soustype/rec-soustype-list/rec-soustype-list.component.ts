import { Component, OnInit } from '@angular/core';
import Swal from 'sweetalert2';
import { RecSousType, RecSousTypeService } from '../../services/rec-soustype.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-rec-soustype-list',
  templateUrl: './rec-soustype-list.component.html',
  styleUrls: ['./rec-soustype-list.component.scss']
})
export class RecSousTypeListComponent implements OnInit {
  recs: RecSousType[] = [];
  loading = false;

  constructor(
    private recService: RecSousTypeService,
    private router: Router
  ) {}

  ngOnInit(): void { this.fetch(); }

  fetch(): void {
    this.loading = true;
    this.recService.getAll().subscribe({
      next: data => { this.recs = data; this.loading = false; },
      error: err => { this.loading = false; console.error(err); }
    });
  }

  addRec(): void { this.router.navigate(['/rec-soustype-form']); }

  editRec(r: RecSousType): void { this.router.navigate(['/rec-soustype-form', r.id]); }

  deleteRec(r: RecSousType): void {
    Swal.fire({
      title: `Désactiver ${r.sousTypeLabel}?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler'
    }).then(result => {
      if (result.isConfirmed) {
        this.recService.softDelete(r.id).subscribe({
          next: () => {
            Swal.fire({ icon: 'success', title: 'Sous-type désactivé', timer: 2000, showConfirmButton: false });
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
