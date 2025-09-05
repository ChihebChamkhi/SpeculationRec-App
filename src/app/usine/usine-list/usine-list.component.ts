import { Component, OnInit } from '@angular/core';
import { Usine, UsineService } from '../../services/usine.service';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-usine-list',
  templateUrl: './usine-list.component.html',
  styleUrls: ['./usine-list.component.scss']
})
export class UsineListComponent implements OnInit {
  usines: Usine[] = [];
  loading = false;

  constructor(
    private usineService: UsineService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.usineService.getAll().subscribe({
      next: data => { this.usines = data; this.loading = false; },
      error: err => { this.loading = false; console.error(err); }
    });
  }

  addUsine(): void {
    this.router.navigate(['/usine-form']);
  }

  editUsine(u: Usine): void {
    this.router.navigate(['/usine-form', u.id]);
  }

  deleteUsine(u: Usine): void {
    Swal.fire({
      title: `Désactiver ${u.nomUsine}?`,
      
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler',
      reverseButtons: true
    }).then(result => {
      if (result.isConfirmed) {
        this.usineService.softDelete(u.id).subscribe({
          next: () => {
            Swal.fire('Désactivée!', 'L\'usine a été désactivée.', 'success');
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
