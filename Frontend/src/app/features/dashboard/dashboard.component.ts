import { CommonModule } from '@angular/common';
import { Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartOptions } from 'chart.js';
import { DashboardService } from '../../core/services/dashboard.service';
import { WorkOrdersService } from '../../core/services/work-orders.service';
import { AuthService } from '../../core/services/auth.service';
import { DashboardSummary } from '../../core/models/misc.models';
import { WorkOrderListItem } from '../../core/models/work-order.models';
import { priorityClass, workOrderStatusClass } from '../../shared/ui/badge-classes';
import { UtcPipe } from '../../shared/ui/utc.pipe';

const STATUS_COLORS: Record<string, string> = {
  New: '#6e4a86',
  Assigned: '#1f6680',
  InProgress: '#d49a2e',
  OnHold: '#a3a69c',
  Completed: '#5fa97c',
  Closed: '#17614a',
  Rejected: '#b03a2e',
  Cancelled: '#e0a79f'
};

const PRIORITY_ORDER = ['Critical', 'High', 'Medium', 'Low'];

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, TranslatePipe, BaseChartDirective, UtcPipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private readonly translate = inject(TranslateService);
  private readonly destroyRef = inject(DestroyRef);

  readonly summary = signal<DashboardSummary | null>(null);
  readonly recent = signal<WorkOrderListItem[]>([]);

  readonly firstName = computed(() => this.authService.currentUser()?.fullName.split(' ')[0] ?? '');

  readonly priorityRows = computed(() => {
    const s = this.summary();
    if (!s) return [];
    const max = Math.max(1, ...s.byPriority.map((p) => p.count));
    return PRIORITY_ORDER.map((priority) => {
      const count = s.byPriority.find((p) => p.priority === priority)?.count ?? 0;
      return { priority, count, percent: (count / max) * 100 };
    });
  });

  readonly priorityBadge = priorityClass;
  readonly statusBadge = workOrderStatusClass;

  statusChart: ChartConfiguration<'doughnut'>['data'] = { labels: [], datasets: [{ data: [] }] };
  trendChart: ChartConfiguration<'bar'>['data'] = { labels: [], datasets: [{ data: [] }] };

  readonly doughnutOptions: ChartOptions<'doughnut'> = {
    responsive: true,
    maintainAspectRatio: false,
    cutout: '68%',
    plugins: {
      legend: {
        position: 'bottom',
        labels: { usePointStyle: true, pointStyle: 'circle', boxWidth: 8, padding: 14, font: { family: 'IBM Plex Sans Arabic, Inter', size: 12 } }
      }
    }
  };

  readonly trendOptions: ChartOptions<'bar'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: { legend: { display: false } },
    scales: {
      x: { grid: { display: false }, ticks: { font: { family: 'IBM Plex Sans Arabic, Inter' } } },
      y: { beginAtZero: true, ticks: { precision: 0 }, grid: { color: '#efebe1' }, border: { display: false } }
    }
  };

  constructor(
    private readonly dashboardService: DashboardService,
    private readonly workOrdersService: WorkOrdersService,
    private readonly authService: AuthService
  ) {}

  ngOnInit(): void {
    this.dashboardService.getSummary().subscribe((summary) => {
      this.summary.set(summary);
      this.buildCharts();
    });

    this.workOrdersService.getFiltered({ page: 1, pageSize: 50 }).subscribe((result) => {
      const open = result.items.filter((w) => !['Closed', 'Rejected', 'Cancelled', 'Completed'].includes(w.status));
      this.recent.set(open.slice(0, 6));
    });

    this.translate.onLangChange.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.buildCharts());
  }

  private buildCharts(): void {
    const summary = this.summary();
    if (!summary) return;

    const statusKeys = summary.byStatus.map((s) => `enum.status.${s.status}`);
    this.translate.get([...statusKeys, 'dashboard.completedLabel']).subscribe((t) => {
      this.statusChart = {
        labels: summary.byStatus.map((s) => t[`enum.status.${s.status}`]),
        datasets: [
          {
            data: summary.byStatus.map((s) => s.count),
            backgroundColor: summary.byStatus.map((s) => STATUS_COLORS[s.status] ?? '#cbd5e1'),
            borderWidth: 2,
            borderColor: '#fff',
            hoverOffset: 6
          }
        ]
      };

      const locale = this.translate.currentLang() === 'ar' ? 'ar' : 'en';
      this.trendChart = {
        labels: summary.completedByMonth.map((m) =>
          new Date(`${m.month}-01T00:00:00`).toLocaleDateString(locale, { month: 'long' })
        ),
        datasets: [
          {
            data: summary.completedByMonth.map((m) => m.count),
            label: t['dashboard.completedLabel'],
            backgroundColor: summary.completedByMonth.map((_, i, all) => (i === all.length - 1 ? '#b8893a' : '#17614a')),
            hoverBackgroundColor: '#0f4a38',
            borderRadius: 4,
            maxBarThickness: 44
          }
        ]
      };
    });
  }
}
