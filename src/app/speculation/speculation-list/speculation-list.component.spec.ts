import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SpeculationListComponent } from './speculation-list.component';

describe('SpeculationListComponent', () => {
  let component: SpeculationListComponent;
  let fixture: ComponentFixture<SpeculationListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SpeculationListComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SpeculationListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
