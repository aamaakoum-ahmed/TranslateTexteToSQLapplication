import { Component, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Subscription, timer } from 'rxjs';
import { AuthService } from '../auth/auth.service';

type LoginState = 'idle' | 'loading' | 'success' | 'error';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnDestroy {
  email = '';
  password = '';
  state: LoginState = 'idle';
  errorMessage = '';
  successCountdown = 10;

  private authSub?: Subscription;
  private redirectSub?: Subscription;
  private countdownSub?: Subscription;

  constructor(private router: Router, private authService: AuthService) {}

  onValider(): void {
    if (this.state === 'loading') return;
    this.errorMessage = '';
    this.state = 'idle';

    if (!this.email.trim() || !this.password.trim()) {
      this.errorMessage = 'Veuillez renseigner votre adresse e-mail et votre mot de passe.';
      return;
    }

    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailPattern.test(this.email)) {
      this.errorMessage = 'Adresse e-mail invalide.';
      return;
    }

    this.state = 'loading';
    this.authSub = this.authService.login(this.email, this.password).subscribe(result => {
      if (result === 'success') this.onSuccess();
      else if (result === 'technical-error')
        this.onError('Service temporairement indisponible. Veuillez réessayer plus tard.');
      else
        this.onError('Email ou mot de passe incorrect.');
    });
  }

  private onSuccess(): void {
    this.state = 'success';
    this.successCountdown = 10;
    this.countdownSub = timer(0, 1000).subscribe(tick => {
      this.successCountdown = 10 - tick;
      if (this.successCountdown <= 0) this.countdownSub?.unsubscribe();
    });
    this.redirectSub = timer(10000).subscribe(() => this.router.navigate(['/translate']));
  }

  private onError(message: string): void {
    this.state = 'error';
    this.errorMessage = message;
  }

  onRevenir(): void { this.resetState(); }

  onAnnuler(): void {
    this.resetState();
    this.email = '';
    this.password = '';
  }

  private resetState(): void {
    this.authSub?.unsubscribe();
    this.redirectSub?.unsubscribe();
    this.countdownSub?.unsubscribe();
    this.state = 'idle';
    this.errorMessage = '';
    this.successCountdown = 10;
  }

  ngOnDestroy(): void { this.resetState(); }
}