import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { WorkOrdersService } from '../../core/services/work-orders.service';
import { UsersService } from '../../core/services/users.service';
import { WorkOrderDetail } from '../../core/models/work-order.models';
import { UserProfile } from '../../core/models/auth.models';
import { AuthService } from '../../core/services/auth.service';
import { priorityClass, workOrderStatusClass } from '../../shared/ui/badge-classes';
import { UtcPipe } from '../../shared/ui/utc.pipe';

@Component({
  selector: 'app-work-order-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, TranslatePipe, UtcPipe],
  templateUrl: './work-order-detail.component.html',
  styleUrl: './work-order-detail.component.scss'
})
export class WorkOrderDetailComponent implements OnInit {
  readonly workOrder = signal<WorkOrderDetail | null>(null);
  readonly users = signal<UserProfile[]>([]);
  readonly technicians = computed(() => this.users().filter((u) => u.role === 'Technician'));
  readonly statusBadge = workOrderStatusClass;
  readonly priorityBadge = priorityClass;

  newComment = '';
  resolutionNotes = '';
  rejectionReason = '';
  assigneeId: number | null = null;
  attachmentFile: File | null = null;

  private id!: number;

  constructor(
    private readonly route: ActivatedRoute,
    private readonly workOrdersService: WorkOrdersService,
    private readonly usersService: UsersService,
    readonly authService: AuthService
  ) {}

  ngOnInit(): void {
    this.id = Number(this.route.snapshot.paramMap.get('id'));
    this.load();

    if (this.authService.hasAnyRole('Admin', 'Supervisor')) {
      this.usersService.getAll().subscribe((users) => this.users.set(users));
    }
  }

  load(): void {
    this.workOrdersService.getById(this.id).subscribe((wo) => this.workOrder.set(wo));
  }

  assign(): void {
    if (!this.assigneeId) return;
    this.workOrdersService.assign(this.id, this.assigneeId).subscribe(() => this.load());
  }

  start(): void {
    this.workOrdersService.start(this.id).subscribe(() => this.load());
  }

  hold(): void {
    this.workOrdersService.hold(this.id).subscribe(() => this.load());
  }

  complete(): void {
    this.workOrdersService.complete(this.id, this.resolutionNotes || null).subscribe(() => {
      this.resolutionNotes = '';
      this.load();
    });
  }

  close(): void {
    this.workOrdersService.close(this.id).subscribe(() => this.load());
  }

  reject(): void {
    if (!this.rejectionReason) return;
    this.workOrdersService.reject(this.id, this.rejectionReason).subscribe(() => {
      this.rejectionReason = '';
      this.load();
    });
  }

  cancel(): void {
    this.workOrdersService.cancel(this.id).subscribe(() => this.load());
  }

  addComment(): void {
    if (!this.newComment.trim()) return;
    this.workOrdersService.addComment(this.id, this.newComment).subscribe(() => {
      this.newComment = '';
      this.load();
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.attachmentFile = input.files?.[0] ?? null;
  }

  uploadAttachment(): void {
    if (!this.attachmentFile) return;
    this.workOrdersService.addAttachment(this.id, this.attachmentFile, 'Document').subscribe(() => {
      this.attachmentFile = null;
      this.load();
    });
  }
}
