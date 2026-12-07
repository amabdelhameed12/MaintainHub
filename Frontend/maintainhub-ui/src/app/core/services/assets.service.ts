import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Asset, CreateAssetRequest, PublicAssetInfo, UpdateAssetRequest } from '../models/asset.models';

@Injectable({ providedIn: 'root' })
export class AssetsService {
  private readonly baseUrl = `${environment.apiBaseUrl}/assets`;
  private readonly publicUrl = `${environment.apiBaseUrl}/public`;

  constructor(private readonly http: HttpClient) {}

  getAll(locationId?: number, categoryId?: number): Observable<Asset[]> {
    let params = new HttpParams();
    if (locationId) params = params.set('locationId', locationId);
    if (categoryId) params = params.set('categoryId', categoryId);
    return this.http.get<Asset[]>(this.baseUrl, { params });
  }

  getById(id: number): Observable<Asset> {
    return this.http.get<Asset>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateAssetRequest): Observable<Asset> {
    return this.http.post<Asset>(this.baseUrl, request);
  }

  update(id: number, request: UpdateAssetRequest): Observable<Asset> {
    return this.http.put<Asset>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  getQrCodeImage(id: number): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/${id}/qr-code`, { responseType: 'blob' });
  }

  getPublicInfo(qrToken: string): Observable<PublicAssetInfo> {
    return this.http.get<PublicAssetInfo>(`${this.publicUrl}/assets/${qrToken}`);
  }
}
