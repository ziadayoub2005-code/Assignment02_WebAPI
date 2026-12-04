# Banha Web API — Task 02

ASP.NET Core 8 Web API implementing the `Department` and `Course` 1-to-Many relationship using Entity Framework Core, Postman API documentation, and theoretical answers.

## Project Structure

- `BanhaTask02Solution/` — ASP.NET Core 8 Web API solution (`Department` & `Course` entities, EF Core migrations, seeded SQLite DB, and controllers)
- `Postman/BanhaTask02_API_Collection.postman_collection.json` — Postman collection (v2.1) with descriptions and saved example responses
- `Task02_Answers.pdf` — Answers for Question 4 (`record` & DTO), Question 5 Bonus (`Tuple` & Data Structures), and Question 6 (LinkedIn article on 3 main ways to secure API endpoints)

## Key Endpoints

### Department Endpoints (`/api/Department`)
- `GET /api/Department` — Get all departments with their courses
- `GET /api/Department/{id}` — Get a department by `stID`
- `GET /api/Department/CoursesCountBySerialization` — **Way 1:** Returns department name & courses count using customized `JsonSerializerOptions` (`ReferenceHandler.IgnoreCycles`, `CamelCase`, `WriteIndented`)
- `GET /api/Department/CoursesCountByDTO` — **Way 2:** Returns department name & courses count using `DeptCourseCountDTO`
- `POST /api/Department` — Create a new department
- `PUT /api/Department/{id}` — Update a department
- `DELETE /api/Department/{id}` — Delete a department

### Course Endpoints (`/api/Course`)
- `GET /api/Course` — Get all courses
- `GET /api/Course/{id}` — Get a course by `Id`
- `POST /api/Course` — Create a new course
- `PUT /api/Course/{id}` — Update a course
- `DELETE /api/Course/{id}` — Delete a course

## Quick Run

```bash
cd BanhaTask02Solution/BanhaTask02
dotnet run
```

Open Swagger UI at: `http://localhost:5145/swagger`
