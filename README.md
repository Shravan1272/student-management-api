# Student Management REST API

This is a RESTful API built using ASP.NET Core and Entity Framework Core to perform CRUD operations on student data stored in a MySQL database.

## 🚀 Features
- Get all students
- Get student by ID
- Add new student
- Update existing student
- Connected to MySQL database

## 🛠️ Tech Stack
- ASP.NET Core Web API
- Entity Framework Core
- MySQL
- Swagger UI

## ⚙️ Setup Instructions
1. Clone the repository
2. Update connection string in `appsettings.json`
3. Run the project:

---

## 📡 API Endpoints
| Method | Endpoint                  | Description            |
|--------|--------------------------|------------------------|
| GET    | /api/StudentAPI          | Get all students       |
| GET    | /api/StudentAPI/{id}     | Get student by ID      |
| POST   | /api/StudentAPI          | Create new student     |
| PUT    | /api/StudentAPI/{id}     | Update student         |

---

## 🧠 Key Learnings
- Handling NULL values in EF Core
- Fixing primary key constraints (AUTO_INCREMENT)
- Mapping C# models with MySQL tables
- Debugging runtime errors in APIs
  
