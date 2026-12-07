import { Injectable, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { environment } from '../../../environments/environment';
import { NotificationItem } from '../models/misc.models';
import { TokenService } from './token.service';

@Injectable({ providedIn: 'root' })
export class RealtimeNotificationService {
  private connection: signalR.HubConnection | null = null;

  readonly latest = signal<NotificationItem | null>(null);
  readonly unreadCount = signal(0);

  constructor(private readonly tokenService: TokenService) {}

  connect(): void {
    if (this.connection) return;

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(environment.signalrHubUrl, {
        accessTokenFactory: () => this.tokenService.getAccessToken() ?? ''
      })
      .withAutomaticReconnect()
      .build();

    this.connection.on('notificationReceived', (payload: NotificationItem) => {
      this.latest.set(payload);
      this.unreadCount.update((count) => count + 1);
    });

    this.connection.start().catch((error) => console.error('SignalR connection failed', error));
  }

  disconnect(): void {
    this.connection?.stop();
    this.connection = null;
  }
}
