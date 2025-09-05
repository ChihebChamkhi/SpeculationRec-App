import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RecSoustypeListComponent } from './rec-soustype-list.component';

describe('RecSoustypeListComponent', () => {
  let component: RecSoustypeListComponent;
  let fixture: ComponentFixture<RecSoustypeListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ RecSoustypeListComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RecSoustypeListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
