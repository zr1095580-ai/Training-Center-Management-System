import {Component} from '@angular/core';import {RouterOutlet} from '@angular/router';import {Navbar} from './shared/navbar';
@Component({selector:'app-root',imports:[Navbar,RouterOutlet],template:`<app-navbar/><main><router-outlet/></main><footer>Training Center Management System</footer>`}) export class App{}
