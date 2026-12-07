import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { AssetsService } from '../../core/services/assets.service';
import { LocationsService } from '../../core/services/locations.service';
import { AssetCategoriesService } from '../../core/services/asset-categories.service';
import { Asset } from '../../core/models/asset.models';
import { Location, AssetCategory } from '../../core/models/master-data.models';
import { AuthService } from '../../core/services/auth.service';
import { assetStatusClass } from '../../shared/ui/badge-classes';

@Component({
  selector: 'app-asset-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, TranslatePipe],
  templateUrl: './asset-list.component.html',
  styleUrl: './asset-list.component.scss'
})
export class AssetListComponent implements OnInit {
  readonly assets = signal<Asset[]>([]);
  readonly locations = signal<Location[]>([]);
  readonly categories = signal<AssetCategory[]>([]);
  readonly showForm = signal(false);
  readonly query = signal('');
  readonly categoryFilter = signal<number | null>(null);
  readonly statusClass = assetStatusClass;

  readonly filtered = computed(() => {
    const q = this.query().trim().toLowerCase();
    const category = this.categoryFilter();
    return this.assets().filter(
      (a) =>
        (category === null || a.assetCategoryId === category) &&
        (!q || a.name.toLowerCase().includes(q) || a.code.toLowerCase().includes(q))
    );
  });

  name = '';
  code = '';
  manufacturer = '';
  locationId: number | null = null;
  assetCategoryId: number | null = null;

  constructor(
    private readonly assetsService: AssetsService,
    private readonly locationsService: LocationsService,
    private readonly categoriesService: AssetCategoriesService,
    readonly authService: AuthService
  ) {}

  ngOnInit(): void {
    this.locationsService.getAll().subscribe((locations) => this.locations.set(locations));
    this.categoriesService.getAll().subscribe((categories) => this.categories.set(categories));
    this.load();
  }

  load(): void {
    this.assetsService.getAll().subscribe((assets) => this.assets.set(assets));
  }

  startAdd(): void {
    this.name = '';
    this.code = '';
    this.manufacturer = '';
    this.locationId = this.locations()[0]?.id ?? null;
    this.assetCategoryId = this.categories()[0]?.id ?? null;
    this.showForm.set(true);
  }

  save(): void {
    if (!this.locationId || !this.assetCategoryId) return;

    this.assetsService
      .create({
        name: this.name,
        code: this.code,
        manufacturer: this.manufacturer || null,
        modelNumber: null,
        serialNumber: null,
        purchaseDate: null,
        locationId: this.locationId,
        assetCategoryId: this.assetCategoryId
      })
      .subscribe(() => {
        this.showForm.set(false);
        this.load();
      });
  }
}
