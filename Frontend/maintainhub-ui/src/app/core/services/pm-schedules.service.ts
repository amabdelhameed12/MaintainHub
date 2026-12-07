import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreatePmScheduleRequest, PmSchedule } from '../models/misc.models';

@Injectable({ providedIn: 'root' })
export class PmSchedulesService {
  private readonly baseUrl = `${environment.apiBaseUrl}/pm-schedules`;

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<PmSchedule[]> {
    return this.http.get<PmSchedule[]>(this.baseUrl);
  }

  create(request: CreatePmScheduleRequest): Observable<PmSchedule> {
    return this.http.post<PmSchedule>(this.baseUrl, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
