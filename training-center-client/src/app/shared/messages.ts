import {Component,input} from '@angular/core';
@Component({selector:'app-loading',template:`<p class="notice">Loading…</p>`}) export class LoadingMessage{}
@Component({selector:'app-error',template:`<p class="error" role="alert">{{message()}}</p>`}) export class ErrorMessage{message=input.required<string>();}
@Component({selector:'app-empty',template:`<p class="notice">No records found.</p>`}) export class EmptyMessage{}
