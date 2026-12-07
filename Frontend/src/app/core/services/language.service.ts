import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

const LANGUAGE_KEY = 'mh_language';
const RTL_LANGUAGES = ['ar'];

@Injectable({ providedIn: 'root' })
export class LanguageService {
  constructor(private readonly translate: TranslateService) {
    this.translate.addLangs(['ar', 'en']);
  }

  init(): void {
    this.apply(localStorage.getItem(LANGUAGE_KEY) ?? 'ar');
  }

  apply(language: string): void {
    this.translate.use(language);
    localStorage.setItem(LANGUAGE_KEY, language);
    document.documentElement.lang = language;
    document.documentElement.dir = RTL_LANGUAGES.includes(language) ? 'rtl' : 'ltr';
  }

  get current(): string {
    return this.translate.currentLang() || localStorage.getItem(LANGUAGE_KEY) || 'ar';
  }
}
