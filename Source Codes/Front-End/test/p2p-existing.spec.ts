// test/p2p-existing.spec.ts
import { AppComponent } from '../app/app.component';
import { ThemeService } from '../app/services/theme.service';

class ElementRefMock { nativeElement = { appendChild: (_: any) => {} }; }
class ObservableStub<T> {
  constructor(private v: T) {}
  subscribe(fn: (x: T) => void) { fn(this.v); }
}
class CategoryServiceStub { findAllLevel() { return new ObservableStub<any[]>([{ id: 1, name: 'Cat', subcategories: [] }]); } }
class BrandServiceStub    { findAll()      { return new ObservableStub<any[]>([{ id: 1, name: 'Brand' }]); } }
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
class TitleStub           { setTitle = jasmine.createSpy('setTitle'); }

describe('Existing Functionality - P2P', () => {
  it('search() routes with keyword intact', () => {
    const router = new RouterStub();
    const cmp = new AppComponent(
      new ElementRefMock() as any,
      new CategoryServiceStub() as any,
      new BrandServiceStub() as any,
      new ProductServiceStub() as any,
      router as any,
      new CartServiceStub() as any,
      new AccountServiceStub() as any,
      new SettingServiceStub() as any,
      new TitleStub() as any,
      new ThemeService()
    );

    (cmp as any).keyword = 'laptop';
    cmp.search();
    expect(router.navigate).toHaveBeenCalledWith(['/search', { keyword: 'laptop' }]);
  });

  it('logout() clears session username and navigates to /login', () => {
    const router = new RouterStub();
    const account = new AccountServiceStub();
    account.userInfo.username = 'alice';
    sessionStorage.setItem('username', 'alice');

    const cmp = new AppComponent(
      new ElementRefMock() as any,
      new CategoryServiceStub() as any,
      new BrandServiceStub() as any,
      new ProductServiceStub() as any,
      router as any,
      new CartServiceStub() as any,
      account as any,
      new SettingServiceStub() as any,
      new TitleStub() as any,
      new ThemeService()
    );

    cmp.logout();

    expect(account.userInfo.username).toBe('');
    expect(sessionStorage.getItem('username')).toBeNull();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });

  it('ngOnInit() fetches categories, brands, logo, and sets title without errors', () => {
    const title = new TitleStub();
    const cmp = new AppComponent(
      new ElementRefMock() as any,
      new CategoryServiceStub() as any,
      new BrandServiceStub() as any,
      new ProductServiceStub() as any,
      new RouterStub() as any,
      new CartServiceStub() as any,
      new AccountServiceStub() as any,
      new SettingServiceStub() as any,
      title as any,
      new ThemeService()
    );

    // Should not throw
    expect(() => cmp.ngOnInit()).not.toThrow();
    // values set via stubs
    expect((cmp as any).logo).toBe('assets/logo.png');
    expect(title.setTitle).toHaveBeenCalledWith('Shop');
  });
});
