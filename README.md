# 💼 Payroll Processing System

A desktop-based **Payroll Processing System** developed using C# .NET Windows Forms, SQLite Database, Object-Oriented Programming (OOP) and Custom Class Libraries.

This application helps manage employee information, calculate monthly salaries, store payroll records and generate printable salary statements through a simple graphical user interface.

## 🚀 Features

- **Dashboard:** Displays employee statistics and payroll summaries.
- **Employee Management:** Add, view, update and delete employee records.
- **Payroll Processing:** Calculate employee salaries using a custom C# DLL.
- **Salary Calculation:** Automatically calculates HRA, DA, Allowance, PF, Tax, Gross Salary and Net Salary.
- **SQLite Database:** Stores employee details and monthly payroll records.
- **Duplicate Payroll Prevention:** Prevents processing payroll more than once for the same employee and month.
- **Salary Statements:** Retrieve previously saved salary statements.
- **Print Preview:** Preview salary statements before printing.
- **Print Functionality:** Print employee salary statements.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Main Programming Language |
| .NET 10 | Application Framework |
| Windows Forms | Graphical User Interface |
| SQLite | Database Management |
| Microsoft.Data.Sqlite | Database Connectivity |
| Custom Class Library (DLL) | Salary Calculation |
| Visual Studio Code | Development Environment |
| Git & GitHub | Version Control |

## 🧮 Salary Calculation

The application uses a custom class library named `PayrollCalculator` to calculate salary components.

The academic demonstration calculation uses the following rates:

| Component | Calculation |
|---|---|
| HRA | 40% of Basic Salary |
| DA | 10% of Basic Salary |
| Allowance | 5% of Basic Salary |
| Gross Salary | Basic + HRA + DA + Allowance |
| PF | 12% of Basic Salary |
| Tax | 5% of Gross Salary |
| Net Salary | Gross Salary - Total Deductions |

*Note: These are demonstration assumptions for the academic project, not actual statutory payroll or tax rules.*

## 📂 Project Structure

```text
PayrollProject/
│
├── PayrollCalculator/
│   ├── SalaryCalculator.cs
│   └── SalaryBreakdown.cs
│
├── PayrollProcessingSystem/
│   │
│   ├── Data/
│   │   └── DatabaseHelper.cs
│   │
│   ├── Models/
│   │   ├── Employee.cs
│   │   ├── SalaryStatement.cs
│   │   └── PayrollDashboardData.cs
│   │
│   ├── Services/
│   │   ├── EmployeeService.cs
│   │   ├── PayrollService.cs
│   │   └── SalaryStatementService.cs
│   │
│   ├── Form1.cs
│   ├── Program.cs
│   └── PayrollProcessingSystem.csproj
│
├── PayrollProject.sln
├── .gitignore
└── README.md
```

## ⚙️ Requirements

Before running the application, install:

- Windows Operating System
- .NET 10 SDK
- Visual Studio Code
- C# Extension for Visual Studio Code
- Git

## 📥 Installation & Setup

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR-USERNAME/Payroll-Processing-System.git
```

### 2. Navigate to the Project Folder

```bash
cd Payroll-Processing-System
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Build the Project

```bash
dotnet build
```

### 5. Run the Application

```bash
dotnet run --project ./PayrollProcessingSystem
```

## 🗄️ Database

The application uses SQLite as its database.

Database initialization is handled by `DatabaseHelper.cs`.

The database contains two main tables:

**Employees**
- EmployeeId
- Name
- Department
- Designation
- BasicSalary

**SalaryRecords**
- SalaryId
- EmployeeId
- Month
- BasicSalary
- HRA
- DA
- Allowance
- GrossSalary
- PF
- Tax
- TotalDeductions
- NetSalary

The database is initialized automatically when the application starts.

## 📸 Application Screenshots

Add your actual application screenshots in this section.

Suggested screenshots:

1. Dashboard
2. Add Employee
3. Manage Employees
4. Process Payroll
5. Salary Statement
6. Print Preview

## 🎯 Project Objectives

- To develop a desktop-based payroll management application.
- To implement Object-Oriented Programming concepts in C#.
- To understand custom DLL creation and integration.
- To perform CRUD operations using SQLite.
- To automate basic salary calculations.
- To generate and print employee salary statements.

## 🔮 Future Enhancements

- Employee login and administrator authentication.
- PDF salary slip generation.
- Export payroll records to Excel.
- Advanced payroll reports and analytics.
- Employee active/inactive status management.
- Improved dashboard visualizations.

## 👨‍💻 Developer

**Akshit Sirohi**

B.Tech – Computer Science and Engineering

### ⭐ Support

If you find this project useful, consider giving this repository a star!

---

**Developed as an Academic Project using C#, .NET, Windows Forms and SQLite.**
