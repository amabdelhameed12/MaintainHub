import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { SitesService } from '../../core/services/sites.service';
import { Site } from '../../core/models/master-data.models';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-site-list',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './site-list.component.html'
})
export class SiteListComponent implements OnInit {
  readonly sites = signal<Site[]>([]);
  readonly showForm = signal(false);
  readonly editingId = signal<number | null>(null);

  name = '';
  address = '';

  constructor(private readonly sitesService: SitesService, readonly authService: AuthService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.sitesService.getAll().subscribe((sites) => this.sites.set(sites));
  }

  startAdd(): void {
    this.editingId.set(null);
    this.name = '';
    this.address = '';
    this.showForm.set(true);
  }

  startEdit(site: Site): void {
    this.editingId.set(site.id);
    this.name = site.name;
    this.address = site.address ?? '';
    this.showForm.set(true);
  }

  save(): void {
    const request = { name: this.name, address: this.address || null };
    const id = this.editingId();

    const obs = id ? this.sitesService.update(id, request) : this.sitesService.create(request);
    obs.subscribe(() => {
      this.showForm.set(false);
      this.load();
    });
  }

  remove(site: Site): void {
    if (!confirm('common.confirmDelete')) return;
    this.sitesService.delete(site.id).subscribe(() => this.load());
  }
}
