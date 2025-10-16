import { ThemeService } from '../app/services/theme.service';
import { AppComponent } from '../app/app.component';

// Minimal stubs/mocks for AppComponent constructor:
class ElementRefMock { nativeElement = { appendChild: (_: any) => {} }; }
class ObservableStub<T> {
  constructor(private v: T) {}
  subscribe(fn: (x: T) => void) { fn(this.v); }
}
class CategoryServiceStub { findAllLevel() { return new ObservableStub<any[]>([]); } }
class BrandServiceStub    { findAll()      { return new ObservableStub<any[]>([]); } }
class ProductServiceStub  {}
class RouterStub          { navigate = jasmine.createSpy('navigate'); }
class CartServiceStub     { cartInfo = { total: 0, total_items: 0 }; }
class AccountServiceStub  { userInfo = { username: '' }; }
class SettingServiceStub  {
  find(key: string) {
    const val = key === 'path_logo' ? { value: 'assets/logo.png' }
              : key === 'app_name'  ? { value: 'Shop' }
              : { value: '' };
    return new ObservableStub(val);
  }
}
class TitleStub           { setTitle(_: string) {} }

describe('Dark Mode - F2P Tests', () => {
  const storageKey = 'app_theme';

  beforeEach(() => {
    // reset DOM attribute + storage between tests
    document.documentElement.removeAttribute('data-theme');
    localStorage.removeItem(storageKey);
  });

  it('ThemeService.setTheme("dark") sets html[data-theme=dark] and persists', () => {
    const svc = new ThemeService();
    svc.setTheme('dark');

    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
    expect(localStorage.getItem(storageKey)).toBe('dark');
    expect(svc.theme).toBe('dark');
  });

  it('ThemeService.toggle() flips light<->dark', () => {
    const svc = new ThemeService(); // constructor applies saved/default theme
    // default is light unless saved
    expect(svc.theme).toBe('light');

    svc.toggle();
    expect(svc.theme).toBe('dark');
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');

    svc.toggle();
    expect(svc.theme).toBe('light');
    expect(document.documentElement.getAttribute('data-theme')).toBe('light');
  });

  it('ThemeService constructor re-applies previously saved theme', () => {
    localStorage.setItem(storageKey, 'dark');
    const fresh = new ThemeService();
    expect(fresh.theme).toBe('dark');
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
  });

  it('AppComponent.toggleTheme() delegates to ThemeService', () => {
    const svc = new ThemeService();
    spyOn(svc, 'toggle').and.callThrough();

    const cmp = new AppComponent(
      new ElementRefMock() as any,
      new CategoryServiceStub() as any,
      new BrandServiceStub() as any,
      new ProductServiceStub() as any,
      new RouterStub() as any,
      new CartServiceStub() as any,
      new AccountServiceStub() as any,
      new SettingServiceStub() as any,
      new TitleStub() as any,
      svc
    );

    // Start from light
    expect(svc.theme).toBe('light');

    // Call the public method the template uses
    cmp.toggleTheme();

    expect(svc.toggle).toHaveBeenCalled();
    expect(svc.theme).toBe('dark');
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
  });
});
