"use strict";
// test/p2p-existing.spec.ts
var app_component_1 = require("../app/app.component");
var theme_service_1 = require("../app/services/theme.service");
var ElementRefMock = (function () {
    function ElementRefMock() {
        this.nativeElement = { appendChild: function (_) { } };
    }
    return ElementRefMock;
}());
var ObservableStub = (function () {
    function ObservableStub(v) {
        this.v = v;
    }
    ObservableStub.prototype.subscribe = function (fn) { fn(this.v); };
    return ObservableStub;
}());
var CategoryServiceStub = (function () {
    function CategoryServiceStub() {
    }
    CategoryServiceStub.prototype.findAllLevel = function () { return new ObservableStub([{ id: 1, name: 'Cat', subcategories: [] }]); };
    return CategoryServiceStub;
}());
var BrandServiceStub = (function () {
    function BrandServiceStub() {
    }
    BrandServiceStub.prototype.findAll = function () { return new ObservableStub([{ id: 1, name: 'Brand' }]); };
    return BrandServiceStub;
}());
var ProductServiceStub = (function () {
    function ProductServiceStub() {
    }
    return ProductServiceStub;
}());
var RouterStub = (function () {
    function RouterStub() {
        this.navigate = jasmine.createSpy('navigate');
    }
    return RouterStub;
}());
var CartServiceStub = (function () {
    function CartServiceStub() {
        this.cartInfo = { total: 0, total_items: 0 };
    }
    return CartServiceStub;
}());
var AccountServiceStub = (function () {
    function AccountServiceStub() {
        this.userInfo = { username: '' };
    }
    return AccountServiceStub;
}());
var SettingServiceStub = (function () {
    function SettingServiceStub() {
    }
    SettingServiceStub.prototype.find = function (key) {
        var val = key === 'path_logo' ? { value: 'assets/logo.png' }
            : key === 'app_name' ? { value: 'Shop' }
                : { value: '' };
        return new ObservableStub(val);
    };
    return SettingServiceStub;
}());
var TitleStub = (function () {
    function TitleStub() {
        this.setTitle = jasmine.createSpy('setTitle');
    }
    return TitleStub;
}());
describe('Existing Functionality - P2P', function () {
    it('search() routes with keyword intact', function () {
        var router = new RouterStub();
        var cmp = new app_component_1.AppComponent(new ElementRefMock(), new CategoryServiceStub(), new BrandServiceStub(), new ProductServiceStub(), router, new CartServiceStub(), new AccountServiceStub(), new SettingServiceStub(), new TitleStub(), new theme_service_1.ThemeService());
        cmp.keyword = 'laptop';
        cmp.search();
        expect(router.navigate).toHaveBeenCalledWith(['/search', { keyword: 'laptop' }]);
    });
    it('logout() clears session username and navigates to /login', function () {
        var router = new RouterStub();
        var account = new AccountServiceStub();
        account.userInfo.username = 'alice';
        sessionStorage.setItem('username', 'alice');
        var cmp = new app_component_1.AppComponent(new ElementRefMock(), new CategoryServiceStub(), new BrandServiceStub(), new ProductServiceStub(), router, new CartServiceStub(), account, new SettingServiceStub(), new TitleStub(), new theme_service_1.ThemeService());
        cmp.logout();
        expect(account.userInfo.username).toBe('');
        expect(sessionStorage.getItem('username')).toBeNull();
        expect(router.navigate).toHaveBeenCalledWith(['/login']);
    });
    it('ngOnInit() fetches categories, brands, logo, and sets title without errors', function () {
        var title = new TitleStub();
        var cmp = new app_component_1.AppComponent(new ElementRefMock(), new CategoryServiceStub(), new BrandServiceStub(), new ProductServiceStub(), new RouterStub(), new CartServiceStub(), new AccountServiceStub(), new SettingServiceStub(), title, new theme_service_1.ThemeService());
        // Should not throw
        expect(function () { return cmp.ngOnInit(); }).not.toThrow();
        // values set via stubs
        expect(cmp.logo).toBe('assets/logo.png');
        expect(title.setTitle).toHaveBeenCalledWith('Shop');
    });
});
//# sourceMappingURL=p2p-existing.spec.js.map