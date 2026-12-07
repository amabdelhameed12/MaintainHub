import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { AuthService } from '../../core/services/auth.service';
import { LanguageService } from '../../core/services/language.service';
import { RealtimeNotificationService } from '../../core/services/realtime-notification.service';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive, RouterOutlet, TranslateModule],
  templateUrl: './shell.component.html',
  styleUrl: './shell.component.scss'
})
export class ShellComponent implements OnInit {
  readonly navLinks = [
    { path: '/dashboard', icon: 'pi-chart-bar', labelKey: 'nav.dashboard' },
    { path: '/work-orders', icon: 'pi-wrench', labelKey: 'nav.workOrders' },
    { path: '/assets', icon: 'pi-box', labelKey: 'nav.assets' },
    { path: '/locations', icon: 'pi-map-marker', labelKey: 'nav.locations' },
    { path: '/sites', icon: 'pi-building', labelKey: 'nav.sites' },
    { path: '/asset-categories', icon: 'pi-tags', labelKey: 'nav.categories' },
    { path: '/pm-schedules', icon: 'pi-calendar', labelKey: 'nav.pmSchedules' }
  ];

  constructor(
    readonly authService: AuthService,
    readonly languageService: LanguageService,
    private readonly notifications: RealtimeNotificationService
  ) {}

  ngOnInit(): void {
    this.notifications.connect();
  }

  switchLanguage(language: string): void {
    this.languageService.apply(language);
  }

  logout(): void {
    this.notifications.disconnect();
    this.authService.logout();
  }
}
