import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { PersonService } from '../../services/person.service';
import { PersonDisplayInfoResponse } from '../../models/person.model';

@Component({
    selector: 'app-person-info',
    imports: [CommonModule, RouterLink],
    templateUrl: './person-info.component.html',
    styleUrls: ['./person-info.component.css']
})
export class PersonInfoComponent implements OnInit {
  person: PersonDisplayInfoResponse | null = null;
  loading: boolean = true;
  error: string | null = null;
  imageError: boolean = false;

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
    this.imageError = false; // Сбрасываем ошибку изображения
    
    this.personService.getDisplayInfoPage(id).subscribe({
      next: (response) => {
        this.person = response;
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Персона не найдена';
        this.loading = false;
        console.error('Error loading person:', error);
      }
    });
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('ru-RU');
  }

  onImageError(event: any): void {
    console.log('Image load error:', event);
    this.imageError = true;
  }

  onImageLoad(event: any): void {
    console.log('Image loaded successfully');
    this.imageError = false;
  }
}
