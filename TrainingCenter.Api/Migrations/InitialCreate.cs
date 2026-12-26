using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace TrainingCenter.Api;
[DbContext(typeof(TrainingCenterDbContext))]
[Migration("20261225000100_InitialCreate")]
public class InitialCreate:Migration {
protected override void Up(MigrationBuilder m) {
m.Sql("CREATE TABLE Students (Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Email TEXT NOT NULL, Age INTEGER NOT NULL, Major TEXT NOT NULL, Phone TEXT NOT NULL);");
m.Sql("CREATE TABLE Instructors (Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Email TEXT NOT NULL, Specialization TEXT NOT NULL);");
m.Sql("CREATE TABLE Courses (Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, Title TEXT NOT NULL, Description TEXT NOT NULL, Capacity INTEGER NOT NULL, StartDate TEXT NOT NULL, EndDate TEXT NOT NULL, InstructorId INTEGER, FOREIGN KEY (InstructorId) REFERENCES Instructors(Id) ON DELETE RESTRICT);");
m.Sql("CREATE TABLE Enrollments (Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, StudentId INTEGER NOT NULL, CourseId INTEGER NOT NULL, EnrollmentDate TEXT NOT NULL, Status INTEGER NOT NULL, FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE RESTRICT, FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE RESTRICT);");
m.Sql("CREATE TABLE Users (Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, Email TEXT NOT NULL, PasswordHash TEXT NOT NULL);");
m.Sql("CREATE UNIQUE INDEX IX_Users_Email ON Users(Email);");
m.Sql("CREATE INDEX IX_Courses_InstructorId ON Courses(InstructorId);");
m.Sql("CREATE INDEX IX_Enrollments_StudentId ON Enrollments(StudentId);");
m.Sql("CREATE INDEX IX_Enrollments_CourseId ON Enrollments(CourseId);");
}
protected override void Down(MigrationBuilder m) {m.DropTable("Users");m.DropTable("Enrollments");m.DropTable("Courses");m.DropTable("Instructors");m.DropTable("Students");}
}
