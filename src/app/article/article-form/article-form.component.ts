import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Article, ArticleService } from '../../services/article.service';
import { Speculation, SpeculationService } from '../../services/speculation.service';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import Swal from 'sweetalert2';


@Component({
  selector: 'app-article-form',
  templateUrl: './article-form.component.html',
  styleUrls: ['./article-form.component.scss']
})
export class ArticleFormComponent implements OnInit {
  form: FormGroup;
  loading = false;
  isEdit = false;
  id: string;

  speculations: Speculation[] = [];

  constructor(
    private fb: FormBuilder,
    private articleService: ArticleService,
    private speculationService: SpeculationService,
    private router: Router,
    private route: ActivatedRoute,
    private snack: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      label: ['', Validators.required],
      fkSpeculation: [null, Validators.required],
      isActif: [true]
    });

    this.id = this.route.snapshot.paramMap.get('id') || '';
    this.isEdit = !!this.id;

    if (this.isEdit) {
      // Load speculations and article together so the select has options before patching value
      this.loading = true;
      forkJoin({
        specs: this.speculationService.getAll().pipe(
          catchError(err => {
            console.error('Failed to load speculations', err);
            this.snack.open('Erreur lors du chargement des spéculations', 'Fermer', { duration: 3000 });
            return of([] as Speculation[]);
          })
        ),
        article: this.articleService.getById(this.id).pipe(
          catchError(err => {
            console.error('Failed to load article', err);
            Swal.fire('Erreur!', 'Erreur lors du chargement article.', 'error');
            return of(null as unknown as Article);
          })
        )
      }).subscribe(({ specs, article }) => {
        this.speculations = specs || [];
        if (article) {
          // Make sure property names match your API (camelCase expected: fkSpeculation)
          this.form.patchValue({
            label: (article as any).label,
            fkSpeculation: (article as any).fkSpeculation ?? (article as any).FKSpeculation, // safeguard if API returns PascalCase
            isActif: (article as any).isActif
          });
        }
        this.loading = false;
      });
    } else {
      // Add mode: only need speculations
      this.speculationService.getAll().subscribe({
        next: (data) => { this.speculations = data; },
        error: (err) => {
          console.error(err);
          Swal.fire('Erreur!', 'Impossible de modifier les speculations.', 'error');
        }
      });
    }
  }





  submit(): void {
    if (this.form.invalid) return;
  
    this.loading = true;
    const raw = this.form.value;
  
    const payload: Article = {
      id: this.id || undefined,
      label: raw.label,
      fkSpeculation: raw.fkSpeculation,
      isActif: raw.isActif,
    };
  
    if (this.isEdit) {
      
      this.articleService.update(this.id, payload as any).subscribe({
        next: () => {
          Swal.fire({
            icon: 'success',
            title: 'Article modifié!',
            showConfirmButton: false,
            timer: 1500
          });
          this.router.navigate(['/articles']);
        },
        error: (err) => {
          Swal.fire({
            icon: 'error',
            title: 'Erreur!',
            text: 'Impossible de modifier l\'article.'
          });
          console.error(err);
          this.loading = false;
        }
      });
    } else {
    
      this.articleService.create(payload).subscribe({
        next: () => {
          Swal.fire({
            icon: 'success',
            title: 'Article ajouté!',
            showConfirmButton: false,
            timer: 1500
          });
          this.router.navigate(['/articles']);
        },
        error: (err) => {
          Swal.fire({
            icon: 'error',
            title: 'Erreur!',
            text: 'Impossible d\'ajouter l\'article.'
          });
          console.error(err);
          this.loading = false;
        }
      });
    }
  }
  





  cancel(): void {
    this.router.navigate(['/articles']);
  }
}
