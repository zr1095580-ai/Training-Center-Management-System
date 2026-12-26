export interface Student { id:number; name:string; email:string; age:number; major:string; phone:string; }
export interface Instructor { id:number; name:string; email:string; specialization:string; }
export interface Course { id:number; title:string; description:string; capacity:number; startDate:string; endDate:string; instructorId:number|null; instructorName?:string|null; registeredStudentCount?:number; }
export interface Enrollment { id:number; studentId:number; courseId:number; enrollmentDate:string; status:string; }
export interface StudentCourse { id:number; courseId:number; title:string; status:string; }
export interface CourseStudent { id:number; studentId:number; name:string; status:string; }
export interface Credentials { email:string; password:string; }
export interface AuthResponse { token:string; expiration:string; }
