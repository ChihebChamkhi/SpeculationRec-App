import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Speculation, SpeculationService } from '../../services/speculation.service';
import { UtilisateurService, Utilisateur } from '../../services/utilisateur.service';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-speculation-form',
  templateUrl: './speculation-form.component.html',
  styleUrls: ['./speculation-form.component.scss']
})
export class SpeculationFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;

  utilisateurs: Utilisateur[] = [];

  constructor(
    private fb: FormBuilder,
    private speculationService: SpeculationService,
    private utilisateurService: UtilisateurService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      label: ['', Validators.required],
      code: ['', Validators.required],
      fkUtilisateur: [null, Validators.required],
      isActif: [true]
    });

    this.id = this.route.snapshot.paramMap.get('id') || '';
    this.isEdit = !!this.id;

    if (this.isEdit) {
      this.loading = true;
      forkJoin({
        users: this.utilisateurService.getAll().pipe(
          catchError(err => { console.error(err); return of([] as Utilisateur[]); })
        ),
        spec: this.speculationService.getById(this.id).pipe(
          catchError(err => { console.error(err); return of(null as unknown as Speculation); })
        )
      }).subscribe(({ users, spec }) => {
        this.utilisateurs = users;
        if (spec) {
          this.form.patchValue({
            label: spec.label,
            code: spec.code,
            fkUtilisateur: spec.fkUtilisateur,
            isActif: spec.isActif
          });
        }
        this.loading = false;
      });
    } else {
      this.utilisateurService.getAll().subscribe({
        next: users => this.utilisateurs = users,
        error: err => {
          console.error(err);
          Swal.fire('Erreur!', 'Erreur lors du chargement des utilisateurs.', 'error');
        }
      });
    }
  }

  submit(): void {
    if (this.form.invalid) return;

    this.loading = true;
    const raw = this.form.value;

    const payload: Speculation = {
      id: this.id || undefined,
      label: raw.label,
      code: raw.code,
      fkUtilisateur: raw.fkUtilisateur,
      isActif: raw.isActif,
      utilisateurNomPrenom: undefined
    };

    const request = this.isEdit
      ? this.speculationService.update(this.id, payload)
      : this.speculationService.create(payload);

    request.subscribe({
      next: () => {
        Swal.fire({
          icon: 'success',
          title: this.isEdit ? 'Spéculation modifiée!' : 'Spéculation ajoutée!',
          showConfirmButton: false,
          timer: 1500
        });
        this.router.navigate(['/speculations']);
      },
      error: err => {
        console.error(err);
        Swal.fire('Erreur!', 'Impossible d\'enregistrer la spéculation.', 'error');
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/speculations']);
  }
}
