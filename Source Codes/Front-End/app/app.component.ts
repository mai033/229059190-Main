import { Component, ElementRef, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Title } from "@angular/platform-browser";

import { Category } from './entities/category.entities';
import { Product } from './entities/product.entities';
import { BrandService } from './services/brand.service';
import { ProductService } from './services/product.service';
import { CategoryService } from './services/category.service';
import { CartService } from './services/cart.service';
import { AccountService } from './services/account.service';
import { SettingService } from './services/setting.service';
import { CartInfo } from './entities/cartinfo.entities';
import { UserInfo } from './entities/userinfo.entities';
import { ThemeService } from './services/theme.service'; 

import * as $ from 'jquery';
window['$'] = window['jQuery'] = $;

@Component({
  moduleId: module.id,
  selector: 'app',
  templateUrl: 'template.component.html',
  providers: [Title]
})
export class AppComponent implements OnInit {

  categories = {};
  brands = {};
  keyword: string;
  products: Product[];
  sub: any;
  cartInfo: CartInfo;
  userInfo: UserInfo;
  logo: string;

  constructor(
    private elementRef: ElementRef,
    private categoryService: CategoryService,
    private brandService: BrandService,
    private productService: ProductService,
    private router: Router,
    private cartService: CartService,
    private accountService: AccountService,
    private settingService: SettingService,
    private title: Title,
    public themeService: ThemeService 
  ) {
    this.cartInfo = cartService.cartInfo;
    if (sessionStorage.getItem('username') != null) {
      accountService.userInfo.username = sessionStorage.getItem('username');
    }
    this.userInfo = accountService.userInfo;
  }

  ngOnInit() {
    this.categoryService.findAllLevel().subscribe(data => this.categories = data);
    this.brandService.findAll().subscribe(data => this.brands = data);
    this.settingService.find('path_logo').subscribe(data => {
      console.log(data);
      this.logo = data.value;
    });
    this.settingService.find('app_name').subscribe(data => {
      this.title.setTitle(data.value);
    });
  }

  logout() {
    this.accountService.userInfo.username = '';
    if (sessionStorage.getItem('username') != null) {
      sessionStorage.removeItem('username');
    }
    this.router.navigate(['/login']);
  }

  ngAfterViewInit() {
	const cssFiles = [
	  "./app/assets/css/bootstrap.min.css",
	  "./app/assets/css/font-awesome.min.css",
	  "./app/assets/css/prettyPhoto.css",
	  "./app/assets/css/price-range.css",
	  "./app/assets/css/animate.css",
	  "./app/assets/css/main.css?v=dm1",     
	  "./app/assets/css/responsive.css"
	];
  
	cssFiles.forEach(href => {
	  const link = document.createElement("link");
	  link.type = "text/css";
	  link.rel = "stylesheet";
	  link.href = href;
	  document.head.appendChild(link);
	});
  
	const jsFiles = [
	  "./app/assets/js/jquery.js",
	  "./app/assets/js/bootstrap.min.js",
	  "./app/assets/js/jquery.scrollUp.min.js",
	  "./app/assets/js/price-range.js",
	  "./app/assets/js/jquery.prettyPhoto.js"
	];
	jsFiles.forEach(src => {
	  const script = document.createElement("script");
	  script.type = "text/javascript";
	  script.src = src;
	  this.elementRef.nativeElement.appendChild(script);
	});
  
	setTimeout(() => this.themeService.setTheme(this.themeService.theme), 0);
  }
  

  search(): void {
    this.router.navigate(['/search', { keyword: this.keyword }]);
  }

  toggleTheme(): void {
    this.themeService.toggle();
  }
}


