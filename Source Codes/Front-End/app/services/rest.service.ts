import { Injectable } from '@angular/core';

@Injectable()
export class RestService {
	
	private BASE_URL: string = "http://localhost:53753/api/";
	private keyName: string = "API_KEY";
	private keyValue: string = "mRnXX5YAvjxlKTOzBLOptmEAbgBnAHUAbABhAHIAagBzADIAcwBoAG8AcABwAGkAbgBnAGMAYQByAHQA";

	baseURLKey(serviceName: string, methodName: string): string {
        return this.BASE_URL + serviceName + "/" + methodName;
    }

    baseURLNoKey(serviceName: string, methodName: string): string {
        return this.BASE_URL + serviceName + "/" + methodName;
    }

    X_API_Key(): string {
        return "?" + this.keyName + "=" + this.keyValue;
    }
	
	getKeyValue() {
		return this.keyValue;
	}
    
    getKeyName() {
		return this.keyName;
	}
	
}