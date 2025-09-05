import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service'; 

declare const $: any;

declare interface RouteInfo {
  path: string;
  title: string;
  icon: string;
  class: string;
  roles?: string[]; 
}

export const ROUTES: RouteInfo[] = [
  { path: 'dashboard', title: 'Dashboard', icon: 'dashboard', class: '', roles: ['Admin'] },
  { path: 'user-profile', title: 'Profile', icon: 'person', class: '', roles: ['Admin','DirecteurCentre','DirecteurUsine'] },
  { path: 'utilisateurs', title: 'Utilisateurs', icon: 'people', class: '', roles: ['Admin'] },
  { path: 'articles', title: 'Articles', icon: 'content_paste', class: '', roles: ['Admin','DirecteurUsine','DirecteurCentre'] },
  { path: 'speculations', title: 'Spéculations', icon: 'analytics', class: '', roles: ['Admin','DirecteurCentre'] },
  { path: 'centres', title: 'Centres', icon: 'apartment', class: '', roles: ['Admin','DirecteurCentre'] },
  { path: 'centre-speculations', title: 'Centre-Spéculations', icon: 'assignment', class: '', roles: ['Admin','DirecteurCentre'] },
  { path: 'type-reclamations', title: 'Type-Reclamations', icon: 'assignment', class: '', roles: ['Admin','DirecteurUsine','DirecteurCentre'] },
  { path: 'sous-types', title: 'SousTypes', icon: 'category', class: '', roles: ['Admin','DirecteurUsine','DirecteurCentre'] },
  { path: 'rec-soustypes', title: 'Rec Sous-types', icon: 'content_paste', class: '', roles: ['Admin','DirecteurUsine','DirecteurCentre'] },
  { path: 'usines', title: 'Usines', icon: 'factory', class: '', roles: ['Admin','DirecteurUsine'] },
  { path: 'fiche-reclamations', title: 'Fiches Reclamation', icon: 'description', class: '', roles: ['Admin','DirecteurUsine','DirecteurCentre'] },
  { path: 'messageries', title: 'Messageries', icon: 'email', class: '', roles: ['Admin'] },
  { path: 'notifications', title: 'Notifications', icon: 'notifications', class: '', roles: ['Admin','DirecteurUsine','DirecteurCentre'] },
];

@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css']
})
export class SidebarComponent implements OnInit {
  menuItems: RouteInfo[];

  constructor(public authService: AuthService) { }

  ngOnInit() {
    const role = this.authService.getRole();
    this.menuItems = ROUTES.filter(menuItem => !menuItem.roles || menuItem.roles.includes(role));
  }

  isMobileMenu() {
    return $(window).width() <= 991;
  }
}
