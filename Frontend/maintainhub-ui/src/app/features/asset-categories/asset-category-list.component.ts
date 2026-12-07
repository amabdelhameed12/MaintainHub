import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { AssetCategoriesService } from '../../core/services/asset-categories.service';
import { AssetCategory } from '../../core/models/master-data.models';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-asset-category-list',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './asset-category-list.component.html'
})
export class AssetCategoryListComponent implements OnInit {
  readonly categories = signal<AssetCategory[]>([]);
  readonly showForm = signal(false);
  readonly editingId = signal<number | null>(null);

  name = '';

  constructor(private readonly categoriesService: AssetCategoriesService, readonly authService: AuthService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.categoriesService.getAll().subscribe((categories) => this.categories.set(categories));
  }

  startAdd(): void {
    this.editingId.set(null);
    this.name = '';
    this.showForm.set(true);
  }

  startEdit(category: AssetCategory): void {
    this.editingId.set(category.id);
    this.name = category.name;
    this.showForm.set(true);
  }

  save(): void {
    const request = { name: this.name };
    const id = this.editingId();

    const obs = id ? this.categoriesService.update(id, request) : this.categoriesService.create(request);
    obs.subscribe(() => {
      this.showForm.set(false);
      this.load();
    });
  }

  remove(category: AssetCategory): void {
    if (!confirm('common.confirmDelete')) return;
    this.categoriesService.delete(category.id).subscribe(() => this.load());
  }
}
