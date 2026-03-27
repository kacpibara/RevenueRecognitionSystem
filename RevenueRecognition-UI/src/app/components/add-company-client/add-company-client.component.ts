import { Component, EventEmitter, Output } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-add-company-client',
  templateUrl: './add-company-client.component.html',
  standalone: false
})
export class AddCompanyClientComponent {
  company = { companyName: '', krs: '', email: '', phoneNumber: '' };
  @Output() clientAdded = new EventEmitter<void>();
  private apiUrl = 'https://localhost:7146/api/Clients/company';

  constructor(private http: HttpClient) {}

  onAdd() {
    if (!this.company.companyName || !this.company.krs || !this.company.email) {
      alert('Wypełnij wymagane pola!');
      return;
    }
    this.http.post(this.apiUrl, this.company).subscribe({
      next: () => {
        this.company = { companyName: '', krs: '', email: '', phoneNumber: '' };
        document.getElementById('closeAddCompanyBtn')?.click();
        this.clientAdded.emit();
      },
      error: (err) => alert(err.status === 409 ? 'KRS już istnieje!' : 'Błąd dodawania.')
    });
  }
}