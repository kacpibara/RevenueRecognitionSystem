import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  standalone: false,
})
export class LoginComponent {
  loginData = { login: '', password: '' };
  errorMessage = '';

  constructor(private authService: AuthService, private router: Router) {}

  onLogin() {
  console.log('Próba logowania...', this.loginData);
  this.authService.login(this.loginData).subscribe({
    next: (res) => {
      this.router.navigate(['/dashboard']); 
    },
    error: (err) => {
      console.error(err);
      this.errorMessage = 'Błąd połączenia z API. Sprawdź czy backend działa!';
    }
  });
}
}