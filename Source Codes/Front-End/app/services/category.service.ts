import { Injectable } from '@angular/core';
import { Http, Response, Headers } from '@angular/http';
import 'rxjs/add/operator/map';

import { RestService } from './rest.service';

@Injectable()
export class CategoryService {
	
	constructor (
		private http: Http,
		public restService: RestService
	) {}
	
	findAllLevel() {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('category', 'find_all'), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
	find(id: any) {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('category', 'find_by_id/' + id), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
}