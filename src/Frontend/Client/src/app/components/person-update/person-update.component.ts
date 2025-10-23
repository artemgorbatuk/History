import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { PersonService } from '../../services/person.service';
import { PersonUpdateRequest } from '../../models/person.model';

@Component({
    selector: 'app-person-update',
    imports: [CommonModule, FormsModule, RouterLink],
    templateUrl: './person-update.component.html',
    styleUrls: ['./person-update.component.css']
})
export class PersonUpdateComponent implements OnInit {
  person: PersonUpdateRequest | null = null;
  loading: boolean = true;
  saving: boolean = false;
  error: string | null = null;
  saveError: string | null = null;

  constructor(
    private personService: PersonService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadPerson(+id);
    } else {
      this.error = 'ID персоны не указан';
      this.loading = false;
    }
  }

  loadPerson(id: number): void {
    this.loading = true;
    this.error = null;
    
    this.personService.getDisplayUpdatePage(id).subscribe({
      next: (response) => {
        this.person = {
          id: response.id,
          name: response.name,
          birthDate: response.birthDate,
          deathDate: response.deathDate,
          birthPlace: response.birthPlace,
          biography: response.biography,
          photoUrl: response.photoUrl
        };
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Персона не найдена';
        this.loading = false;
        console.error('Error loading person:', error);
      }
    });
  }

  onSubmit(): void {
    if (!this.person || !this.person.name.trim()) {
      this.saveError = 'Имя обязательно для заполнения';
      return;
    }

    this.saving = true;
    this.saveError = null;

    // Очищаем пустые строки
    const request: PersonUpdateRequest = {
      id: this.person.id,
      name: this.person.name.trim(),
      birthDate: this.person.birthDate || undefined,
      deathDate: this.person.deathDate || undefined,
      birthPlace: this.person.birthPlace?.trim() || undefined,
      biography: this.person.biography?.trim() || undefined,
      photoUrl: this.person.photoUrl?.trim() || undefined
    };

    this.personService.updatePerson(this.person.id, request).subscribe({
      next: (response) => {
        this.saving = false;
        this.router.navigate(['/persons', response.id]);
      },
      error: (error) => {
        this.saveError = 'Не удалось сохранить изменения';
        this.saving = false;
        console.error('Error updating person:', error);
      }
    });
  }
}
