import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

 

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],  
  styleUrl: './login.component.css',
  templateUrl: './login.component.html',
})
export class LoginComponent {
  email: string = '';
  password: string = '';
  submitted: boolean = false;
  errorMessage: string = '';

  constructor(private router: Router) {}
  onValider(): void {
    this.submitted = true;
    this.errorMessage = '';
    if (!this.email.trim() || !this.password.trim()){
      this.errorMessage = 'Veuillez renseigner votre adresse e-mail et votre mots de passe.'
      return;
    }
    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailPattern.test(this.email)){
      this.errorMessage = 'Adresse e-mail invalide';
      return;
    }
    console.log('Tentative de conexion :', {email: this.email});
  }

  onAnnuler(): void {
    this.email = '';
    this.password = '';
    this.submitted = false;
    this.errorMessage = '';
    this.router.navigate(['/']);
  }
}
