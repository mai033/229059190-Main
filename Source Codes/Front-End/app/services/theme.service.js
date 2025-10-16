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
var THEME_KEY = 'app_theme';
var ThemeService = (function () {
    function ThemeService() {
        this.current = 'light';
        var saved = (typeof localStorage !== 'undefined' && localStorage.getItem(THEME_KEY));
        if (saved === 'dark' || saved === 'light') {
            this.current = saved;
        }
        this.apply(this.current);
    }
    Object.defineProperty(ThemeService.prototype, "theme", {
        get: function () {
            return this.current;
        },
        enumerable: true,
        configurable: true
    });
    ThemeService.prototype.setTheme = function (next) {
        if (next !== 'light' && next !== 'dark')
            return;
        this.current = next;
        if (typeof localStorage !== 'undefined')
            localStorage.setItem(THEME_KEY, next);
        this.apply(next);
    };
    ThemeService.prototype.toggle = function () {
        this.setTheme(this.current === 'dark' ? 'light' : 'dark');
    };
    ThemeService.prototype.apply = function (theme) {
        var root = document.documentElement; // <html>
        root.setAttribute('data-theme', theme);
    };
    return ThemeService;
}());
ThemeService = __decorate([
    core_1.Injectable(),
    __metadata("design:paramtypes", [])
], ThemeService);
exports.ThemeService = ThemeService;
//# sourceMappingURL=theme.service.js.map