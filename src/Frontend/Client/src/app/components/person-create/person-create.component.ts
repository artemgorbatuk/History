import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { PersonService } from '../../services/person.service';
import { PersonCreateRequest } from '../../models/person.model';

@Component({
    selector: 'app-person-create',
    imports: [CommonModule, FormsModule, RouterLink],
    templateUrl: './person-create.component.html',
    styleUrls: ['./person-create.component.css']
})
export class PersonCreateComponent implements OnInit {
  person: PersonCreateRequest = {
    name: '',
    birthDate: '',
    deathDate: '',
    birthPlace: '',
    biography: '',
    photoUrl: ''
  };
  
  loading: boolean = false;
  error: string | null = null;

  constructor(
    private personService: PersonService,
    private router: Router
  ) { }

  ngOnInit(): void {
    // Можно загрузить данные формы из API, если нужно
  }

  onSubmit(): void {
    if (!this.person.name.trim()) {
      this.error = 'Имя обязательно для заполнения';
      return;
    }

    this.loading = true;
    this.error = null;

    // Очищаем пустые строки
    const request: PersonCreateRequest = {
      name: this.person.name.trim(),
      birthDate: this.person.birthDate || undefined,
      deathDate: this.person.deathDate || undefined,
      birthPlace: this.person.birthPlace?.trim() || undefined,
      biography: this.person.biography?.trim() || undefined,
      photoUrl: this.person.photoUrl?.trim() || undefined
    };

    this.personService.createPerson(request).subscribe({
      next: (response) => {
        this.loading = false;
        this.router.navigate(['/persons', response.id]);
      },
      error: (error) => {
        this.error = 'Не удалось создать персону';
        this.loading = false;
        console.error('Error creating person:', error);
      }
    });
  }
}
