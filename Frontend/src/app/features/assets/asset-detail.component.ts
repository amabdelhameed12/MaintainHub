import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { AssetsService } from '../../core/services/assets.service';
import { LocationsService } from '../../core/services/locations.service';
import { AssetCategoriesService } from '../../core/services/asset-categories.service';
import { Asset, AssetStatus } from '../../core/models/asset.models';
import { Location, AssetCategory } from '../../core/models/master-data.models';
import { AuthService } from '../../core/services/auth.service';

import { assetStatusClass } from '../../shared/ui/badge-classes';

@Component({
  selector: 'app-asset-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, TranslatePipe],
  templateUrl: './asset-detail.component.html'
})
export class AssetDetailComponent implements OnInit {
  readonly assetBadge = assetStatusClass;
  readonly asset = signal<Asset | null>(null);
  readonly locations = signal<Location[]>([]);
  readonly categories = signal<AssetCategory[]>([]);
  readonly qrImageUrl = signal<string | null>(null);
  readonly editing = signal(false);

  readonly statuses: AssetStatus[] = ['Operational', 'UnderMaintenance', 'OutOfService', 'Retired'];

  editModel!: {
    name: string;
    manufacturer: string;
    modelNumber: string;
    serialNumber: string;
    status: AssetStatus;
    locationId: number;
    assetCategoryId: number;
  };

  private assetId!: number;

  constructor(
    private readonly route: ActivatedRoute,
    private readonly assetsService: AssetsService,
    private readonly locationsService: LocationsService,
    private readonly categoriesService: AssetCategoriesService,
    readonly authService: AuthService
  ) {}

  ngOnInit(): void {
    this.assetId = Number(this.route.snapshot.paramMap.get('id'));
    this.locationsService.getAll().subscribe((locations) => this.locations.set(locations));
    this.categoriesService.getAll().subscribe((categories) => this.categories.set(categories));
    this.load();
  }

  load(): void {
    this.assetsService.getById(this.assetId).subscribe((asset) => {
      this.asset.set(asset);
      this.resetEditModel(asset);
    });

    this.assetsService.getQrCodeImage(this.assetId).subscribe((blob) => {
      this.qrImageUrl.set(URL.createObjectURL(blob));
    });
  }

  resetEditModel(asset: Asset): void {
    this.editModel = {
      name: asset.name,
      manufacturer: asset.manufacturer ?? '',
      modelNumber: asset.modelNumber ?? '',
      serialNumber: asset.serialNumber ?? '',
      status: asset.status,
      locationId: asset.locationId,
      assetCategoryId: asset.assetCategoryId
    };
  }

  startEdit(): void {
    this.editing.set(true);
  }

  save(): void {
    this.assetsService
      .update(this.assetId, {
        name: this.editModel.name,
        manufacturer: this.editModel.manufacturer || null,
        modelNumber: this.editModel.modelNumber || null,
        serialNumber: this.editModel.serialNumber || null,
        purchaseDate: null,
        status: this.editModel.status,
        locationId: this.editModel.locationId,
        assetCategoryId: this.editModel.assetCategoryId
      })
      .subscribe(() => {
        this.editing.set(false);
        this.load();
      });
  }

  downloadQr(): void {
    const asset = this.asset();
    const url = this.qrImageUrl();
    if (!asset || !url) return;

    const link = document.createElement('a');
    link.href = url;
    link.download = `${asset.code}-qr.png`;
    link.click();
  }
}
