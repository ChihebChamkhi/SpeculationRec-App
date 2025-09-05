import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FicheReclamation, FicheReclamationService } from '../../services/fiche-reclamation.service';
import { CentreSpeculation, CentreSpeculationService } from '../../services/centre-speculation.service';
import { RecSousType, RecSousTypeService } from '../../services/rec-soustype.service';
import { Usine, UsineService } from '../../services/usine.service';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import Swal from 'sweetalert2';
@Component({
  selector: 'app-fiche-reclamation-form',
  templateUrl: './fiche-reclamation-form.component.html',
  styleUrls: ['./fiche-reclamation-form.component.scss']
})
export class FicheReclamationFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;

  centres: CentreSpeculation[] = [];
  recSousTypes: RecSousType[] = [];
  usines: Usine[] = [];

  constructor(
    private fb: FormBuilder,
    private ficheService: FicheReclamationService,
    private centreService: CentreSpeculationService,
    private recSousTypeService: RecSousTypeService,
    private usineService: UsineService,
    private router: Router,
    private route: ActivatedRoute,
    private snack: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      isActif: [true],
      lot: [0, Validators.required],
      quantite: [0, Validators.required],
      description: ['', Validators.required],
      dateReclamation: [null, Validators.required],
      dateCloture: [null],
      dateReponseReclamat: [null],
      dateReponseCommen: [null],
      consultReponse: [''],
      dateConsultationReponse: [null],
      commentaireAudit: [''],
      reponseReclamation: [''],
      dateReception: [null],
      numeroCamion: [0],
      numeroBatiment: [0],
      respsaisie: [''],
      fkCentreSpeculation: [null, Validators.required],
      fkRec_soustype: [null, Validators.required],
      fkUsine: [null, Validators.required]
    });

    this.id = this.route.snapshot.paramMap.get('id') || '';
    this.isEdit = !!this.id;

    // Load all dropdowns first
    forkJoin({
      centres: this.centreService.getAll().pipe(catchError(() => of([]))),
      recSousTypes: this.recSousTypeService.getAll().pipe(catchError(() => of([]))),
      usines: this.usineService.getAll().pipe(catchError(() => of([])))
    }).subscribe(({ centres, recSousTypes, usines }) => {
      this.centres = centres;
      this.recSousTypes = recSousTypes;
      this.usines = usines;

      // Only after dropdowns are loaded, fetch the fiche in edit mode
      if (this.isEdit) {
        this.loading = true;
        this.ficheService.getById(this.id).subscribe(fiche => {
          if (fiche) this.form.patchValue(fiche);
          this.loading = false;
        });
      }
    });
  }

  submit(): void {
    if (this.form.invalid) return;
  
    this.loading = true;
    const payload: FicheReclamation = { ...this.form.value, id: this.id || undefined };
  
    if (this.isEdit) {
      this.ficheService.update(this.id, payload).subscribe({
        next: () => {
          Swal.fire('Succès', 'Fiche modifiée', 'success');
          this.router.navigate(['/fiche-reclamations']);
        },
        error: err => {
          console.error(err);
          Swal.fire('Erreur', 'Erreur lors de la modification', 'error');
          this.loading = false;
        }
      });
    } else {
      this.ficheService.create(payload).subscribe({
        next: () => {
          Swal.fire('Succès', 'Fiche ajoutée', 'success');
          this.router.navigate(['/fiche-reclamations']);
        },
        error: err => {
          console.error(err);
          Swal.fire('Erreur', 'Erreur lors de l\'ajout', 'error');
          this.loading = false;
        }
      });
    }
  }
  

  cancel(): void {
    this.router.navigate(['/fiche-reclamations']);
  }
}
