import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { LocationsService } from '../../core/services/locations.service';
import { SitesService } from '../../core/services/sites.service';
import { Location, Site } from '../../core/models/master-data.models';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-location-list',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './location-list.component.html'
})
export class LocationListComponent implements OnInit {
  readonly locations = signal<Location[]>([]);
  readonly sites = signal<Site[]>([]);
  readonly showForm = signal(false);
  readonly editingId = signal<number | null>(null);

  name = '';
  floor = '';
  siteId: number | null = null;

  constructor(
    private readonly locationsService: LocationsService,
    private readonly sitesService: SitesService,
    readonly authService: AuthService
  ) {}

  ngOnInit(): void {
    this.sitesService.getAll().subscribe((sites) => this.sites.set(sites));
    this.load();
  }

  load(): void {
    this.locationsService.getAll().subscribe((locations) => this.locations.set(locations));
  }

  startAdd(): void {
    this.editingId.set(null);
    this.name = '';
    this.floor = '';
    this.siteId = this.sites()[0]?.id ?? null;
    this.showForm.set(true);
  }

  startEdit(location: Location): void {
    this.editingId.set(location.id);
    this.name = location.name;
    this.floor = location.floor ?? '';
    this.siteId = location.siteId;
    this.showForm.set(true);
  }

  save(): void {
    if (!this.siteId) return;
    const request = { name: this.name, floor: this.floor || null, siteId: this.siteId };
    const id = this.editingId();

    const obs = id ? this.locationsService.update(id, request) : this.locationsService.create(request);
    obs.subscribe(() => {
      this.showForm.set(false);
      this.load();
    });
  }

  remove(location: Location): void {
    if (!confirm('common.confirmDelete')) return;
    this.locationsService.delete(location.id).subscribe(() => this.load());
  }
}
