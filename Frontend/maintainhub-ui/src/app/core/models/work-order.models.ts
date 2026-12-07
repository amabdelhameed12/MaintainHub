export type WorkOrderType = 'Corrective' | 'Preventive';
export type WorkOrderPriority = 'Low' | 'Medium' | 'High' | 'Critical';
export type WorkOrderStatus = 'New' | 'Assigned' | 'InProgress' | 'OnHold' | 'Completed' | 'Closed' | 'Rejected' | 'Cancelled';
export type WorkOrderSource = 'PublicQrReport' | 'InternalApp' | 'PreventiveSchedule';
export type AttachmentKind = 'BeforePhoto' | 'AfterPhoto' | 'Document';

export interface WorkOrderListItem {
  id: number;
  title: string;
  type: WorkOrderType;
  priority: WorkOrderPriority;
  status: WorkOrderStatus;
  assetName: string;
  assignedToName: string | null;
  dueAtUtc: string;
  isOverdue: boolean;
  createdAtUtc: string;
}

export interface WorkOrderStatusHistoryItem {
  fromStatus: WorkOrderStatus | null;
  toStatus: WorkOrderStatus;
  changedAtUtc: string;
  changedBy: string | null;
}

export interface WorkOrderComment {
  id: number;
  authorName: string;
  body: string;
  createdAtUtc: string;
}

export interface WorkOrderAttachment {
  id: number;
  kind: AttachmentKind;
  fileName: string;
  url: string;
  createdAtUtc: string;
}

export interface WorkOrderDetail {
  id: number;
  title: string;
  description: string | null;
  type: WorkOrderType;
  priority: WorkOrderPriority;
  status: WorkOrderStatus;
  source: WorkOrderSource;
  assetId: number;
  assetName: string;
  assignedToUserId: number | null;
  assignedToName: string | null;
  reporterName: string | null;
  reporterContact: string | null;
  dueAtUtc: string;
  startedAtUtc: string | null;
  completedAtUtc: string | null;
  closedAtUtc: string | null;
  resolutionNotes: string | null;
  rejectionReason: string | null;
  createdAtUtc: string;
  statusHistory: WorkOrderStatusHistoryItem[];
  comments: WorkOrderComment[];
  attachments: WorkOrderAttachment[];
}

export interface CreateWorkOrderRequest {
  title: string;
  description: string | null;
  type: WorkOrderType;
  priority: WorkOrderPriority;
  assetId: number;
}

export interface CreatePublicWorkOrderRequest {
  assetQrToken: string;
  description: string;
  reporterName: string;
  reporterContact: string;
}

export interface WorkOrderFilter {
  page?: number;
  pageSize?: number;
  status?: WorkOrderStatus;
  priority?: WorkOrderPriority;
  assignedToUserId?: number;
  assetId?: number;
  onlyOverdue?: boolean;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
