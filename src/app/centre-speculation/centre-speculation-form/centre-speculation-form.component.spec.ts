import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CentreSpeculationFormComponent } from './centre-speculation-form.component';

describe('CentreSpeculationFormComponent', () => {
  let component: CentreSpeculationFormComponent;
  let fixture: ComponentFixture<CentreSpeculationFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CentreSpeculationFormComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CentreSpeculationFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
