import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import Swal from 'sweetalert2';
import { SousType, SousTypeService } from '../../services/sous-type.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-sous-type-form',
  templateUrl: './sous-type-form.component.html',
  styleUrls: ['./sous-type-form.component.scss']
})
export class SousTypeFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;

  constructor(
    private fb: FormBuilder,
    private service: SousTypeService,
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
      this.service.getById(this.id).subscribe({
        next: st => {
          this.form.patchValue({
            label: st.label,
            isActif: st.isActif
          });
          this.loading = false;
        },
        error: err => {
          console.error(err);
          Swal.fire({
            icon: 'error',
            title: 'Erreur lors du chargement',
            text: err?.message || ''
          });
          this.loading = false;
        }
      });
    }
  }

  submit(): void {
    if (this.form.invalid) return;
    this.loading = true;

    const payload: SousType = {
      id: this.id || undefined,
      label: this.form.value.label,
      isActif: this.form.value.isActif
    };

    const obs: Observable<any> = this.isEdit
      ? this.service.update(this.id, payload)
      : this.service.create(payload);

    obs.subscribe({
      next: () => {
        Swal.fire({
          icon: 'success',
          title: this.isEdit ? 'SousType modifié' : 'SousType ajouté',
          timer: 2000,
          showConfirmButton: false
        });
        this.router.navigate(['/sous-types']);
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
    this.router.navigate(['/sous-types']);
  }
}
