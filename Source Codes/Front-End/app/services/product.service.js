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
var http_1 = require("@angular/http");
require("rxjs/add/operator/map");
var rest_service_1 = require("./rest.service");
var ProductService = (function () {
    function ProductService(http, restService) {
        this.http = http;
        this.restService = restService;
    }
    ProductService.prototype.latest = function () {
        var headers = new http_1.Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
        return this.http.get(this.restService.baseURLKey('product', 'find_latest'), {
            headers: headers
        }).map(function (res) { return res.json(); });
    };
    ProductService.prototype.featured = function () {
        var headers = new http_1.Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
        return this.http.get(this.restService.baseURLKey('product', 'find_featured'), {
            headers: headers
        }).map(function (res) { return res.json(); });
    };
    ProductService.prototype.mostViewed = function () {
        var headers = new http_1.Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
        return this.http.get(this.restService.baseURLKey('product', 'find_most_viewed'), {
            headers: headers
        }).map(function (res) { return res.json(); });
    };
    ProductService.prototype.bestSeller = function () {
        var headers = new http_1.Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
        return this.http.get(this.restService.baseURLKey('product', 'find_best_seller'), {
            headers: headers
        }).map(function (res) { return res.json(); });
    };
    ProductService.prototype.findByCategory = function (categoryId) {
        var headers = new http_1.Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
        return this.http.get(this.restService.baseURLKey('product', 'search_by_category_id/' + categoryId), {
            headers: headers
        }).map(function (res) { return res.json(); });
    };
    ProductService.prototype.findByBrand = function (brandId) {
        var headers = new http_1.Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
        return this.http.get(this.restService.baseURLKey('product', 'search_by_brand_id/' + brandId), {
            headers: headers
        }).map(function (res) { return res.json(); });
    };
    ProductService.prototype.find = function (id) {
        var headers = new http_1.Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
        return this.http.get(this.restService.baseURLKey('product', 'find_by_id/' + id), {
            headers: headers
        }).map(function (res) { return res.json(); });
    };
    ProductService.prototype.findRelated = function (categoryId, productId) {
        var headers = new http_1.Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
        return this.http.get(this.restService.baseURLKey('product', 'search_related_by_category_id/' + productId), {
            headers: headers
        }).map(function (res) { return res.json(); });
    };
    ProductService.prototype.search = function (keyword) {
        var headers = new http_1.Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
        return this.http.get(this.restService.baseURLKey('product', 'search/' + keyword), {
            headers: headers
        }).map(function (res) { return res.json(); });
    };
    return ProductService;
}());
ProductService = __decorate([
    core_1.Injectable(),
    __metadata("design:paramtypes", [http_1.Http,
        rest_service_1.RestService])
], ProductService);
exports.ProductService = ProductService;
//# sourceMappingURL=product.service.js.map