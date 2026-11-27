
# 🍲 Zero Hunger – Food Management & Distribution System

### A Three-Layer Architecture Based ASP.NET Core Web API

![CSharp](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![DotNet](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=for-the-badge)
![SQLServer](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![EFCore](https://img.shields.io/badge/Entity_Framework_Core-512BD4?style=for-the-badge)
![REST](https://img.shields.io/badge/REST_API-009688?style=for-the-badge)
![Architecture](https://img.shields.io/badge/Architecture-Three_Layer-orange?style=for-the-badge)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![GitHub](https://img.shields.io/badge/GitHub-181717?style=for-the-badge&logo=github&logoColor=white)

---

## 📖 Project Overview

Zero Hunger is a backend-based Food Management and Distribution System developed using C#, ASP.NET Core Web API, Entity Framework Core, and Microsoft SQL Server.

The application is designed to support the collection of surplus food from restaurants and its organized distribution to people in need.

The system provides API operations for restaurant management, food collection requests, employee assignments, food collection tracking, distribution records, and request completion.

The project follows a Three-Layer Architecture to maintain separation between API endpoints, business services, and database operations.

It demonstrates how software engineering and modern backend technologies can contribute to reducing food waste and supporting humanitarian initiatives.

---

## 🎯 Project Objectives

- Reduce unnecessary food waste through organized collection.
- Manage surplus food collection requests from restaurants.
- Organize restaurant and employee information.
- Assign employees to food collection activities.
- Prioritize time-sensitive food collection requests.
- Maintain food collection and distribution records.
- Track the lifecycle of collection requests.
- Record the number of people served.
- Develop structured RESTful APIs.
- Implement maintainable layered application architecture.
- Apply software engineering principles to a meaningful social problem.

---

## ✨ Core Features

### 🏪 Restaurant Management

- Create restaurant records.
- Retrieve registered restaurant information.
- Search restaurants by ID.
- Update restaurant details.
- Delete restaurant records.
- Maintain restaurant contact information and addresses.

### 👨‍💼 Employee Management

- Retrieve employee information.
- Search employees by ID.
- Assign employees to food collection requests.
- Retrieve collection requests associated with an employee.

### 📋 Food Collection Request Management

- Create food collection requests.
- Retrieve all collection requests.
- Retrieve individual requests by ID.
- Update existing collection requests.
- Delete collection requests.
- Filter requests by restaurant.
- Filter requests by employee.
- Retrieve pending requests.
- Retrieve urgent requests.
- Count completed requests.

### ⏰ Urgent Food Collection

- Track food preservation deadlines.
- Sort pending requests by preservation deadline.
- Retrieve the five earliest pending collection requests.
- Support prioritization of time-sensitive food collection.

### 🚚 Food Collection and Distribution

- Assign employees to collection requests.
- Confirm food collection.
- Record food distribution information.
- Track distribution dates and locations.
- Record distributed food quantities.
- Record the number of people served.
- Maintain distribution remarks.
- Complete requests following distribution.

### 📊 Operational Tracking

- Pending request tracking.
- Employee assignment tracking.
- Food collection status.
- Food distribution status.
- Completed request statistics.
- Distribution history retrieval.

---

## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| C# | Core programming language |
| .NET 10 | Application development platform |
| ASP.NET Core Web API | Backend API development |
| Entity Framework Core | Object-relational mapping |
| Microsoft SQL Server | Relational database management |
| SQL | Structured database operations |
| LINQ | Querying application data |
| REST API | Client-server communication |
| Dependency Injection | Managing application dependencies |
| Repository Pattern | Organized data access |
| Async/Await | Asynchronous database operations |
| Data Annotations | Model validation |
| Docker | Containerization configuration |
| Visual Studio | Development environment |
| Git | Version control |
| GitHub | Source code hosting and documentation |

---

## 🏗️ System Architecture

The application follows a Three-Layer Architecture that separates responsibilities into independent application layers.

### 1. API Layer

Project: ZeroHunger.API

Responsible for:

- Handling HTTP requests.
- Exposing RESTful API endpoints.
- Receiving application input.
- Performing model validation.
- Returning HTTP responses.
- Configuring application services.
- Managing application startup.

### 2. Business Logic Layer (BLL)

Project: ZeroHunger.BLL

Responsible for:

- Providing application service methods.
- Coordinating application operations.
- Connecting controllers with repositories.
- Supporting separation of application responsibilities.

### 3. Data Access Layer (DAL)

Project: ZeroHunger.DAL

Responsible for:

- Database entity modeling.
- Database communication.
- Repository implementation.
- Entity Framework Core configuration.
- LINQ-based database queries.
- Data persistence.
- Database relationship management.
- Current request-status transition logic.

### Architecture Diagram

    +----------------------------+
    |      Client / Postman      |
    +-------------+--------------+
                  |
                  v
    +----------------------------+
    |         API Layer          |
    |       Controllers          |
    +-------------+--------------+
                  |
                  v
    +----------------------------+
    |   Business Logic Layer     |
    |          Services          |
    +-------------+--------------+
                  |
                  v
    +----------------------------+
    |     Data Access Layer      |
    |       Repositories         |
    +-------------+--------------+
                  |
                  v
    +----------------------------+
    |   Entity Framework Core    |
    +-------------+--------------+
                  |
                  v
    +----------------------------+
    |    Microsoft SQL Server    |
    +----------------------------+

This architecture improves code organization, maintainability, separation of concerns, and future extensibility.

---

## 🔄 Food Collection and Distribution Workflow

The intended operational lifecycle consists of five stages:

    Restaurant Creates Collection Request
                    |
                    v
                 Pending
                    |
                    v
            Employee Assigned
                    |
                    v
                 Assigned
                    |
                    v
              Food Collected
                    |
                    v
                 Collected
                    |
                    v
             Food Distributed
                    |
                    v
                Distributed
                    |
                    v
              Request Closed
                    |
                    v
                 Completed

### Request Status

| Status | Description |
|---|---|
| Pending | Waiting for an employee assignment |
| Assigned | An employee has been assigned |
| Collected | Food collection has been recorded |
| Distributed | Food distribution has been recorded |
| Completed | The collection request has been completed |

The current implementation checks the assigned status before collection, the collected status before distribution, and the distributed status before completion.

---

## 📂 Project Structure

    Zero-Hunger-Food-Management-Distribution-System/
    |
    |-- ZeroHunger.API/
    |   |-- Controllers/
    |   |   |-- CollectRequestsController.cs
    |   |   |-- DistributionsController.cs
    |   |   |-- EmployeesController.cs
    |   |   |-- RestaurantsController.cs
    |   |
    |   |-- Properties/
    |   |-- Program.cs
    |   |-- appsettings.json
    |   |-- appsettings.Development.json
    |   |-- ZeroHunger.API.csproj
    |   |-- ZeroHunger.API.http
    |   |-- Dockerfile
    |
    |-- ZeroHunger.BLL/
    |   |-- Services/
    |   |   |-- CollectRequestService.cs
    |   |   |-- DistributionService.cs
    |   |   |-- EmployeeService.cs
    |   |   |-- RestaurantService.cs
    |   |
    |   |-- ZeroHunger.BLL.csproj
    |
    |-- ZeroHunger.DAL/
    |   |-- Models/
    |   |   |-- CollectRequest.cs
    |   |   |-- Distribution.cs
    |   |   |-- Employee.cs
    |   |   |-- FoodItem.cs
    |   |   |-- Restaurant.cs
    |   |   |-- ZeroHungerDbContext.cs
    |   |
    |   |-- Repositories/
    |   |-- ZeroHunger.DAL.csproj
    |
    |-- ZeroHunger.slnx
    |-- .gitignore
    |-- .dockerignore
    |-- README.md

The structure above focuses on the core source files and excludes generated build outputs and template files.

---

## 🗄️ Database Design

The application uses Microsoft SQL Server and Entity Framework Core for relational database management.

### Database Entities

| Entity | Responsibility |
|---|---|
| Restaurant | Restaurant information and contact details |
| Employee | Employee information |
| CollectRequest | Surplus food collection requests |
| FoodItem | Food items associated with collection requests |
| Distribution | Food distribution records |
| ZeroHungerDbContext | Entity mappings and database access |

### Collection Request Information

- Request ID
- Restaurant ID
- Employee ID
- Request date
- Food description
- Food quantity
- Preservation deadline
- Request status

### Distribution Information

- Distribution ID
- Collection request ID
- Distribution date
- Distribution location
- Number of people served
- Distributed food quantity
- Remarks

---

## 🔗 Database Relationships

    Restaurants
        |
        | 1-to-Many
        |
        v
    CollectRequests
        |
        |-- Employee Assignment
        |
        |-- FoodItems
        |
        |-- Distributions

### Relationship Details

- One restaurant can have multiple collection requests.
- One employee can be assigned to multiple collection requests.
- An employee assignment is optional in the collection request model.
- One collection request can contain multiple food items.
- One collection request can be associated with multiple distribution records in the database schema.

The current distribution workflow changes the request status from Collected to Distributed after recording a distribution.

---

## 📡 REST API Documentation

The application exposes controller-based REST API endpoints.

### Restaurant API

Base Route: /api/restaurants

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/restaurants | Retrieve all restaurants |
| GET | /api/restaurants/{id} | Retrieve a restaurant by ID |
| POST | /api/restaurants | Create a restaurant |
| PUT | /api/restaurants/{id} | Update restaurant information |
| DELETE | /api/restaurants/{id} | Delete a restaurant |

### Employee API

Base Route: /api/employees

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/employees | Retrieve all employees |
| GET | /api/employees/{id} | Retrieve an employee by ID |

### Collection Request API

Base Route: /api/collectrequests

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/collectrequests | Retrieve all requests |
| GET | /api/collectrequests/{id} | Retrieve a request by ID |
| POST | /api/collectrequests | Create a collection request |
| PUT | /api/collectrequests/{id} | Update a collection request |
| DELETE | /api/collectrequests/{id} | Delete a collection request |
| GET | /api/collectrequests/pending | Retrieve pending requests |
| GET | /api/collectrequests/urgent | Retrieve urgent pending requests |
| GET | /api/collectrequests/restaurant/{restaurantId} | Filter requests by restaurant |
| GET | /api/collectrequests/employee/{employeeId} | Filter requests by employee |
| GET | /api/collectrequests/completed/count | Count completed requests |
| POST | /api/collectrequests/{requestId}/assign/{employeeId} | Assign an employee |
| POST | /api/collectrequests/{requestId}/collect | Confirm food collection |
| POST | /api/collectrequests/{requestId}/complete | Complete a request |

### Distribution API

Base Route: /api/distributions

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/distributions | Retrieve all distributions |
| GET | /api/distributions/{id} | Retrieve a distribution by ID |
| POST | /api/distributions | Create a distribution record |

The application contains 23 domain-specific API operations across four main controllers.

The default WeatherForecast template endpoint is not included in this documentation.

---

## ✅ HTTP Response Codes

| Status Code | Meaning |
|---|---|
| 200 OK | Successful request |
| 201 Created | New record created |
| 400 Bad Request | Invalid input or invalid operation |
| 404 Not Found | Requested record does not exist |

---

## ⚙️ Installation and Setup

### Prerequisites

Before running the application, ensure that the following tools are installed:

- .NET 10 SDK
- Visual Studio with ASP.NET development support
- Microsoft SQL Server or SQL Server Express
- SQL Server Management Studio (optional)
- Git
- Postman or another API testing tool
- Docker (optional)

### Step 1: Clone the Repository

    git clone https://github.com/Masudur797/Zero-Hunger-Food-Management-Distribution-System.git

### Step 2: Navigate to the Project

    cd Zero-Hunger-Food-Management-Distribution-System

### Step 3: Restore Dependencies

    dotnet restore ZeroHunger.slnx

### Step 4: Configure the Database

The application is configured to use SQL Server and a database named ZeroHungerDB.

Review the following configuration files:

- ZeroHunger.API/appsettings.Development.json
- ZeroHunger.DAL/Models/ZeroHungerDbContext.cs

Configure DefaultConnection according to your local SQL Server instance.

Example development connection configuration:

    {
      "ConnectionStrings": {
        "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=ZeroHungerDB;Trusted_Connection=True;TrustServerCertificate=True;"
      }
    }

The current DbContext also contains a hardcoded SQL Server connection configuration.

Before changing the database server, update or remove that hardcoded configuration so the application uses the intended connection string.

### Step 5: Prepare the Database

Create or restore a SQL Server database named ZeroHungerDB with the schema required by the application models.

Required database areas:

- Restaurants
- Employees
- CollectRequests
- FoodItems
- Distributions

The existing model definitions and DbContext describe the expected schema.

Creating an empty database alone is not sufficient. The required tables, relationships, and suitable development data must also be available.

### Step 6: Build the Solution

    dotnet build ZeroHunger.slnx

### Step 7: Run the Backend API

    dotnet run --project ZeroHunger.API/ZeroHunger.API.csproj --launch-profile https

Alternatively:

1. Open ZeroHunger.slnx in Visual Studio.
2. Set ZeroHunger.API as the startup project.
3. Configure the database connection.
4. Build the solution.
5. Run the application.

---

## 🌐 Local Development URLs

| Service | Address |
|---|---|
| HTTP Backend | http://localhost:5003 |
| HTTPS Backend | https://localhost:7082 |
| Restaurant API | https://localhost:7082/api/restaurants |
| Employee API | https://localhost:7082/api/employees |
| Collection Request API | https://localhost:7082/api/collectrequests |
| Distribution API | https://localhost:7082/api/distributions |

These addresses are based on the existing launchSettings.json configuration.

Actual ports may vary depending on the selected launch profile.

---

## 🧪 API Testing

The application APIs can be explored and tested using:

- Postman
- Visual Studio HTTP Client
- cURL
- Other REST API testing tools

### Suggested Testing Workflow

1. Create a restaurant record.
2. Retrieve an existing employee.
3. Create a food collection request with Pending status.
4. Assign the employee to the request.
5. Confirm that food has been collected.
6. Create the corresponding distribution record.
7. Complete the collection request.
8. Retrieve completed request statistics.

Review the model definitions for required JSON request properties and relationships.

Swagger UI is a possible future addition. Although the project references an OpenAPI package, Swagger UI is not currently configured in Program.cs.

---

## 🐳 Docker Configuration

The repository includes a Dockerfile and container-related development settings.

Docker provides a foundation for running the application within an isolated container environment.

Before using Docker:

- Review the existing Dockerfile.
- Configure a reachable SQL Server instance.
- Configure database connection settings.
- Ensure required network connectivity.
- Configure application port mappings.
- Review environment-specific settings.

Containerized deployment requires further configuration and validation.

---

## 🧠 Software Engineering Concepts

| Concept | Implementation |
|---|---|
| Object-Oriented Programming | Models, services and repositories |
| Layered Architecture | API, BLL and DAL separation |
| Separation of Concerns | Organized application responsibilities |
| Dependency Injection | Service and repository registration |
| Repository Pattern | Structured database operations |
| Entity Framework Core | ORM-based database communication |
| LINQ | Filtering, sorting and querying data |
| Asynchronous Programming | Non-blocking database operations |
| CRUD Operations | Restaurant and collection request management |
| RESTful API Design | HTTP-based application communication |
| Relational Database Design | Entities and relationships |
| Model Validation | Data annotations and ModelState |
| Status-Based Workflows | Collection and distribution lifecycle |
| Configuration Management | Application and database settings |
| Version Control | Source code management |

---

## 🛡️ Development Practices

The project demonstrates several software development practices:

- Layered application organization.
- Separate controllers, services and repositories.
- Constructor-based dependency injection.
- Asynchronous database queries.
- Structured entity relationships.
- Model validation.
- Meaningful HTTP responses.
- Environment-based configuration support.
- Source code version control.

The current implementation is an academic backend and requires additional security, validation, and reliability improvements before production deployment.

---

## 🖼️ Screenshots and Demonstrations

This section can include:

- API testing screenshots
- Restaurant management demonstrations
- Food collection request examples
- Employee assignment workflows
- Food distribution demonstrations
- Database relationship diagrams
- SQL Server database screenshots

---

## 📚 Learning Outcomes

Through the development of this project, I aim to gain practical experience in:

- C# and .NET programming.
- ASP.NET Core Web API development.
- Three-Layer Architecture.
- RESTful API implementation.
- Entity Framework Core.
- SQL Server database management.
- Repository Pattern.
- Dependency Injection.
- LINQ and asynchronous programming.
- Relational database modeling.
- API testing and debugging.
- Application configuration.
- Software engineering principles.
- Git and GitHub workflows.
- Technology-driven social problem-solving.

---

## 🚀 Future Improvements

- Dedicated frontend application.
- Administrative dashboard.
- User authentication and registration.
- JWT-based authentication.
- Role-based access control.
- Complete employee CRUD operations.
- DTO-based request and response models.
- Improved workflow validation.
- Food expiry and safety alerts.
- Automated employee assignment.
- GPS and map integration.
- Route optimization for food collection.
- Email and SMS notifications.
- Real-time distribution tracking.
- Food inventory management.
- Reporting and analytics.
- Swagger API documentation.
- Database migration and seeding scripts.
- Automated unit and integration testing.
- Docker Compose configuration.
- Cloud deployment.
- CI/CD pipeline integration.

---

## 🌍 Social Impact

Food waste and hunger are significant challenges that can benefit from thoughtful technological solutions.

Zero Hunger explores how a structured digital system can connect food donors, collection personnel, and distribution activities.

The project is inspired by the idea of reducing surplus food waste while supporting communities in need.

It aligns conceptually with the objectives of:

- Sustainable Development Goal 2: Zero Hunger
- Sustainable Development Goal 12: Responsible Consumption and Production

This application is an educational prototype. Real-world food collection and distribution would require appropriate food safety procedures, privacy protection, operational safeguards, and production-level testing.

---

## 🎓 Academic Purpose

This project was developed as part of academic learning in .NET application development and software engineering.

It demonstrates the practical application of backend programming, layered architecture, database management, REST API design, and software-based solutions to real-world challenges.

---

## 🤝 Contributions and Feedback

Constructive feedback, suggestions, and recommendations are always welcome.

Feel free to explore the source code and share ideas for improving the application through GitHub Issues.

---

## 👨‍💻 Developer

### Masudur Rahman

Passionate about software engineering, backend development, database systems, and building technology-based solutions to real-world problems.

Interested in developing scalable, maintainable, and socially meaningful software applications using modern technologies.

[![GitHub](https://img.shields.io/badge/GitHub-Masudur797-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/Masudur797)

---

## ⭐ Support

If you find this project useful or interesting, consider giving the repository a star.

Your support encourages continuous learning, software development, and innovation.

---

<p align="center">
  <b>Save Food • Reduce Waste • Fight Hunger</b>
</p>

<p align="center">
  Transforming Surplus Food into Opportunities to Help Others.
</p>

<p align="center">
  Technology for a Hunger-Free Tomorrow.
</p>

<p align="center">
  Built with C#, ASP.NET Core and SQL Server.
</p>

<p align="center">
  Learn • Develop • Serve • Innovate
</p>

<p align="center">
  Thank you for visiting my repository!
</p>
