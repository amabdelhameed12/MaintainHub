import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AttachmentKind,
  CreatePublicWorkOrderRequest,
  CreateWorkOrderRequest,
  PagedResult,
  WorkOrderComment,
  WorkOrderDetail,
  WorkOrderFilter,
  WorkOrderListItem
} from '../models/work-order.models';

@Injectable({ providedIn: 'root' })
export class WorkOrdersService {
  private readonly baseUrl = `${environment.apiBaseUrl}/work-orders`;
  private readonly publicUrl = `${environment.apiBaseUrl}/public`;

  constructor(private readonly http: HttpClient) {}

  getFiltered(filter: WorkOrderFilter): Observable<PagedResult<WorkOrderListItem>> {
    let params = new HttpParams();
    Object.entries(filter).forEach(([key, value]) => {
      if (value !== undefined && value !== null) params = params.set(key, String(value));
    });
    return this.http.get<PagedResult<WorkOrderListItem>>(this.baseUrl, { params });
  }

  getById(id: number): Observable<WorkOrderDetail> {
    return this.http.get<WorkOrderDetail>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateWorkOrderRequest): Observable<WorkOrderDetail> {
    return this.http.post<WorkOrderDetail>(this.baseUrl, request);
  }

  createPublic(request: CreatePublicWorkOrderRequest): Observable<{ id: number; title: string }> {
    return this.http.post<{ id: number; title: string }>(`${this.publicUrl}/work-orders`, request);
  }

  assign(id: number, userId: number): Observable<WorkOrderDetail> {
    return this.http.post<WorkOrderDetail>(`${this.baseUrl}/${id}/assign`, { userId });
  }

  start(id: number): Observable<WorkOrderDetail> {
    return this.http.post<WorkOrderDetail>(`${this.baseUrl}/${id}/start`, {});
  }

  hold(id: number): Observable<WorkOrderDetail> {
    return this.http.post<WorkOrderDetail>(`${this.baseUrl}/${id}/hold`, {});
  }

  complete(id: number, resolutionNotes: string | null): Observable<WorkOrderDetail> {
    return this.http.post<WorkOrderDetail>(`${this.baseUrl}/${id}/complete`, { resolutionNotes });
  }

  close(id: number): Observable<WorkOrderDetail> {
    return this.http.post<WorkOrderDetail>(`${this.baseUrl}/${id}/close`, {});
  }

  reject(id: number, reason: string): Observable<WorkOrderDetail> {
    return this.http.post<WorkOrderDetail>(`${this.baseUrl}/${id}/reject`, { reason });
  }

  cancel(id: number): Observable<WorkOrderDetail> {
    return this.http.post<WorkOrderDetail>(`${this.baseUrl}/${id}/cancel`, {});
  }

  addComment(id: number, body: string): Observable<WorkOrderComment> {
    return this.http.post<WorkOrderComment>(`${this.baseUrl}/${id}/comments`, { body });
  }

  addAttachment(id: number, file: File, kind: AttachmentKind): Observable<unknown> {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('kind', kind);
    return this.http.post(`${this.baseUrl}/${id}/attachments`, formData);
  }
}
