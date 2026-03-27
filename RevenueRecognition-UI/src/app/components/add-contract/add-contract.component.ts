import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ToastrService } from 'ngx-toastr'; //

@Component({
  selector: 'app-add-contract',
  templateUrl: './add-contract.component.html',
  standalone: false
})

export class AddContractComponent implements OnInit {
  clients: any[] = [];
  softwares: any[] = [];
  
  contract = {
    clientId: null,
    softwareId: null,
    updateYears: 0,
    start: '',
    end: ''
  };

  private apiClients = 'https://localhost:7146/api/Clients';
  private apiSoftwares = 'https://localhost:7146/api/Softwares';
  private apiContracts = 'https://localhost:7146/api/Contracts';

  constructor(private http: HttpClient, private toastr: ToastrService) {}

  ngOnInit() {
    this.loadFormData();
    
    const today = new Date();
    const end = new Date();
    end.setDate(today.getDate() + 3);
    
    this.contract.start = today.toISOString().split('T')[0];
    this.contract.end = end.toISOString().split('T')[0];
  }

  loadFormData() {
    this.http.get<any[]>(this.apiSoftwares).subscribe(data => this.softwares = data);

    this.http.get<any[]>(`${this.apiClients}/individual`).subscribe(ind => {
      const mappedInd = ind.map(c => ({ id: c.id, name: `${c.firstName} ${c.lastName} (PESEL: ${c.pesel})` }));
      this.clients = [...this.clients, ...mappedInd];
    });

    this.http.get<any[]>(`${this.apiClients}/company`).subscribe(comp => {
      const mappedComp = comp.map(c => ({ id: c.id, name: `${c.companyName} (KRS: ${c.krs})` }));
      this.clients = [...this.clients, ...mappedComp];
    });
  }

  onCreateContract() {
    if (!this.contract.clientId || !this.contract.softwareId) {
      this.toastr.warning('Wybierz klienta i oprogramowanie!', 'Brak danych');
      return;
    }

    this.http.post(this.apiContracts, this.contract).subscribe({
      next: (res: any) => {
        this.toastr.success(`Umowa wygenerowana (ID: ${res.id})`, 'Sukces!'); 
      },
      error: (err) => {
        console.error('Błąd z serwera:', err);
        if (err.error && typeof err.error === 'string') {
          this.toastr.error(err.error, 'Błąd Biznesowy'); 
        } else {
          this.toastr.error('Wystąpił błąd podczas generowania umowy.', 'Błąd Serwera');
        }
      }
    });
  }
}