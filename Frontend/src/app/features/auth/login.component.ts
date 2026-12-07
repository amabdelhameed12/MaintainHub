import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { AuthService } from '../../core/services/auth.service';
import { LanguageService } from '../../core/services/language.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslatePipe],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  email = '';
  password = '';
  readonly year = new Date().getFullYear();
  readonly submitting = signal(false);
  readonly showPassword = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly demoAccounts = [
    { role: 'Admin', email: 'admin@maintainhub.demo', icon: 'pi-shield' },
    { role: 'Supervisor', email: 'supervisor@maintainhub.demo', icon: 'pi-users' },
    { role: 'Technician', email: 'technician@maintainhub.demo', icon: 'pi-wrench' }
  ];

  constructor(
    private readonly authService: AuthService,
    private readonly router: Router,
    readonly languageService: LanguageService
  ) {}

  useDemo(email: string): void {
    this.email = email;
    this.password = 'Passw0rd!';
    this.errorMessage.set(null);
  }

  submit(): void {
    if (!this.email || !this.password) return;

    this.errorMessage.set(null);
    this.submitting.set(true);

    this.authService.login({ email: this.email, password: this.password }).subscribe({
      next: () => {
        this.submitting.set(false);
        this.router.navigateByUrl('/dashboard');
      },
      error: () => {
        this.submitting.set(false);
        this.errorMessage.set('auth.invalidCredentials');
      }
    });
  }
}
