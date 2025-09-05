import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TypeReclamationFormComponent } from './type-reclamation-form.component';

describe('TypeReclamationFormComponent', () => {
  let component: TypeReclamationFormComponent;
  let fixture: ComponentFixture<TypeReclamationFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ TypeReclamationFormComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TypeReclamationFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
