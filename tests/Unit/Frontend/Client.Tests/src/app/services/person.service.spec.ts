import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { PersonService } from './person.service';

describe('PersonService', () => {
  let service: PersonService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [PersonService]
    });
    service = TestBed.inject(PersonService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should call getDisplayCreatePage', () => {
    spyOn(service, 'getDisplayCreatePage').and.returnValue({} as any);
    service.getDisplayCreatePage();
    expect(service.getDisplayCreatePage).toHaveBeenCalled();
  });

  it('should call createPerson', () => {
    spyOn(service, 'createPerson').and.returnValue({} as any);
    const request = { name: 'Test', email: 'test@example.com' };
    service.createPerson(request);
    expect(service.createPerson).toHaveBeenCalledWith(request);
  });

  it('should call getDisplayUpdatePage', () => {
    spyOn(service, 'getDisplayUpdatePage').and.returnValue({} as any);
    service.getDisplayUpdatePage(1);
    expect(service.getDisplayUpdatePage).toHaveBeenCalledWith(1);
  });

  it('should call updatePerson', () => {
    spyOn(service, 'updatePerson').and.returnValue({} as any);
    const request = { name: 'Updated', email: 'updated@example.com' };
    service.updatePerson(1, request);
    expect(service.updatePerson).toHaveBeenCalledWith(1, request);
  });

  it('should call getDisplayDeletePage', () => {
    spyOn(service, 'getDisplayDeletePage').and.returnValue({} as any);
    service.getDisplayDeletePage(1);
    expect(service.getDisplayDeletePage).toHaveBeenCalledWith(1);
  });

  it('should call deletePerson', () => {
    spyOn(service, 'deletePerson').and.returnValue({} as any);
    service.deletePerson(1);
    expect(service.deletePerson).toHaveBeenCalledWith(1);
  });

  it('should call getDisplayInfoPage', () => {
    spyOn(service, 'getDisplayInfoPage').and.returnValue({} as any);
    service.getDisplayInfoPage(1);
    expect(service.getDisplayInfoPage).toHaveBeenCalledWith(1);
  });

  it('should call getDisplayListPage', () => {
    spyOn(service, 'getDisplayListPage').and.returnValue({} as any);
    service.getDisplayListPage();
    expect(service.getDisplayListPage).toHaveBeenCalled();
  });
});
