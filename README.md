# 🎓 Student Verification Portal MVC

A secure Student Verification Portal built using **ASP.NET Core MVC**, **Entity Framework Core**, and **MySQL**. This system allows students to register, log in, upload verification documents, and track their verification status, while administrators can review and approve student accounts.

---

## 📌 Features

### 👨‍🎓 Student Module

* Student Registration
* Secure Login System
* Profile Management
* Document Upload
* Verification Status Tracking

### 👨‍💼 Admin Module

* Admin Login
* View All Students
* Review Uploaded Documents
* Approve/Verify Students
* Manage Student Records

---

## 🛠️ Tech Stack

### Frontend

* ASP.NET Core MVC
* Razor Views
* Tailwind CSS
* HTML5
* CSS3
* JavaScript

### Backend

* C#
* ASP.NET Core MVC
* Entity Framework Core

### Database

* MySQL
* Pomelo.EntityFrameworkCore.MySql

---

## 📂 Project Structure

```text
StudentPortalMVC/
│
├── Controllers/
│   ├── AuthController.cs
│   ├── StudentController.cs
│   └── AdminController.cs
│
├── Models/
│   ├── User.cs
│   └── Document.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Views/
│
├── wwwroot/
│   └── uploads/
│
├── appsettings.json
└── Program.cs
```

---

## 🚀 How It Works

### Student Workflow

1. Register an account
2. Login to the portal
3. Complete profile details
4. Upload required documents
5. Wait for admin verification
6. Check verification status

### Admin Workflow

1. Login as Admin
2. View registered students
3. Review uploaded documents
4. Approve or verify students
5. Update verification status

---

## ⚙️ Installation & Setup

### 1️⃣ Clone Repository

```bash
git clone https://github.com/your-username/StudentPortalMVC.git
cd StudentPortalMVC
```

### 2️⃣ Configure Database

Update the connection string inside:

```json
appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;database=StudentPortalDB;user=root;password=yourpassword"
}
```

### 3️⃣ Apply Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4️⃣ Run Project

```bash
dotnet run
```

Open:

```text
https://localhost:5001
```

---

## 🔐 Security Features

* Session-Based Authentication
* Role-Based Access Control
* Student/Admin Separation
* Unique File Upload Names using GUID

---

## 📈 Future Improvements

* Password Hashing (BCrypt)
* ASP.NET Identity Integration
* Email Verification
* OTP Authentication
* Document Validation
* Admin Rejection System
* Audit Logs
* JWT Authentication

---

## 🎯 Learning Outcomes

Through this project, I gained hands-on experience with:

* ASP.NET Core MVC Architecture
* Entity Framework Core
* MySQL Integration
* Session Management
* File Upload Handling
* CRUD Operations
* Role-Based Authentication
* Razor Views

---

## 👨‍💻 Author

**Keshav Upadhyay**

* GitHub: https://github.com/gitKeshav11
* Aspiring Software Developer
* Backend Development | ASP.NET Core MVC | Java | Spring Boot

---

## ⭐ Support

If you found this project helpful, please consider giving it a ⭐ on GitHub.
