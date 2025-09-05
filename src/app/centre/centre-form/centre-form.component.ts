import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Centre, CentreService } from '../../services/centre.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-centre-form',
  templateUrl: './centre-form.component.html',
  styleUrls: ['./centre-form.component.scss']
})
export class CentreFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;

  constructor(
    private fb: FormBuilder,
    private centreService: CentreService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      label: ['', Validators.required],
      code: ['', Validators.required],
      isActif: [true]
    });

    this.id = this.route.snapshot.paramMap.get('id') || '';
    this.isEdit = !!this.id;

    if (this.isEdit) {
      this.loading = true;
      this.centreService.getById(this.id).subscribe({
        next: (c) => {
          this.form.patchValue({ label: c.label, code: c.code, isActif: c.isActif });
          this.loading = false;
        },
        error: (err) => {
          console.error(err);
          Swal.fire('Erreur!', 'Erreur lors du chargement du centre.', 'error');
          this.loading = false;
        }
      });
    }
  }

  submit(): void {
    if (this.form.invalid) return;
    this.loading = true;

    const raw = this.form.value;
    const payload: Centre = { id: this.id || undefined, label: raw.label, code: raw.code, isActif: raw.isActif };

    if (this.isEdit) {
      this.centreService.update(this.id, payload).subscribe({
        next: () => {
          Swal.fire({ icon: 'success', title: 'Centre modifié!', showConfirmButton: false, timer: 1500 });
          this.router.navigate(['/centres']);
        },
        error: (err) => {
          console.error(err);
          Swal.fire('Erreur!', 'Impossible de modifier le centre.', 'error');
          this.loading = false;
        }
      });
    } else {
      this.centreService.create(payload).subscribe({
        next: () => {
          Swal.fire({ icon: 'success', title: 'Centre ajouté!', showConfirmButton: false, timer: 1500 });
          this.router.navigate(['/centres']);
        },
        error: (err) => {
          console.error(err);
          Swal.fire('Erreur!', 'Impossible d\'ajouter le centre.', 'error');
          this.loading = false;
        }
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/centres']);
  }
}
