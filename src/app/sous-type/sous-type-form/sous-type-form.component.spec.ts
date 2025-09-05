import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SousTypeFormComponent } from './sous-type-form.component';

describe('SousTypeFormComponent', () => {
  let component: SousTypeFormComponent;
  let fixture: ComponentFixture<SousTypeFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SousTypeFormComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SousTypeFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
