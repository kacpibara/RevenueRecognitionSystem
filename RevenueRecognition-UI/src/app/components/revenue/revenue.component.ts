import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-revenue',
  templateUrl: './revenue.component.html',
  standalone: false
})
export class RevenueComponent implements OnInit {
  totalRevenuePln: number = 0;
  totalRevenueUsd: number = 0;
  totalRevenueEur: number = 0;

  private apiRevenueUrl = 'https://localhost:7146/api/Revenue/total';

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.fetchRevenue();
  }

  fetchRevenue() {
    this.http.get<any>(this.apiRevenueUrl).subscribe({
      next: (res) => {
        this.totalRevenuePln = res.totalPln;
        this.totalRevenueUsd = res.totalUsd;
        this.totalRevenueEur = res.totalEur;
      },
      error: (err) => console.error('Błąd pobierania przychodów', err)
    });
  }
}