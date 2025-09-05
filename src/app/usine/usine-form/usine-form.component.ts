import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Usine, UsineService } from '../../services/usine.service';
import { UtilisateurService, Utilisateur } from '../../services/utilisateur.service';
import { forkJoin, of, Observable } from 'rxjs';
import { catchError } from 'rxjs/operators';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-usine-form',
  templateUrl: './usine-form.component.html',
  styleUrls: ['./usine-form.component.scss']
})
export class UsineFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;

  utilisateurs: Utilisateur[] = [];

  constructor(
    private fb: FormBuilder,
    private usineService: UsineService,
    private utilisateurService: UtilisateurService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      nomUsine: ['', Validators.required],
      fkUtilisateur: [null, Validators.required],
      isActif: [true]
    });

    this.id = this.route.snapshot.paramMap.get('id') || '';
    this.isEdit = !!this.id;

    if (this.isEdit) {
      this.loading = true;
      forkJoin({
        users: this.utilisateurService.getAll().pipe(catchError(() => of([]))),
        usine: this.usineService.getById(this.id).pipe(catchError(() => of(null as Usine)))
      }).subscribe(({ users, usine }) => {
        this.utilisateurs = users;
        if (usine) {
          this.form.patchValue({
            nomUsine: usine.nomUsine,
            fkUtilisateur: usine.fkUtilisateur,
            isActif: usine.isActif
          });
        }
        this.loading = false;
      });
    } else {
      this.utilisateurService.getAll().subscribe({ next: u => this.utilisateurs = u });
    }
  }

  submit(): void {
    if (this.form.invalid) return;
    this.loading = true;

    const payload: Usine = {
      id: this.id || undefined,
      nomUsine: this.form.value.nomUsine,
      fkUtilisateur: this.form.value.fkUtilisateur,
      isActif: this.form.value.isActif
    };

    const obs: Observable<any> = this.isEdit
      ? this.usineService.update(this.id, payload)
      : this.usineService.create(payload);

    obs.subscribe({
      next: () => {
        Swal.fire({
          icon: 'success',
          title: this.isEdit ? 'Usine modifiée!' : 'Usine ajoutée!',
          showConfirmButton: false,
          timer: 1500
        });
        this.router.navigate(['/usines']);
      },
      error: err => {
        console.error(err);
        Swal.fire('Erreur!', 'Impossible d\'enregistrer l\'usine.', 'error');
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/usines']);
  }
}
