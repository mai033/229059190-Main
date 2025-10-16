import { Injectable } from '@angular/core';
import { Http, Response, Headers } from '@angular/http';
import 'rxjs/add/operator/map';

import { RestService } from './rest.service';

@Injectable()
export class SettingService {
	
	constructor (
		private http: Http,
		public restService: RestService
	) {}
	
	find(key: string) {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('setting', 'find_by_key/' + key), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
	
	
	
}