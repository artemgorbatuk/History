import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  // CREATE OPERATIONS
  PersonDisplayCreateResponse,
  PersonCreateRequest,
  PersonCreateResponse,
  // UPDATE OPERATIONS
  PersonDisplayUpdateResponse,
  PersonUpdateRequest,
  PersonUpdateResponse,
  // DELETE OPERATIONS
  PersonDisplayDeleteResponse,
  PersonDeleteResponse,
  // INFO OPERATIONS
  PersonDisplayInfoResponse,
  // LIST OPERATIONS
  PersonDisplayListResponse
} from '../models/person.model';

@Injectable({
  providedIn: 'root'
})
export class PersonService {
  private apiUrl = 'http://localhost:5000/api/person';

  constructor(private http: HttpClient) { }

  // ===== CREATE OPERATIONS =====
  getDisplayCreatePage(): Observable<PersonDisplayCreateResponse> {
    return this.http.get<PersonDisplayCreateResponse>(`${this.apiUrl}/create`);
  }

  createPerson(request: PersonCreateRequest): Observable<PersonCreateResponse> {
    return this.http.post<PersonCreateResponse>(this.apiUrl, request);
  }

  // ===== UPDATE OPERATIONS =====
  getDisplayUpdatePage(id: number): Observable<PersonDisplayUpdateResponse> {
    return this.http.get<PersonDisplayUpdateResponse>(`${this.apiUrl}/${id}/update`);
  }

  updatePerson(id: number, request: PersonUpdateRequest): Observable<PersonUpdateResponse> {
    return this.http.put<PersonUpdateResponse>(`${this.apiUrl}/${id}`, request);
  }

  // ===== DELETE OPERATIONS =====
  getDisplayDeletePage(id: number): Observable<PersonDisplayDeleteResponse> {
    return this.http.get<PersonDisplayDeleteResponse>(`${this.apiUrl}/${id}/delete`);
  }

  deletePerson(id: number): Observable<PersonDeleteResponse> {
    return this.http.delete<PersonDeleteResponse>(`${this.apiUrl}/${id}`);
  }

  // ===== INFO OPERATIONS =====
  getDisplayInfoPage(id: number): Observable<PersonDisplayInfoResponse> {
    return this.http.get<PersonDisplayInfoResponse>(`${this.apiUrl}/${id}`);
  }

  // ===== LIST OPERATIONS =====
  getDisplayListPage(): Observable<PersonDisplayListResponse> {
    return this.http.get<PersonDisplayListResponse>(this.apiUrl);
  }
}
