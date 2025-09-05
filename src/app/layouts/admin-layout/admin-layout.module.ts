import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { AdminLayoutRoutes } from './admin-layout.routing';
import { DashboardComponent } from '../../dashboard/dashboard.component';
import { UserProfileComponent } from '../../user-profile/user-profile.component';
import { TableListComponent } from '../../table-list/table-list.component';
import { TypographyComponent } from '../../typography/typography.component';
import { IconsComponent } from '../../icons/icons.component';
import { MapsComponent } from '../../maps/maps.component';
import { NotificationsComponent } from '../../notifications/notifications.component';
import { UpgradeComponent } from '../../upgrade/upgrade.component';
import {MatButtonModule} from '@angular/material/button';
import {MatInputModule} from '@angular/material/input';
import {MatRippleModule} from '@angular/material/core';
import {MatFormFieldModule} from '@angular/material/form-field';
import {MatTooltipModule} from '@angular/material/tooltip';
import {MatSelectModule} from '@angular/material/select';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { UtilisateurListComponent } from '../../utilisateur/utilisateur-list/utilisateur-list.component';
import { UtilisateurFormComponent } from '../../utilisateur/utilisateur-form/utilisateur-form.component';
import { ArticleListComponent } from '../../article/article-list/article-list.component';
import { ArticleFormComponent } from '../../article/article-form/article-form.component';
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
import { SplitCamelCasePipe } from '../../split-camel-case.pipe';
@NgModule({
  imports: [
    CommonModule,
    RouterModule.forChild(AdminLayoutRoutes),
    FormsModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatRippleModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatTooltipModule,
    MatSnackBarModule, 
    MatSlideToggleModule,
    MatIconModule,
    MatDatepickerModule,
    MatNativeDateModule,

    
  ],
  declarations: [
    DashboardComponent,
    UserProfileComponent,
    TableListComponent,
    TypographyComponent,
    IconsComponent,
    MapsComponent,
    NotificationsComponent,
    UpgradeComponent,
    UtilisateurListComponent,
    UtilisateurFormComponent,
    ArticleListComponent,
    ArticleFormComponent,
    SpeculationListComponent,
    SpeculationFormComponent,
    CentreListComponent,
    CentreFormComponent,
    CentreSpeculationListComponent,
    CentreSpeculationFormComponent,
    TypeReclamationListComponent,
    TypeReclamationFormComponent,
    SousTypeListComponent,
    SousTypeFormComponent,
    RecSousTypeFormComponent,
    RecSousTypeListComponent,
    UsineListComponent,
    UsineFormComponent,
    FicheReclamationListComponent,
    FicheReclamationFormComponent,
    MessagerieListComponent,
    MessagerieFormComponent,
    SplitCamelCasePipe

  
  ]
})

export class AdminLayoutModule {}
