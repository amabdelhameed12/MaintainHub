import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { PmSchedulesService } from '../../core/services/pm-schedules.service';
import { AssetsService } from '../../core/services/assets.service';
import { PmFrequency, PmSchedule } from '../../core/models/misc.models';
import { Asset } from '../../core/models/asset.models';
import { WorkOrderPriority } from '../../core/models/work-order.models';

import { UtcPipe } from '../../shared/ui/utc.pipe';

@Component({
  selector: 'app-pm-schedule-list',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslatePipe, UtcPipe],
  templateUrl: './pm-schedule-list.component.html'
})
export class PmScheduleListComponent implements OnInit {
  readonly schedules = signal<PmSchedule[]>([]);
  readonly assets = signal<Asset[]>([]);
  readonly showForm = signal(false);

  readonly frequencies: PmFrequency[] = ['Daily', 'Weekly', 'Monthly', 'Quarterly', 'Yearly'];
  readonly priorities: WorkOrderPriority[] = ['Low', 'Medium', 'High', 'Critical'];

  title = '';
  instructions = '';
  frequency: PmFrequency = 'Monthly';
  priority: WorkOrderPriority = 'Medium';
  assetId: number | null = null;
  firstRunAt = '';

  constructor(
    private readonly pmSchedulesService: PmSchedulesService,
    private readonly assetsService: AssetsService
  ) {}

  ngOnInit(): void {
    this.assetsService.getAll().subscribe((assets) => this.assets.set(assets));
    this.load();
  }

  load(): void {
    this.pmSchedulesService.getAll().subscribe((schedules) => this.schedules.set(schedules));
  }

  startAdd(): void {
    this.title = '';
    this.instructions = '';
    this.frequency = 'Monthly';
    this.priority = 'Medium';
    this.assetId = this.assets()[0]?.id ?? null;
    this.firstRunAt = new Date().toISOString().slice(0, 16);
    this.showForm.set(true);
  }

  save(): void {
    if (!this.assetId) return;

    this.pmSchedulesService
      .create({
        title: this.title,
        instructions: this.instructions || null,
        frequency: this.frequency,
        priority: this.priority,
        assetId: this.assetId,
        firstRunAtUtc: new Date(this.firstRunAt).toISOString()
      })
      .subscribe(() => {
        this.showForm.set(false);
        this.load();
      });
  }

  remove(schedule: PmSchedule): void {
    if (!confirm('common.confirmDelete')) return;
    this.pmSchedulesService.delete(schedule.id).subscribe(() => this.load());
  }
}
