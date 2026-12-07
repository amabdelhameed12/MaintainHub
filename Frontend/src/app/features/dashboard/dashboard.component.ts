import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { TranslateModule } from '@ngx-translate/core';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js';
import { DashboardService } from '../../core/services/dashboard.service';
import { DashboardSummary } from '../../core/models/misc.models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, TranslateModule, BaseChartDirective],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  readonly summary = signal<DashboardSummary | null>(null);

  statusChart: ChartConfiguration<'doughnut'>['data'] = { labels: [], datasets: [{ data: [] }] };
  priorityChart: ChartConfiguration<'bar'>['data'] = { labels: [], datasets: [{ data: [], label: 'Open' }] };
  trendChart: ChartConfiguration<'line'>['data'] = { labels: [], datasets: [{ data: [], label: 'Completed' }] };

  constructor(private readonly dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.dashboardService.getSummary().subscribe((summary) => {
      this.summary.set(summary);

      this.statusChart = {
        labels: summary.byStatus.map((s) => s.status),
        datasets: [{ data: summary.byStatus.map((s) => s.count) }]
      };

      this.priorityChart = {
        labels: summary.byPriority.map((p) => p.priority),
        datasets: [{ data: summary.byPriority.map((p) => p.count), label: 'Open' }]
      };

      this.trendChart = {
        labels: summary.completedByMonth.map((m) => m.month),
        datasets: [{ data: summary.completedByMonth.map((m) => m.count), label: 'Completed' }]
      };
    });
  }
}
