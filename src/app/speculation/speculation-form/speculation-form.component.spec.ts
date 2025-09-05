import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SpeculationFormComponent } from './speculation-form.component';

describe('SpeculationFormComponent', () => {
  let component: SpeculationFormComponent;
  let fixture: ComponentFixture<SpeculationFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SpeculationFormComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SpeculationFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
