import { Injectable } from '@angular/core';
import { Http, Response, Headers, Request, RequestOptions } from '@angular/http';
import 'rxjs/add/operator/map';

import { UserInfo } from '../entities/userinfo.entities';

import { RestService } from './rest.service';


@Injectable()
export class AccountService {
	
    userInfo: UserInfo = { username : ''};
    
	constructor (
		private http: Http,
		public restService: RestService
	) {}
	
    create(param: any) {	
		let headers = new Headers();
        headers.append('Content-Type', 'application/json');
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		let body = JSON.stringify(param);
		return this.http.post(this.restService.baseURLKey('account', 'signup'), body, {
                    headers: headers
                }).map((res:Response) => res.json());	
	}
	
	login(username: string, password: string) {	
		let headers = new Headers();
        headers.append('Content-Type', 'application/json');
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		let body = JSON.stringify({username: username, password: password});
		return this.http.post(this.restService.baseURLKey('account', 'login'), body, {
                    headers: headers
                }).map((res:Response) => res.json());	
	}
    
    profile(username: string) {	
        let headers = new Headers();
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		return this.http.get(this.restService.baseURLKey('account', 'profile/' + username), {
                    headers: headers
                }).map((res:Response) => res.json());		
	}
    
    saveProfile(param: any) {	
		let headers = new Headers();
        headers.append('Content-Type', 'application/json');
        headers.append(this.restService.getKeyName(), this.restService.getKeyValue());
		let body = JSON.stringify(param);
		return this.http.post(this.restService.baseURLKey('account', 'profile'), body, {
                    headers: headers
                }).map((res:Response) => res.json());	
	}
	
	updateLoginedToTemplate(username: string){
		this.userInfo.username = username;
	}
	
}