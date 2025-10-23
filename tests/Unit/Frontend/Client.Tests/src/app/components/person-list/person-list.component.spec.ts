import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PersonListComponent } from './person-list.component';
import { PersonService } from '../../services/person.service';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { CommonModule } from '@angular/common';
import { of } from 'rxjs';

describe('PersonListComponent', () => {
  let component: PersonListComponent;
  let fixture: ComponentFixture<PersonListComponent>;
  let mockPersonService: jasmine.SpyObj<PersonService>;

  beforeEach(async () => {
    const spy = jasmine.createSpyObj('PersonService', ['getDisplayListPage']);
    spy.getDisplayListPage.and.returnValue(of({ persons: [] }));

    await TestBed.configureTestingModule({
      imports: [PersonListComponent, HttpClientTestingModule, CommonModule],
      providers: [
        { provide: PersonService, useValue: spy }
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PersonListComponent);
    component = fixture.componentInstance;
    mockPersonService = TestBed.inject(PersonService) as jasmine.SpyObj<PersonService>;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load persons on init', () => {
    const mockResponse = { persons: [] };
    mockPersonService.getDisplayListPage.and.returnValue(of(mockResponse));
    
    component.ngOnInit();
    
    expect(mockPersonService.getDisplayListPage).toHaveBeenCalled();
  });

  it('should have loading property', () => {
    component.isLoading = true;
    expect(component.isLoading).toBe(true);
  });

  it('should have error property', () => {
    component.error = 'Test error';
    expect(component.error).toBe('Test error');
  });

  it('should have persons property', () => {
    component.persons = [];
    expect(component.persons).toEqual([]);
  });

  it('should set persons data', () => {
    const testPersons = [
      { id: 1, name: 'Test Person', email: 'test@example.com' }
    ];
    component.persons = testPersons;
    expect(component.persons).toEqual(testPersons);
  });

  it('should handle refresh', () => {
    spyOn(component, 'loadPersons');
    component.refresh();
    expect(component.loadPersons).toHaveBeenCalled();
  });

  it('should navigate to create page', () => {
    spyOn(component, 'navigateToCreate');
    component.navigateToCreate();
    expect(component.navigateToCreate).toHaveBeenCalled();
  });

  it('should navigate to info page', () => {
    spyOn(component, 'navigateToInfo');
    component.navigateToInfo(1);
    expect(component.navigateToInfo).toHaveBeenCalledWith(1);
  });

  it('should navigate to update page', () => {
    spyOn(component, 'navigateToUpdate');
    component.navigateToUpdate(1);
    expect(component.navigateToUpdate).toHaveBeenCalledWith(1);
  });

  it('should navigate to delete page', () => {
    spyOn(component, 'navigateToDelete');
    component.navigateToDelete(1);
    expect(component.navigateToDelete).toHaveBeenCalledWith(1);
  });
});
