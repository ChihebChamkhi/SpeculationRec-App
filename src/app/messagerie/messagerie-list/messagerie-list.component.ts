import { Component, OnInit } from '@angular/core';
import { Messagerie, MessagerieService } from '../../services/messagerie.service';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-messagerie-list',
  templateUrl: './messagerie-list.component.html',
  styleUrls: ['./messagerie-list.component.scss']
})
export class MessagerieListComponent implements OnInit {
  messageries: Messagerie[] = [];
  loading = false;

  constructor(
    private messagerieService: MessagerieService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.messagerieService.getAll().subscribe({
      next: data => { this.messageries = data; this.loading = false; },
      error: err => { this.loading = false; console.error(err); }
    });
  }

  addMessagerie(): void {
    this.router.navigate(['/messagerie-form']);
  }

  editMessagerie(m: Messagerie): void {
    this.router.navigate(['/messagerie-form', m.id]);
  }

  deleteMessagerie(m: Messagerie): void {
    Swal.fire({
      title: `Désactiver cette Messagerie?`,
   
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler',
      reverseButtons: true
    }).then(result => {
      if (result.isConfirmed) {
        this.messagerieService.softDelete(m.id).subscribe({
          next: () => {
            Swal.fire('Désactivée!', 'L\'enregistrement a été désactivé.', 'success');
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
