import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { AuthService } from '../../core/services/auth.service';
import { LanguageService } from '../../core/services/language.service';
import { NotificationsService } from '../../core/services/notifications.service';
import { RealtimeNotificationService } from '../../core/services/realtime-notification.service';

interface NavLink {
  path: string;
  icon: string;
  labelKey: string;
  roles?: string[];
}

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive, RouterOutlet, TranslatePipe],
  templateUrl: './shell.component.html',
  styleUrl: './shell.component.scss'
})
export class ShellComponent implements OnInit {
  readonly today = new Date();

  readonly navGroups: { labelKey: string; links: NavLink[] }[] = [
    {
      labelKey: 'nav.main',
      links: [
        { path: '/dashboard', icon: 'pi-th-large', labelKey: 'nav.dashboard' },
        { path: '/notifications', icon: 'pi-bell', labelKey: 'nav.notifications' }
      ]
    },
    {
      labelKey: 'nav.operations',
      links: [
        { path: '/work-orders', icon: 'pi-wrench', labelKey: 'nav.workOrders' },
        { path: '/assets', icon: 'pi-box', labelKey: 'nav.assets' },
        { path: '/pm-schedules', icon: 'pi-calendar-clock', labelKey: 'nav.pmSchedules', roles: ['Admin', 'Supervisor'] }
      ]
    },
    {
      labelKey: 'nav.setup',
      links: [
        { path: '/sites', icon: 'pi-building', labelKey: 'nav.sites' },
        { path: '/locations', icon: 'pi-map-marker', labelKey: 'nav.locations' },
        { path: '/asset-categories', icon: 'pi-tags', labelKey: 'nav.categories' }
      ]
    }
  ];

  constructor(
    readonly authService: AuthService,
    readonly languageService: LanguageService,
    readonly realtime: RealtimeNotificationService,
    private readonly notificationsService: NotificationsService
  ) {}

  ngOnInit(): void {
    this.realtime.connect();
    this.notificationsService.getMine(true).subscribe({
      next: (items) => this.realtime.unreadCount.set(items.length),
      error: () => this.realtime.unreadCount.set(0)
    });
  }

  canSee(link: NavLink): boolean {
    return !link.roles || this.authService.hasAnyRole(...link.roles);
  }

  initials(fullName: string): string {
    const parts = fullName.trim().split(/\s+/);
    if (parts.length < 2) return parts[0].slice(0, 2).toUpperCase();
    const last = parts[parts.length - 1];
    const lastInitial = last.startsWith('ال') && last.length > 2 ? last[2] : last[0];
    // A zero-width non-joiner keeps Arabic initials as two separate letters.
    return (parts[0][0] + '\u200C' + lastInitial).toUpperCase();
  }

  switchLanguage(language: string): void {
    this.languageService.apply(language);
  }

  logout(): void {
    this.realtime.disconnect();
    this.authService.logout();
  }
}
