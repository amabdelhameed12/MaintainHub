export interface NotificationItem {
  id: number;
  type: string;
  title: string;
  body: string;
  workOrderId: number | null;
  isRead: boolean;
  createdAtUtc: string;
}

export interface DashboardSummary {
  openWorkOrders: number;
  overdueWorkOrders: number;
  completedThisMonth: number;
  operationalAssets: number;
  underMaintenanceAssets: number;
  outOfServiceAssets: number;
  byStatus: { status: string; count: number }[];
  byPriority: { priority: string; count: number }[];
  completedByMonth: { month: string; count: number }[];
}

export type PmFrequency = 'Daily' | 'Weekly' | 'Monthly' | 'Quarterly' | 'Yearly';

export interface PmSchedule {
  id: number;
  title: string;
  instructions: string | null;
  frequency: PmFrequency;
  priority: string;
  assetId: number;
  assetName: string;
  nextRunAtUtc: string;
  lastRunAtUtc: string | null;
  isActive: boolean;
}

export interface CreatePmScheduleRequest {
  title: string;
  instructions: string | null;
  frequency: PmFrequency;
  priority: string;
  assetId: number;
  firstRunAtUtc: string;
}
