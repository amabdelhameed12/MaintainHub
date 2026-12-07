import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { NotificationItem } from '../models/misc.models';

@Injectable({ providedIn: 'root' })
export class NotificationsService {
  private readonly baseUrl = `${environment.apiBaseUrl}/notifications`;

  constructor(private readonly http: HttpClient) {}

  getMine(onlyUnread = false): Observable<NotificationItem[]> {
    const params = new HttpParams().set('onlyUnread', onlyUnread);
    return this.http.get<NotificationItem[]>(this.baseUrl, { params });
  }

  markAsRead(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/read`, {});
  }

  markAllAsRead(): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/read-all`, {});
  }
}
