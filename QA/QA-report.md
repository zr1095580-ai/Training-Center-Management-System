# QA report — execution pending
Actual results and status must be recorded after local execution. No screenshots or successful results are claimed.

| Feature | Scenario | Expected result | Actual result | Status |
|---|---|---|---|---|
| Auth | Register valid user | 200 | Not run | Pending |
| Auth | Duplicate email | 409 | Not run | Pending |
| Auth | Valid login | 200 + JWT | Not run | Pending |
| Auth | Wrong password | 401 | Not run | Pending |
| Auth | Protected request without JWT | 401 | Not run | Pending |
| Auth | Invalid JWT | 401 | Not run | Pending |
| Students | Create valid student with JWT | 201 | Not run | Pending |
| Students | Invalid age | 400 | Not run | Pending |
| Students | Search and filter | Matching students | Not run | Pending |
| Students | Update student | 200 | Not run | Pending |
| Students | Delete unlinked student | 204 | Not run | Pending |
| Students | Missing student | 404 | Not run | Pending |
| Instructors | Create and update instructor | 201 / 200 | Not run | Pending |
| Courses | Create and assign instructor | 201 / 200 | Not run | Pending |
| Enrollment | Valid registration | 201 | Not run | Pending |
| Enrollment | Duplicate registration | 409 | Not run | Pending |
| Enrollment | Full course | 409 | Not run | Pending |
| Enrollment | Cancel | 204; status Cancelled | Not run | Pending |
| Angular | Login, browse, forms, logout | UI works and reports API errors | Not run | Pending |

Capture actual Postman screenshots for successful creation, validation error, JWT-protected operation and duplicate/full-course conflict. Save them under QA/screenshots/.
