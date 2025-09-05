import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FicheReclamationListComponent } from './fiche-reclamation-list.component';

describe('FicheReclamationListComponent', () => {
  let component: FicheReclamationListComponent;
  let fixture: ComponentFixture<FicheReclamationListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ FicheReclamationListComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FicheReclamationListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
