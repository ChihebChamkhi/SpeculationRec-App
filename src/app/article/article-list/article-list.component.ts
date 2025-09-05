import { Component, OnInit } from '@angular/core';
import { Article, ArticleService } from '../../services/article.service';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-article-list',
  templateUrl: './article-list.component.html',
  styleUrls: ['./article-list.component.scss']
})
export class ArticleListComponent implements OnInit {
  articles: Article[] = [];
  loading = false;

  constructor(
    private articleService: ArticleService,
    private router: Router,
    private snack: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.articleService.getAll().subscribe({
      next: data => { this.articles = data; this.loading = false; },
      error: err => { this.loading = false; console.error(err); }
    });
  }

  addArticle(): void {
    this.router.navigate(['/article-form']);
  }

  editArticle(a: Article): void {
    this.router.navigate(['/article-form', a.id]);
  }

  deleteArticle(a: Article): void {
    Swal.fire({
      title: `Désactiver ${a.label}?`,
     
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, désactiver',
      cancelButtonText: 'Annuler',
      reverseButtons: true
    }).then((result) => {
      if (result.isConfirmed) {
        this.articleService.softDelete(a.id).subscribe({
          next: () => {
            Swal.fire('Désactivé!', 'L\'article a été désactivé.', 'success');
            this.fetch();
          },
          error: err => {
            Swal.fire('Erreur!', 'La suppression a échoué.', 'error');
            console.error(err);
          }
        });
      }
    });
  }
}
