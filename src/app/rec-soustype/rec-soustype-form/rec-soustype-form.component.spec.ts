import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RecSoustypeFormComponent } from './rec-soustype-form.component';

describe('RecSoustypeFormComponent', () => {
  let component: RecSoustypeFormComponent;
  let fixture: ComponentFixture<RecSoustypeFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ RecSoustypeFormComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RecSoustypeFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
