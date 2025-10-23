import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PersonService {
  private apiUrl = '/api/persons';

  constructor(private http: HttpClient) { }

  getDisplayCreatePage(): Observable<any> {
    return this.http.get(`${this.apiUrl}/create`);
  }

  createPerson(request: any): Observable<any> {
    return this.http.post(`${this.apiUrl}`, request);
  }

  getDisplayUpdatePage(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/${id}/update`);
  }

  updatePerson(id: number, request: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, request);
  }

  getDisplayDeletePage(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/${id}/delete`);
  }

  deletePerson(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  getDisplayInfoPage(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/${id}`);
  }

  getDisplayListPage(): Observable<any> {
    return this.http.get(`${this.apiUrl}`);
  }
}
