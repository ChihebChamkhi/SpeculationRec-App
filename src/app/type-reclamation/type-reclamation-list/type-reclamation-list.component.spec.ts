import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TypeReclamationListComponent } from './type-reclamation-list.component';

describe('TypeReclamationListComponent', () => {
  let component: TypeReclamationListComponent;
  let fixture: ComponentFixture<TypeReclamationListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ TypeReclamationListComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TypeReclamationListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
