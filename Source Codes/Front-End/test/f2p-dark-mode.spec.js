"use strict";
var theme_service_1 = require("../app/services/theme.service");
var app_component_1 = require("../app/app.component");
// Minimal stubs/mocks for AppComponent constructor:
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
    CategoryServiceStub.prototype.findAllLevel = function () { return new ObservableStub([]); };
    return CategoryServiceStub;
}());
var BrandServiceStub = (function () {
    function BrandServiceStub() {
    }
    BrandServiceStub.prototype.findAll = function () { return new ObservableStub([]); };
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
    }
    TitleStub.prototype.setTitle = function (_) { };
    return TitleStub;
}());
describe('Dark Mode - F2P Tests', function () {
    var storageKey = 'app_theme';
    beforeEach(function () {
        // reset DOM attribute + storage between tests
        document.documentElement.removeAttribute('data-theme');
        localStorage.removeItem(storageKey);
    });
    it('ThemeService.setTheme("dark") sets html[data-theme=dark] and persists', function () {
        var svc = new theme_service_1.ThemeService();
        svc.setTheme('dark');
        expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
        expect(localStorage.getItem(storageKey)).toBe('dark');
        expect(svc.theme).toBe('dark');
    });
    it('ThemeService.toggle() flips light<->dark', function () {
        var svc = new theme_service_1.ThemeService(); // constructor applies saved/default theme
        // default is light unless saved
        expect(svc.theme).toBe('light');
        svc.toggle();
        expect(svc.theme).toBe('dark');
        expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
        svc.toggle();
        expect(svc.theme).toBe('light');
        expect(document.documentElement.getAttribute('data-theme')).toBe('light');
    });
    it('ThemeService constructor re-applies previously saved theme', function () {
        localStorage.setItem(storageKey, 'dark');
        var fresh = new theme_service_1.ThemeService();
        expect(fresh.theme).toBe('dark');
        expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
    });
    it('AppComponent.toggleTheme() delegates to ThemeService', function () {
        var svc = new theme_service_1.ThemeService();
        spyOn(svc, 'toggle').and.callThrough();
        var cmp = new app_component_1.AppComponent(new ElementRefMock(), new CategoryServiceStub(), new BrandServiceStub(), new ProductServiceStub(), new RouterStub(), new CartServiceStub(), new AccountServiceStub(), new SettingServiceStub(), new TitleStub(), svc);
        // Start from light
        expect(svc.theme).toBe('light');
        // Call the public method the template uses
        cmp.toggleTheme();
        expect(svc.toggle).toHaveBeenCalled();
        expect(svc.theme).toBe('dark');
        expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
    });
});
//# sourceMappingURL=f2p-dark-mode.spec.js.map