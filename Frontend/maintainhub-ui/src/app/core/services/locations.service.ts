import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateLocationRequest, Location } from '../models/master-data.models';

@Injectable({ providedIn: 'root' })
export class LocationsService {
  private readonly baseUrl = `${environment.apiBaseUrl}/locations`;

  constructor(private readonly http: HttpClient) {}

  getAll(siteId?: number): Observable<Location[]> {
    let params = new HttpParams();
    if (siteId) params = params.set('siteId', siteId);
    return this.http.get<Location[]>(this.baseUrl, { params });
  }

  create(request: CreateLocationRequest): Observable<Location> {
    return this.http.post<Location>(this.baseUrl, request);
  }

  update(id: number, request: CreateLocationRequest): Observable<Location> {
    return this.http.put<Location>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
