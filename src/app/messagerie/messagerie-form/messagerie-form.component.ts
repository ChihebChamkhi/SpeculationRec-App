import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Messagerie, MessagerieService } from '../../services/messagerie.service';
import { Utilisateur, UtilisateurService } from '../../services/utilisateur.service';
import { Speculation, SpeculationService } from '../../services/speculation.service';
import { forkJoin, of, Observable } from 'rxjs';
import { catchError } from 'rxjs/operators';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-messagerie-form',
  templateUrl: './messagerie-form.component.html',
  styleUrls: ['./messagerie-form.component.scss']
})
export class MessagerieFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;

  utilisateurs: Utilisateur[] = [];
  speculations: Speculation[] = [];

  constructor(
    private fb: FormBuilder,
    private messagerieService: MessagerieService,
    private utilisateurService: UtilisateurService,
    private speculationService: SpeculationService,
    private router: Router,
    private route: ActivatedRoute,
    private snack: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      fkUtilisateur: [null, Validators.required],
      fkSpeculation: [null, Validators.required],
      isActif: [true]
    });

    this.id = this.route.snapshot.paramMap.get('id') || '';
    this.isEdit = !!this.id;

    forkJoin({
      utilisateurs: this.utilisateurService.getAll().pipe(catchError(() => of([]))),
      speculations: this.speculationService.getAll().pipe(catchError(() => of([])))
    }).subscribe(({ utilisateurs, speculations }) => {
      this.utilisateurs = utilisateurs;
      this.speculations = speculations;

      if (this.isEdit) {
        this.loading = true;
        this.messagerieService.getById(this.id).subscribe({
          next: m => {
            this.form.patchValue({
              fkUtilisateur: m.fkUtilisateur,
              fkSpeculation: m.fkSpeculation,
              isActif: m.isActif
            });
            this.loading = false;
          },
          error: err => {
            console.error(err);
            Swal.fire('Erreur', 'Erreur lors du chargement', 'error');
            this.loading = false;
          }
        });
      }
    });
  }

  submit(): void {
    if (this.form.invalid) return;
    this.loading = true;

    const payload: Messagerie = { id: this.id || undefined, ...this.form.value };
    const request: Observable<any> = this.isEdit
      ? this.messagerieService.update(this.id, payload)
      : this.messagerieService.create(payload);

    request.subscribe({
      next: () => {
        Swal.fire({
          icon: 'success',
          title: this.isEdit ? 'Messagerie modifiée' : 'Messagerie ajoutée',
          timer: 2000,
          showConfirmButton: false
        }).then(() => this.router.navigate(['/messageries']));
      },
      error: err => {
        console.error(err);
        Swal.fire('Erreur', 'Erreur lors de l\'opération', 'error');
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/messageries']);
  }
}
