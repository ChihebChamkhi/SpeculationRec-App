import { Routes } from '@angular/router';
import { DashboardComponent } from '../../dashboard/dashboard.component';
import { UserProfileComponent } from '../../user-profile/user-profile.component';

import { NotificationsComponent } from '../../notifications/notifications.component';

import { UtilisateurListComponent } from '../../utilisateur/utilisateur-list/utilisateur-list.component';
import { UtilisateurFormComponent } from '../../utilisateur/utilisateur-form/utilisateur-form.component';
import { ArticleListComponent } from 'app/article/article-list/article-list.component';
import { ArticleFormComponent } from 'app/article/article-form/article-form.component';
import { SpeculationListComponent } from '../../speculation/speculation-list/speculation-list.component';
import { SpeculationFormComponent } from '../../speculation/speculation-form/speculation-form.component';
import { CentreListComponent } from '../../centre/centre-list/centre-list.component';
import { CentreFormComponent } from '../../centre/centre-form/centre-form.component';
import { CentreSpeculationListComponent } from '../../centre-speculation/centre-speculation-list/centre-speculation-list.component';
import { CentreSpeculationFormComponent } from '../../centre-speculation/centre-speculation-form/centre-speculation-form.component';
import { TypeReclamationListComponent } from '../../type-reclamation/type-reclamation-list/type-reclamation-list.component';
import { TypeReclamationFormComponent } from '../../type-reclamation/type-reclamation-form/type-reclamation-form.component';
import { SousTypeListComponent } from '../../sous-type/sous-type-list/sous-type-list.component';
import { SousTypeFormComponent } from '../../sous-type/sous-type-form/sous-type-form.component';
import { RecSousTypeFormComponent } from '../../rec-soustype/rec-soustype-form/rec-soustype-form.component';
import { RecSousTypeListComponent } from '../../rec-soustype/rec-soustype-list/rec-soustype-list.component';
import { UsineListComponent } from '../../usine/usine-list/usine-list.component';
import { UsineFormComponent } from '../../usine/usine-form/usine-form.component';
import { FicheReclamationListComponent } from '../../fiche-reclamation/fiche-reclamation-list/fiche-reclamation-list.component';
import { FicheReclamationFormComponent } from '../../fiche-reclamation/fiche-reclamation-form/fiche-reclamation-form.component';
import { MessagerieListComponent } from '../../messagerie/messagerie-list/messagerie-list.component';
import { MessagerieFormComponent } from '../../messagerie/messagerie-form/messagerie-form.component';






export const AdminLayoutRoutes: Routes = [
  { path: 'dashboard', component: DashboardComponent },
  { path: 'user-profile', component: UserProfileComponent },

  { path: 'notifications', component: NotificationsComponent },
  
 
{ path: 'utilisateurs', component: UtilisateurListComponent },
{ path: 'utilisateur-form', component: UtilisateurFormComponent }, // Add
{ path: 'utilisateur-form/:id', component: UtilisateurFormComponent }, // Edit

{ path: 'articles', component: ArticleListComponent },
{ path: 'article-form', component: ArticleFormComponent },
{ path: 'article-form/:id', component: ArticleFormComponent },

{ path: 'speculations', component: SpeculationListComponent },
{ path: 'speculation-form', component: SpeculationFormComponent },
{ path: 'speculation-form/:id', component: SpeculationFormComponent },

 { path: 'centres', component: CentreListComponent },
 { path: 'centre-form', component: CentreFormComponent },  
 { path: 'centre-form/:id', component: CentreFormComponent },

 { path: 'centre-speculations', component: CentreSpeculationListComponent },
 { path: 'centre-speculation-form', component: CentreSpeculationFormComponent },
 { path: 'centre-speculation-form/:id', component: CentreSpeculationFormComponent },


 { path: 'type-reclamations', component: TypeReclamationListComponent },
 { path: 'type-reclamation-form', component: TypeReclamationFormComponent },
 { path: 'type-reclamation-form/:id', component: TypeReclamationFormComponent },
 
 { path: 'sous-types', component: SousTypeListComponent },
 { path: 'sous-type-form', component: SousTypeFormComponent },
 { path: 'sous-type-form/:id', component: SousTypeFormComponent },



 { path: 'rec-soustypes', component: RecSousTypeListComponent },
 { path: 'rec-soustype-form', component: RecSousTypeFormComponent },
 { path: 'rec-soustype-form/:id', component: RecSousTypeFormComponent },

 { path: 'usines', component: UsineListComponent },
 { path: 'usine-form', component: UsineFormComponent },
 { path: 'usine-form/:id', component: UsineFormComponent },


 { path: 'fiche-reclamations', component: FicheReclamationListComponent },
 { path: 'fiche-reclamation-form', component: FicheReclamationFormComponent },
 { path: 'fiche-reclamation-form/:Id', component: FicheReclamationFormComponent },
 
{ path: 'messageries', component: MessagerieListComponent },
{ path: 'messagerie-form', component: MessagerieFormComponent },
{ path: 'messagerie-form/:id', component: MessagerieFormComponent }, 

  
];
