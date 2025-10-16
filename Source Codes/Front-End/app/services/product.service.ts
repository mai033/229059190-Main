import { Injectable } from '@angular/core';
import { Http, Response, Headers, Request, RequestOptions } from '@angular/http';
import 'rxjs/add/operator/map';

import { RestService } from './rest.service';

@Injectable()
export class ProductService {
	
	constructor (
		private http: Http,
		public restService: RestService
	) {}
	
	latest() {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('product', 'find_latest'), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
    
    featured() {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('product', 'find_featured'), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
	mostViewed() {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('product', 'find_most_viewed'), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
	bestSeller() {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('product', 'find_best_seller'), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
	findByCategory(categoryId: any) {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('product', 'search_by_category_id/' + categoryId), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
	findByBrand(brandId: any) {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('product', 'search_by_brand_id/' + brandId), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
	find(id: any) {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('product', 'find_by_id/' + id), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
	findRelated(categoryId: any, productId: any) {
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('product', 'search_related_by_category_id/' + productId), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
	search(keyword: string) {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('product', 'search/' + keyword), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
	
}