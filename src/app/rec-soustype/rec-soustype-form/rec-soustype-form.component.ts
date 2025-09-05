import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import Swal from 'sweetalert2';
import { RecSousType, RecSousTypeService } from '../../services/rec-soustype.service';
import { TypeReclamation, TypeReclamationService } from '../../services/type-reclamation.service';
import { SousType, SousTypeService } from '../../services/sous-type.service';
import { forkJoin, of, Observable } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Component({
  selector: 'app-rec-soustype-form',
  templateUrl: './rec-soustype-form.component.html',
  styleUrls: ['./rec-soustype-form.component.scss']
})
export class RecSousTypeFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;

  sousTypes: SousType[] = [];
  typeReclamations: TypeReclamation[] = [];

  constructor(
    private fb: FormBuilder,
    private recService: RecSousTypeService,
    private sousTypeService: SousTypeService,
    private typeRecService: TypeReclamationService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      fkSousType: [null, Validators.required],
      fkTypeReclamation: [null, Validators.required],
      isActif: [true]
    });

    this.id = this.route.snapshot.paramMap.get('id') || '';
    this.isEdit = !!this.id;

    if (this.isEdit) {
      this.loading = true;
      forkJoin({
        sous: this.sousTypeService.getAll().pipe(catchError(() => of([]))),
        typeRec: this.typeRecService.getAll().pipe(catchError(() => of([]))),
        rec: this.recService.getById(this.id).pipe(catchError(() => of(null as RecSousType)))
      }).subscribe(({ sous, typeRec, rec }) => {
        this.sousTypes = sous;
        this.typeReclamations = typeRec;
        if (rec) {
          this.form.patchValue({
            fkSousType: rec.fkSousType,
            fkTypeReclamation: rec.fkTypeReclamation,
            isActif: rec.isActif
          });
        }
        this.loading = false;
      });
    } else {
      this.sousTypeService.getAll().subscribe({ next: s => this.sousTypes = s });
      this.typeRecService.getAll().subscribe({ next: t => this.typeReclamations = t });
    }
  }

  submit(): void {
    if (this.form.invalid) return;
    this.loading = true;

    const payload: RecSousType = {
      id: this.id || undefined,
      fkSousType: this.form.value.fkSousType,
      fkTypeReclamation: this.form.value.fkTypeReclamation,
      isActif: this.form.value.isActif
    };

    const obs: Observable<any> = this.isEdit
      ? this.recService.update(this.id, payload)
      : this.recService.create(payload);

    obs.subscribe({
      next: () => {
        Swal.fire({
          icon: 'success',
          title: this.isEdit ? 'Sous-type modifié' : 'Sous-type ajouté',
          timer: 2000,
          showConfirmButton: false
        });
        this.router.navigate(['/rec-soustypes']);
      },
      error: err => {
        console.error(err);
        Swal.fire({
          icon: 'error',
          title: 'Erreur lors de l\'opération',
          text: err?.message || ''
        });
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/rec-soustypes']);
  }
}
