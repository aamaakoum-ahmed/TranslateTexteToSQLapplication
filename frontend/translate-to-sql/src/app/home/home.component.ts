import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  standalone : true,
  imports: [],
  selector: 'app-home',
  styleUrl: './home.component.css',
  templateUrl: './home.component.html',
})

export class HomeComponent {
  constructor(private router: Router) {}

  onConnect(): void {
    this.router.navigate(['/login']);
  }
}
