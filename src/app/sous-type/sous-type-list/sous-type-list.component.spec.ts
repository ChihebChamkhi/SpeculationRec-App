import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SousTypeListComponent } from './sous-type-list.component';

describe('SousTypeListComponent', () => {
  let component: SousTypeListComponent;
  let fixture: ComponentFixture<SousTypeListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SousTypeListComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SousTypeListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
