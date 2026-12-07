import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateSiteRequest, Site } from '../models/master-data.models';

@Injectable({ providedIn: 'root' })
export class SitesService {
  private readonly baseUrl = `${environment.apiBaseUrl}/sites`;

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<Site[]> {
    return this.http.get<Site[]>(this.baseUrl);
  }

  create(request: CreateSiteRequest): Observable<Site> {
    return this.http.post<Site>(this.baseUrl, request);
  }

  update(id: number, request: CreateSiteRequest): Observable<Site> {
    return this.http.put<Site>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
