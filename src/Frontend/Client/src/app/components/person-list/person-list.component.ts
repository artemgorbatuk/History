import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { PersonService } from '../../services/person.service';
import { PersonDisplayListModel } from '../../models/person.model';
import { IllustrationService } from '../../services/illustration.service';

@Component({
    selector: 'app-person-list',
    imports: [CommonModule, RouterLink],
    templateUrl: './person-list.component.html',
    styleUrls: ['./person-list.component.css']
})
export class PersonListComponent implements OnInit {
  persons: PersonDisplayListModel[] = [];
  totalCount: number = 0;
  loading: boolean = true;
  error: string | null = null;
  imageErrors: Set<number> = new Set();

  constructor(
    private personService: PersonService,
    private illustrationService: IllustrationService
  ) { }

  ngOnInit(): void {
    this.loadPersons();
    this.illustrationService.createIllustrationStyles();
  }

  loadPersons(): void {
    this.loading = true;
    this.error = null;
    
    this.personService.getDisplayListPage().subscribe({
      next: (response) => {
        this.persons = response.persons;
        this.totalCount = response.totalCount;
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Не удалось загрузить список персон';
        this.loading = false;
        console.error('Error loading persons:', error);
      }
    });
  }

  onImageError(event: any, personId: number): void {
    console.log('Image load error for person', personId, event);
    this.imageErrors.add(personId);
  }

  onImageLoad(event: any, personId: number): void {
    console.log('Image loaded successfully for person', personId);
    this.imageErrors.delete(personId);
  }

  hasImageError(personId: number): boolean {
    return this.imageErrors.has(personId);
  }

  onCardHover(): void {
    // Звуковые эффекты удалены
  }

  onCardClick(): void {
    // Звуковые эффекты удалены
  }

  getAuthorIllustration(authorName: string): string {
    return this.illustrationService.getIllustration(authorName);
  }
}
