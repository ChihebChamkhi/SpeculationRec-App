import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FicheReclamationFormComponent } from './fiche-reclamation-form.component';

describe('FicheReclamationFormComponent', () => {
  let component: FicheReclamationFormComponent;
  let fixture: ComponentFixture<FicheReclamationFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ FicheReclamationFormComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FicheReclamationFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
