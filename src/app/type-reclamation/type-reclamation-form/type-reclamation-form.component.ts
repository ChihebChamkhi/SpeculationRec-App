import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import Swal from 'sweetalert2';
import { TypeReclamation, TypeReclamationService } from '../../services/type-reclamation.service';
import { forkJoin, of, Observable } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Component({
  selector: 'app-type-reclamation-form',
  templateUrl: './type-reclamation-form.component.html',
  styleUrls: ['./type-reclamation-form.component.scss']
})
export class TypeReclamationFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;

  constructor(
    private fb: FormBuilder,
    private service: TypeReclamationService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      label: ['', Validators.required],
      isActif: [true]
    });

    this.id = this.route.snapshot.paramMap.get('id') || '';
    this.isEdit = !!this.id;

    if (this.isEdit) {
      this.loading = true;
      this.service.getById(this.id).pipe(
        catchError(err => { console.error(err); return of(null as unknown as TypeReclamation); })
      ).subscribe(entity => {
        if (entity) {
          this.form.patchValue({
            label: entity.label,
            isActif: entity.isActif
          });
        }
        this.loading = false;
      });
    }
  }

  submit(): void {
    if (this.form.invalid) return;
    this.loading = true;

    const raw = this.form.value;
    const payload: TypeReclamation = {
      id: this.id || undefined,
      label: raw.label,
      isActif: raw.isActif
    };

    const obs: Observable<any> = this.isEdit
      ? this.service.update(this.id, payload)
      : this.service.create(payload);

    obs.subscribe({
      next: () => {
        Swal.fire({
          icon: 'success',
          title: this.isEdit ? 'TypeReclamation modifié' : 'TypeReclamation ajouté',
          timer: 2000,
          showConfirmButton: false
        });
        this.router.navigate(['/type-reclamations']);
      },
      error: err => {
        console.error(err);
        Swal.fire({
          icon: 'error',
          title: 'Erreur lors de l\'opération',
          text: err?.message || '',
        });
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/type-reclamations']);
  }
}
