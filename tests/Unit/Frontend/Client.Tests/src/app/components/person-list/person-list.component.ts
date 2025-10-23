import { Component, OnInit } from '@angular/core';
import { PersonService } from '../../services/person.service';

@Component({
  selector: 'app-person-list',
  templateUrl: './person-list.component.html',
  styleUrls: ['./person-list.component.css']
})
export class PersonListComponent implements OnInit {
  persons: any[] = [];
  isLoading = false;
  error: string | null = null;

  constructor(private personService: PersonService) { }

  ngOnInit(): void {
    this.loadPersons();
  }

  loadPersons(): void {
    this.isLoading = true;
    this.error = null;
    
    this.personService.getDisplayListPage().subscribe({
      next: (response) => {
        this.persons = response.persons || [];
        this.isLoading = false;
      },
      error: (error) => {
        this.error = 'Ошибка загрузки данных';
        this.isLoading = false;
      }
    });
  }

  refresh(): void {
    this.loadPersons();
  }

  navigateToCreate(): void {
    // Navigation logic
  }

  navigateToInfo(id: number): void {
    // Navigation logic
  }

  navigateToUpdate(id: number): void {
    // Navigation logic
  }

  navigateToDelete(id: number): void {
    // Navigation logic
  }
}
