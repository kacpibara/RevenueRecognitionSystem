import { Component, EventEmitter, Output } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-add-client',
  templateUrl: './add-client.component.html',
  standalone: false
})
export class AddClientComponent {

  client = {
    firstName: '',
    lastName: '',
    pesel: '',
    email: '',
    phoneNumber: ''
  };

  @Output() clientAdded = new EventEmitter<void>();

  private apiUrl = 'https://localhost:7146/api/Clients/individual';

  constructor(private http: HttpClient) {}

  onAdd() {

    if (!this.client.firstName || !this.client.lastName || !this.client.pesel || !this.client.email) {
      alert('Proszę wypełnić wszystkie pola oznaczone gwiazdką (*).');
      return;
    }

    this.http.post(this.apiUrl, this.client).subscribe({
      next: () => {
        this.client = { firstName: '', lastName: '', pesel: '', email: '', phoneNumber: '' };
        this.closeModal();
        this.clientAdded.emit();
      },
      error: (err) => {
        console.error('Błąd dodawania klienta', err);
        if (err.status === 409) {
          alert('Klient z takim numerem PESEL już istnieje w bazie danych.');
        } else if (err.status === 400) {
          alert('Błąd walidacji danych. Sprawdź poprawność wpisanych informacji.');
        } else {
          alert('Wystąpił nieoczekiwany błąd. Spróbuj ponownie później.');
        }
      }
    });
  }

  closeModal() {
    const closeBtn = document.getElementById('closeAddClientModalBtn');
    if (closeBtn) {
      closeBtn.click();
    }
  }
}