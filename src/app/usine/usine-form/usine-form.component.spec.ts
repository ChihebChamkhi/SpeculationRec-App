import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UsineFormComponent } from './usine-form.component';

describe('UsineFormComponent', () => {
  let component: UsineFormComponent;
  let fixture: ComponentFixture<UsineFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ UsineFormComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UsineFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
