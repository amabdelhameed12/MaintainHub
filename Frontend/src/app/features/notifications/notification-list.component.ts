import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { NotificationsService } from '../../core/services/notifications.service';
import { NotificationItem } from '../../core/models/misc.models';

import { RealtimeNotificationService } from '../../core/services/realtime-notification.service';
import { UtcPipe } from '../../shared/ui/utc.pipe';

@Component({
  selector: 'app-notification-list',
  standalone: true,
  imports: [CommonModule, TranslatePipe, UtcPipe],
  templateUrl: './notification-list.component.html'
})
export class NotificationListComponent implements OnInit {
  readonly notifications = signal<NotificationItem[]>([]);

  constructor(
    private readonly notificationsService: NotificationsService,
    private readonly realtime: RealtimeNotificationService
  ) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.notificationsService.getMine().subscribe((items) => {
      this.notifications.set(items);
      this.realtime.unreadCount.set(items.filter((n) => !n.isRead).length);
    });
  }

  markAsRead(item: NotificationItem): void {
    if (item.isRead) return;
    this.notificationsService.markAsRead(item.id).subscribe(() => this.load());
  }

  markAllAsRead(): void {
    this.notificationsService.markAllAsRead().subscribe(() => this.load());
  }
}
