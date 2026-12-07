import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { WorkOrdersService } from '../../core/services/work-orders.service';
import { AssetsService } from '../../core/services/assets.service';
import { WorkOrderListItem, WorkOrderPriority, WorkOrderStatus, WorkOrderType } from '../../core/models/work-order.models';
import { Asset } from '../../core/models/asset.models';
import { priorityClass, workOrderStatusClass } from '../../shared/ui/badge-classes';
import { UtcPipe } from '../../shared/ui/utc.pipe';

@Component({
  selector: 'app-work-order-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, TranslatePipe, UtcPipe],
  templateUrl: './work-order-list.component.html',
  styleUrl: './work-order-list.component.scss'
})
export class WorkOrderListComponent implements OnInit {
  readonly items = signal<WorkOrderListItem[]>([]);
  readonly assets = signal<Asset[]>([]);
  readonly showForm = signal(false);
  readonly total = signal(0);

  readonly statuses: WorkOrderStatus[] = [
    'New', 'Assigned', 'InProgress', 'OnHold', 'Completed', 'Closed', 'Rejected', 'Cancelled'
  ];
  readonly priorities: WorkOrderPriority[] = ['Low', 'Medium', 'High', 'Critical'];

  statusFilter: WorkOrderStatus | '' = '';
  onlyOverdue = false;

  title = '';
  description = '';
  type: WorkOrderType = 'Corrective';
  priority: WorkOrderPriority = 'Medium';
  assetId: number | null = null;

  readonly priorityBadge = priorityClass;
  readonly statusBadge = workOrderStatusClass;

  constructor(
    private readonly workOrdersService: WorkOrdersService,
    private readonly assetsService: AssetsService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.onlyOverdue = this.route.snapshot.queryParamMap.get('overdue') === 'true';
    this.assetsService.getAll().subscribe((assets) => this.assets.set(assets));
    this.load();
  }

  setStatus(status: WorkOrderStatus | ''): void {
    this.statusFilter = status;
    this.load();
  }

  load(): void {
    this.workOrdersService
      .getFiltered({
        page: 1,
        pageSize: 100,
        status: this.statusFilter || undefined,
        onlyOverdue: this.onlyOverdue || undefined
      })
      .subscribe((result) => {
        this.items.set(result.items);
        this.total.set(result.totalCount);
      });
  }

  startAdd(): void {
    this.title = '';
    this.description = '';
    this.type = 'Corrective';
    this.priority = 'Medium';
    this.assetId = this.assets()[0]?.id ?? null;
    this.showForm.set(true);
  }

  save(): void {
    if (!this.assetId) return;

    this.workOrdersService
      .create({
        title: this.title,
        description: this.description || null,
        type: this.type,
        priority: this.priority,
        assetId: this.assetId
      })
      .subscribe(() => {
        this.showForm.set(false);
        this.load();
      });
  }
}
