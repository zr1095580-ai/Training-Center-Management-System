import {HttpErrorResponse} from '@angular/common/http';
export const API='http://localhost:5000/api';
export function errorMessage(e:HttpErrorResponse):string {return e.error?.message || (e.status===400?'Invalid data. Check the form.':e.status===401?'Please log in or check your credentials.':e.status===404?'Resource not found.':e.status===409?'Conflicting data.':e.status===0?'Cannot connect to the API.':'Request failed.');}
