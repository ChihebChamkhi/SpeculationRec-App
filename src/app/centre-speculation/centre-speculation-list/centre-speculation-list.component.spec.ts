import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CentreSpeculationListComponent } from './centre-speculation-list.component';

describe('CentreSpeculationListComponent', () => {
  let component: CentreSpeculationListComponent;
  let fixture: ComponentFixture<CentreSpeculationListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CentreSpeculationListComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CentreSpeculationListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
