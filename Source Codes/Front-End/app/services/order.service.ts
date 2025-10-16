import { Injectable } from '@angular/core';
import { Http, Response, Headers, Request, RequestOptions } from '@angular/http';
import 'rxjs/add/operator/map';

import { RestService } from './rest.service';

@Injectable()
export class OrderService {
	
	constructor (
		private http: Http,
		public restService: RestService
	) {}
	
	create(param: any) {	
		let headers = new Headers();
        headers.append('Content-Type', 'application/json');
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		let body = JSON.stringify(param);
		return this.http.post(this.restService.baseURLKey('order', 'create'), body, {
                    headers: headers
                });	
	}
    
    findByUsername(username: string) {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('order', 'findByUsername/' + username), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
    
    find(id: number) {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('order', 'find/' + id), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
    
    sum(id: string) {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('order', 'sum/' + id), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
}