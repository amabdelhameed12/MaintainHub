import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AssetCategory, CreateAssetCategoryRequest } from '../models/master-data.models';

@Injectable({ providedIn: 'root' })
export class AssetCategoriesService {
  private readonly baseUrl = `${environment.apiBaseUrl}/asset-categories`;

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<AssetCategory[]> {
    return this.http.get<AssetCategory[]>(this.baseUrl);
  }

  create(request: CreateAssetCategoryRequest): Observable<AssetCategory> {
    return this.http.post<AssetCategory>(this.baseUrl, request);
  }

  update(id: number, request: CreateAssetCategoryRequest): Observable<AssetCategory> {
    return this.http.put<AssetCategory>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
