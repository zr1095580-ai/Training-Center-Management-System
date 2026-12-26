import {Routes,RouterLink} from '@angular/router';import {Component} from '@angular/core';
import {StudentList} from './features/students/student-list';
import {StudentForm} from './features/students/student-form';
import {StudentDetails} from './features/students/student-details';
import {InstructorList} from './features/instructors/instructor-list';
import {InstructorForm} from './features/instructors/instructor-form';
import {CourseList} from './features/courses/course-list';
import {CourseForm} from './features/courses/course-form';
import {CourseDetails} from './features/courses/course-details';
import {AuthPage} from './features/auth/auth-page';import {EnrollmentForm} from './features/enrollments/enrollment-form';
@Component({imports:[RouterLink],template:`<h1>Page not found</h1><a routerLink="/">Return home</a>`}) export class NotFound{}
export const routes:Routes=[{path:'',redirectTo:'students',pathMatch:'full'},{path:'students',component:StudentList},{path:'students/new',component:StudentForm},{path:'students/:id/edit',component:StudentForm},{path:'students/:id',component:StudentDetails},{path:'instructors',component:InstructorList},{path:'instructors/new',component:InstructorForm},{path:'instructors/:id/edit',component:InstructorForm},{path:'courses',component:CourseList},{path:'courses/new',component:CourseForm},{path:'courses/:id/edit',component:CourseForm},{path:'courses/:id',component:CourseDetails},{path:'login',component:AuthPage},{path:'register',component:AuthPage,data:{register:true}},{path:'enrollments/new',component:EnrollmentForm},{path:'**',component:NotFound}];
