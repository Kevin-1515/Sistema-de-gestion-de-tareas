import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { User } from '../models/user.model';


@Injectable({
    providedIn: 'root'
})

export class UserService {
    private baseUrl = 'http://localhost:5076/api/user';

    constructor(private http: HttpClient){}

    register(user: User): Observable<User> {
        return this.http.post<User>('${this.baseUrl}/register', user);
    }

    login(user: User): Observable<any>{
        return this.http.post<any>('${this.baseUrl}/login', user);
    }
}