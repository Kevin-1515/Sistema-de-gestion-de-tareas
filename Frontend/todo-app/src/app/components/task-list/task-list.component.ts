import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [],
  templateUrl: './task-list.component.html',
  styleUrls: ['./task-list.component.css']
})
export class TaskListComponent implements OnInit {
  tasks: any[] = [];
  newTask = { title: '', description: '', dueDate: '' };
  userId: number = 0;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    const storedUserId = localStorage.getItem('userId');
    if (storedUserId) {
      this.userId = +storedUserId;
      this.getTasks();
    }
  }

  getTasks() {
    this.http.get<any[]>(`http://localhost:5079/api/task/${this.userId}`)
      .subscribe({
        next: res => this.tasks = res,
        error: err => console.error('Error al obtener tareas', err)
      });
  }

  createTask() {
    if (!this.newTask.title.trim()) {
      alert('El título es obligatorio');
      return;
    }

    this.http.post(`http://localhost:5079/api/task/${this.userId}`, this.newTask)
      .subscribe({
        next: _ => {
          this.newTask = { title: '', description: '', dueDate: '' };
          this.getTasks();
        },
        error: err => console.error('Error al crear tarea', err)
      });
  }
}