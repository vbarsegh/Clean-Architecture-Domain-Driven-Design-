# Clean Architecture C# Project 🧱

This project demonstrates a **Clean Architecture** setup in .NET, using:
- ASP.NET Core (Presentation layer)
- Application layer (use cases, DTOs, interfaces, mappers, validators)
- Domain layer (entities, core business logic)
- Infrastructure layer (Entity Framework, SQL Server)

---

## 🧰 Technologies Used
- C# / .NET 8
- Entity Framework Core
- SQL Server
- Repository pattern
- Dependency Injection
- Async programming (Task-based)

---

## 📂 Project Structure
SolutionName/
│
├── Domain/ # Entities and core logic
├── Application/ # DTOs, interfaces, services
├── Infrastructure/ # EF Core DbContext, migrations
└── Presentation(Api)/ # ASP.NET Core API project

---
## 🚀 How to Run

1. Clone the repository:
   ```bash
   git clone https://github.com/VardanBraseghyan/CleanArchitectureApp.git
2.Navigate to the API project:
  cd Presentation(Api)
3.Run the application:
  dotnet run
4.Open Swagger in your browser:
  https://localhost:5001/swagger


