import { TaskItem } from "./task.model";

export interface User{
    id: number;
    username: string;
    password: string;
    email: string;
    tasks: TaskItem[];
}