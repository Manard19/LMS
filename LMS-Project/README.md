# DalilAcademy

An ASP.NET Core Web API for managing students, courses, enrollments, and payments.

## Requirements

- .NET SDK (the version used by the solution)
- A database server that matches the connection string in `appsettings.json`
- `dotnet-ef` tool:

```bash
dotnet tool install --global dotnet-ef
```

## How to run

### 1. Restore the packages

```bash
dotnet restore
```

### 2. Configure the connection string

**Before running the migrations**, open `DalilAcademy.API/appsettings.json` and set your own database password in the connection string (replace the empty `Password=` value with your password). Also check the server, port, username and database name, and change them if they differ on your machine.

The migrations in step 4 will fail if the password is missing or wrong.

### 3. Set the User Secrets

No secrets are included in this zip. Run these commands from the solution folder (the database password is set in `appsettings.json`, see step 2):

```bash
dotnet user-secrets init --project DalilAcademy.API

dotnet user-secrets set "Jwt:Key" "<a long random secret, at least 32 characters>" --project DalilAcademy.API
dotnet user-secrets set "ExchangeRate:ApiKey" "<your exchange rate API key>" --project DalilAcademy.API
dotnet user-secrets set "PayPal:ClientId" "<your PayPal sandbox client id>" --project DalilAcademy.API
dotnet user-secrets set "PayPal:ClientSecret" "<your PayPal sandbox secret>" --project DalilAcademy.API
```


### 4. Apply the migrations

```bash
dotnet ef database update --project DalilAcademy.Infra --startup-project DalilAcademy.API
```

This includes the migration `CourseCapacity` for the course capacity bonus.

### 5. Run the API

```bash
dotnet run --project DalilAcademy.API
```

Then open Swagger at `https://localhost:<port>/swagger`.

## Endpoints

Most endpoints require a JWT token (use the Authorize button in Swagger after logging in).

### Auth

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/Auth/login` | Log in and get a JWT token |
| POST | `/api/Auth/register` | Register a new user |

### Courses

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/Courses` | List all courses |
| GET | `/api/Courses/pages` | Paginated list of courses |
| GET | `/api/Courses/count` | Number of courses |
| GET | `/api/Courses/CoursesWithEnrollments` | Courses with their enrollments |
| GET | `/api/Courses/{courseId}/students` | Students enrolled in a course |
| GET | `/api/Courses/{id}` | Get one course |
| POST | `/api/Courses` | Create a course (accepts optional `maxStudents`) |
| PUT | `/api/Courses/{id}` | Update a course |
| DELETE | `/api/Courses/{id}` | Delete a course |
| POST | `/api/Courses/upload-image` | Upload a course image |

### Currency

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/Currency/convert` | Convert an amount between currencies |

### Students

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/Students/me` | Profile of the logged-in student |
| GET | `/api/Students` | List all students |
| GET | `/api/Students/pages` | Paginated list of students |
| GET | `/api/Students/{id}` | Get one student |
| GET | `/api/Students/{id}/details` | Student details |
| GET | `/api/Students/{id}/courses` | Courses of a student |
| POST | `/api/Students` | Create a student |
| PUT | `/api/Students/{id}` | Update a student |
| DELETE | `/api/Students/{id}` | Delete a student |

### Enrollments

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/Enrollments/me` | Courses of the logged-in student |
| POST | `/api/Enrollments` | Enroll a student in a course. Returns **409** if the course is full |
| PUT | `/api/Enrollments/{id}` | Move an unpaid enrollment to another course |
| DELETE | `/api/Enrollments/{id}` | Delete an enrollment. Returns **409** if it is already paid |
| POST | `/api/Enrollments/{id}/pay` | Start a PayPal payment for an enrollment |
| POST | `/api/Enrollments/{id}/capture` | Capture the PayPal payment after approval; the enrollment becomes **Paid** |

## Bonus implemented

### Course capacity

- `Course` has a new optional field `MaxStudents`
- Enrolling in a full course returns **409 Conflict** with the message
  `Course '<title>' is full (<n> students maximum).`
- Only enrollments with status **Paid** count toward the limit. Pending enrollments do not.
- The check is in `EnrollmentService.EnsureCourseHasSeatAsync` and also runs when a payment is completed, so a course cannot go over its limit.

## Notes

- Never commit real keys. JWT and PayPal keys live in User Secrets only.
