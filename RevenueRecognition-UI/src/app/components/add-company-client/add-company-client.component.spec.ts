import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddCompanyClient } from './add-company-client.component';

describe('AddCompanyClient', () => {
  let component: AddCompanyClient;
  let fixture: ComponentFixture<AddCompanyClient>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [AddCompanyClient],
    }).compileComponents();

    fixture = TestBed.createComponent(AddCompanyClient);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
