# Training Center Management System
Full-stack coursework: ASP.NET Core Web API (.NET 10), EF Core Code First / SQLite, Angular 20 standalone components and plain CSS.

## Run locally
Install .NET 10 SDK and Node.js 22.12+ (with npm). Open two terminals in the repository.

Backend:
```sh
cd TrainingCenter.Api
dotnet restore
dotnet run
```
The initial EF migration is applied on startup. API: http://localhost:5000 ; OpenAPI: http://localhost:5000/openapi/v1.json . SQLite is selected because section 9 explicitly mentions it; no database server is needed. Database starts empty.

Frontend:
```sh
cd training-center-client
npm install
npm start
```
Open http://localhost:4200. Register and log in, create students, instructors and courses, then enroll students. Public reads remain accessible without login. The development JWT key is not for production.

## Design
Student and Course have many Enrollments; Instructor has many Courses (nullable InstructorId); User is a separate authentication entity. Cancelled enrollments are retained. Capacity counts non-cancelled enrollments. Linked records cannot be deleted. Controllers use request DTOs and manual mapping; services handle enrollment and authentication. Angular services send JWT for writes; reactive forms and signals manage local state. No roles or admin dashboard.

## Verification
See QA/QA-report.md and QA/TrainingCenter.postman_collection.json. Import the collection into Postman, run the requests in sequence against a fresh local database and capture actual screenshots. Runtime results have not been verified in the authoring environment; do not mark tests Passed until run. Do not commit node_modules, bin, obj or database files.
