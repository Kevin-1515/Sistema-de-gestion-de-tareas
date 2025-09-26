import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TaskItem } from '../models/task.model';


@Injectable({
    providedIn: 'root'
})

export class TaskService {
    private baseUrl ='http://localhost:5079/api/task';
    constructor(private http: HttpClient){}

    private getHeaders(token: string) {
        return {headers: new HttpHeaders({'Authorization': 'bearer ${token}'})};
    }

    getTasks(userId: number, token: string): Observable<TaskItem[]> {
    return this.http.get<TaskItem[]>(`${this.baseUrl}/${userId}`, this.getHeaders(token));
    }

    createTask(userId: number, task: TaskItem, token: string): Observable<TaskItem> {
    return this.http.post<TaskItem>(`${this.baseUrl}/${userId}`, task, this.getHeaders(token));
    }

    updateTask(userId: number, taskId: number, task: TaskItem, token: string): Observable<TaskItem> {
    return this.http.put<TaskItem>(`${this.baseUrl}/${userId}/${taskId}`, task, this.getHeaders(token));
    }

    deleteTask(userId: number, taskId: number, token: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${userId}/${taskId}`, this.getHeaders(token));
    }

    
}