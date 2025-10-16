import { Injectable } from '@angular/core';

type Theme = 'light' | 'dark';
const THEME_KEY = 'app_theme';

@Injectable()
export class ThemeService {
  private current: Theme = 'light';

  constructor() {
    const saved = (typeof localStorage !== 'undefined' && localStorage.getItem(THEME_KEY)) as Theme | null;
    if (saved === 'dark' || saved === 'light') {
      this.current = saved;
    }
    this.apply(this.current);
  }

  get theme(): Theme {
    return this.current;
  }

  setTheme(next: Theme): void {
    if (next !== 'light' && next !== 'dark') return;
    this.current = next;
    if (typeof localStorage !== 'undefined') localStorage.setItem(THEME_KEY, next);
    this.apply(next);
  }

  toggle(): void {
    this.setTheme(this.current === 'dark' ? 'light' : 'dark');
  }

  private apply(theme: Theme): void {
    const root = document.documentElement; // <html>
    root.setAttribute('data-theme', theme);
  }
}
