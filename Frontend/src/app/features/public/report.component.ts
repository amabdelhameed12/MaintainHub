import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { AssetsService } from '../../core/services/assets.service';
import { WorkOrdersService } from '../../core/services/work-orders.service';
import { PublicAssetInfo } from '../../core/models/asset.models';

@Component({
  selector: 'app-report',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './report.component.html',
  styleUrl: './report.component.scss'
})
export class ReportComponent implements OnInit {
  readonly assetInfo = signal<PublicAssetInfo | null>(null);
  readonly submitted = signal(false);
  readonly notFound = signal(false);

  reporterName = '';
  reporterContact = '';
  description = '';

  private qrToken!: string;

  constructor(
    private readonly route: ActivatedRoute,
    private readonly assetsService: AssetsService,
    private readonly workOrdersService: WorkOrdersService
  ) {}

  ngOnInit(): void {
    this.qrToken = this.route.snapshot.paramMap.get('qrToken')!;
    this.assetsService.getPublicInfo(this.qrToken).subscribe({
      next: (info) => this.assetInfo.set(info),
      error: () => this.notFound.set(true)
    });
  }

  submit(): void {
    this.workOrdersService
      .createPublic({
        assetQrToken: this.qrToken,
        description: this.description,
        reporterName: this.reporterName,
        reporterContact: this.reporterContact
      })
      .subscribe(() => this.submitted.set(true));
  }
}
