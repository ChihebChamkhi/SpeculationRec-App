import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import Swal from 'sweetalert2';
import { CentreSpeculation, CentreSpeculationService } from '../../services/centre-speculation.service';
import { Centre, CentreService } from '../../services/centre.service';
import { Speculation, SpeculationService } from '../../services/speculation.service';
import { forkJoin, of, Observable } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Component({
  selector: 'app-centre-speculation-form',
  templateUrl: './centre-speculation-form.component.html',
  styleUrls: ['./centre-speculation-form.component.scss']
})
export class CentreSpeculationFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;

  centres: Centre[] = [];
  speculations: Speculation[] = [];

  constructor(
    private fb: FormBuilder,
    private service: CentreSpeculationService,
    private centreService: CentreService,
    private speculationService: SpeculationService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      activation: ['', Validators.required],
      fkCentre: [null, Validators.required],
      fkSpeculation: [null, Validators.required],
      isActif: [true]
    });

    this.id = this.route.snapshot.paramMap.get('id') || '';
    this.isEdit = !!this.id;

    if (this.isEdit) {
      this.loading = true;
      forkJoin({
        centres: this.centreService.getAll().pipe(catchError(err => { console.error(err); return of([]); })),
        speculations: this.speculationService.getAll().pipe(catchError(err => { console.error(err); return of([]); })),
        entity: this.service.getById(this.id).pipe(catchError(err => { console.error(err); return of(null as unknown as CentreSpeculation); }))
      }).subscribe(({ centres, speculations, entity }) => {
        this.centres = centres;
        this.speculations = speculations;
        if (entity) {
          this.form.patchValue({
            activation: entity.activation,
            fkCentre: entity.fkCentre,
            fkSpeculation: entity.fkSpeculation,
            isActif: entity.isActif
          });
        }
        this.loading = false;
      });
    } else {
      forkJoin({
        centres: this.centreService.getAll().pipe(catchError(err => { console.error(err); return of([]); })),
        speculations: this.speculationService.getAll().pipe(catchError(err => { console.error(err); return of([]); }))
      }).subscribe(({ centres, speculations }) => {
        this.centres = centres;
        this.speculations = speculations;
      });
    }
  }

  submit(): void {
    if (this.form.invalid) return;
    this.loading = true;

    const raw = this.form.value;
    const payload: CentreSpeculation = {
      id: this.id || undefined,
      activation: raw.activation,
      fkCentre: raw.fkCentre,
      fkSpeculation: raw.fkSpeculation,
      isActif: raw.isActif
    };

    const obs: Observable<any> = this.isEdit
      ? this.service.update(this.id, payload)
      : this.service.create(payload);

    obs.subscribe({
      next: () => {
        Swal.fire({
          icon: 'success',
          title: this.isEdit ? 'CentreSpeculation modifié' : 'CentreSpeculation ajouté',
          timer: 2000,
          showConfirmButton: false
        });
        this.router.navigate(['/centre-speculations']);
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
    this.router.navigate(['/centre-speculations']);
  }
}
