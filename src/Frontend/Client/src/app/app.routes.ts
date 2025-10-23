import { Routes } from '@angular/router';
import { PersonListComponent } from './components/person-list/person-list.component';
import { PersonInfoComponent } from './components/person-info/person-info.component';
import { PersonCreateComponent } from './components/person-create/person-create.component';
import { PersonUpdateComponent } from './components/person-update/person-update.component';

export const routes: Routes = [
  { path: '', redirectTo: '/persons', pathMatch: 'full' },
  { path: 'persons', component: PersonListComponent },
  { path: 'persons/create', component: PersonCreateComponent },
  { path: 'persons/:id', component: PersonInfoComponent },
  { path: 'persons/:id/update', component: PersonUpdateComponent },
  { path: '**', redirectTo: '/persons' }
];
