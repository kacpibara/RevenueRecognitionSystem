import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { LoginComponent } from '../login/login.component';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';



@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  standalone: false
})
export class DashboardComponent implements OnInit {
  clients: any[] = [];
  companyClients: any[] = [];
  contracts: any[] = [];
  apiUrl = 'https://localhost:7146/api/Clients';
  apiContractsUrl = 'https://localhost:7146/api/Contracts';

  errorMessage = '';

  constructor(private authService: AuthService, private http: HttpClient, private router: Router) {}

  ngOnInit() {
    this.loadClients();
    this.loadCompanyClients();
    this.loadContracts();
  }

  loadClients() {
    this.http.get<any[]>(`${this.apiUrl}/individual`).subscribe({
      next: (data) => this.clients = data,
      error: (err) => console.error('Błąd pobierania danych', err)
    });
  }

  deleteClient(id: number) {
    if(confirm('Czy na pewno chcesz usunąć tego klienta (Soft Delete)?')) {
      this.http.delete(`${this.apiUrl}/individual/${id}`).subscribe(() => {
        this.loadClients(); // Odśwież listę po usunięciu
      });
    }
  }

loadCompanyClients() {
  this.http.get<any[]>(`${this.apiUrl}/company`).subscribe({
    next: (data) => this.companyClients = data,
    error: (err) => console.error('Błąd pobierania firm', err)
  });
}

deleteCompanyClient(id: number) {
  if(confirm('Usunąć klienta firmowego?')) {
    this.http.delete(`${this.apiUrl}/company/${id}`).subscribe(() => this.loadCompanyClients());
  }
}

loadContracts() {
  this.http.get<any[]>(this.apiContractsUrl).subscribe({
    next: (data) => this.contracts = data,
    error: (err) => console.error('Błąd pobierania umów', err)
  });
}

  payContract(contractId: number, finalPrice: number) {
    const amountStr = prompt(`Wprowadź kwotę wpłaty dla umowy #${contractId}\n(Do zapłaty: ${finalPrice} PLN):`, finalPrice.toString());
    
    if (!amountStr) return;

    const amount = parseFloat(amountStr);
    if (isNaN(amount) || amount <= 0) {
      alert('Podano nieprawidłową kwotę.');
      return;
    }

    this.http.post(`${this.apiContractsUrl}/${contractId}/pay`, { amount }).subscribe({
      next: () => {
        alert('Sukces! Płatność została zaksięgowana.');
        this.loadContracts();
      },
      error: (err) => {
        console.error('Błąd płatności', err);
        alert('Błąd: ' + (err.error?.message || 'Nie udało się zaksięgować wpłaty.'));
      }
    });
  }

  logout(){
    console.log("Proba wylogowywania");
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}