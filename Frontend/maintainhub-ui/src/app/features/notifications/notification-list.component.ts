import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { TranslateModule } from '@ngx-translate/core';
import { NotificationsService } from '../../core/services/notifications.service';
import { NotificationItem } from '../../core/models/misc.models';

@Component({
  selector: 'app-notification-list',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './notification-list.component.html'
})
export class NotificationListComponent implements OnInit {
  readonly notifications = signal<NotificationItem[]>([]);

  constructor(private readonly notificationsService: NotificationsService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.notificationsService.getMine().subscribe((items) => this.notifications.set(items));
  }

  markAsRead(item: NotificationItem): void {
    if (item.isRead) return;
    this.notificationsService.markAsRead(item.id).subscribe(() => this.load());
  }

  markAllAsRead(): void {
    this.notificationsService.markAllAsRead().subscribe(() => this.load());
  }
}
