"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
var __metadata = (this && this.__metadata) || function (k, v) {
    if (typeof Reflect === "object" && typeof Reflect.metadata === "function") return Reflect.metadata(k, v);
};
var core_1 = require("@angular/core");
var router_1 = require("@angular/router");
var platform_browser_1 = require("@angular/platform-browser");
var brand_service_1 = require("./services/brand.service");
var product_service_1 = require("./services/product.service");
var category_service_1 = require("./services/category.service");
var cart_service_1 = require("./services/cart.service");
var account_service_1 = require("./services/account.service");
var setting_service_1 = require("./services/setting.service");
var theme_service_1 = require("./services/theme.service");
var $ = require("jquery");
window['$'] = window['jQuery'] = $;
var AppComponent = (function () {
    function AppComponent(elementRef, categoryService, brandService, productService, router, cartService, accountService, settingService, title, themeService) {
        this.elementRef = elementRef;
        this.categoryService = categoryService;
        this.brandService = brandService;
        this.productService = productService;
        this.router = router;
        this.cartService = cartService;
        this.accountService = accountService;
        this.settingService = settingService;
        this.title = title;
        this.themeService = themeService;
        this.categories = {};
        this.brands = {};
        this.cartInfo = cartService.cartInfo;
        if (sessionStorage.getItem('username') != null) {
            accountService.userInfo.username = sessionStorage.getItem('username');
        }
        this.userInfo = accountService.userInfo;
    }
    AppComponent.prototype.ngOnInit = function () {
        var _this = this;
        this.categoryService.findAllLevel().subscribe(function (data) { return _this.categories = data; });
        this.brandService.findAll().subscribe(function (data) { return _this.brands = data; });
        this.settingService.find('path_logo').subscribe(function (data) {
            console.log(data);
            _this.logo = data.value;
        });
        this.settingService.find('app_name').subscribe(function (data) {
            _this.title.setTitle(data.value);
        });
    };
    AppComponent.prototype.logout = function () {
        this.accountService.userInfo.username = '';
        if (sessionStorage.getItem('username') != null) {
            sessionStorage.removeItem('username');
        }
        this.router.navigate(['/login']);
    };
    AppComponent.prototype.ngAfterViewInit = function () {
        var _this = this;
        var cssFiles = [
            "./app/assets/css/bootstrap.min.css",
            "./app/assets/css/font-awesome.min.css",
            "./app/assets/css/prettyPhoto.css",
            "./app/assets/css/price-range.css",
            "./app/assets/css/animate.css",
            "./app/assets/css/main.css?v=dm1",
            "./app/assets/css/responsive.css"
        ];
        cssFiles.forEach(function (href) {
            var link = document.createElement("link");
            link.type = "text/css";
            link.rel = "stylesheet";
            link.href = href;
            document.head.appendChild(link);
        });
        var jsFiles = [
            "./app/assets/js/jquery.js",
            "./app/assets/js/bootstrap.min.js",
            "./app/assets/js/jquery.scrollUp.min.js",
            "./app/assets/js/price-range.js",
            "./app/assets/js/jquery.prettyPhoto.js"
        ];
        jsFiles.forEach(function (src) {
            var script = document.createElement("script");
            script.type = "text/javascript";
            script.src = src;
            _this.elementRef.nativeElement.appendChild(script);
        });
        setTimeout(function () { return _this.themeService.setTheme(_this.themeService.theme); }, 0);
    };
    AppComponent.prototype.search = function () {
        this.router.navigate(['/search', { keyword: this.keyword }]);
    };
    AppComponent.prototype.toggleTheme = function () {
        this.themeService.toggle();
    };
    return AppComponent;
}());
AppComponent = __decorate([
    core_1.Component({
        moduleId: module.id,
        selector: 'app',
        templateUrl: 'template.component.html',
        providers: [platform_browser_1.Title]
    }),
    __metadata("design:paramtypes", [core_1.ElementRef,
        category_service_1.CategoryService,
        brand_service_1.BrandService,
        product_service_1.ProductService,
        router_1.Router,
        cart_service_1.CartService,
        account_service_1.AccountService,
        setting_service_1.SettingService,
        platform_browser_1.Title,
        theme_service_1.ThemeService])
], AppComponent);
exports.AppComponent = AppComponent;
//# sourceMappingURL=app.component.js.map