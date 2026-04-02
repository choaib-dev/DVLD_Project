"# DVLD_Project" 
# 🚗 Driving & Vehicle License Department (DVLD)

A desktop application for managing driving licenses and driver applications.
The system simulates a **Driving & Vehicle License Department** where users can manage people, license applications, tests, and issued licenses.

---

## 📌 Project Overview

This system was built to manage the entire lifecycle of driving license services including:

* Applying for a new driving license
* Scheduling driving tests
* Managing applicants
* Issuing licenses
* Renewing licenses
* Replacing lost or damaged licenses

The system ensures that all business rules are validated before issuing a license.

---

## 🏗 Architecture

The project follows a **3-Tier Architecture**:

1. **Presentation Layer**

   * Built using WinForms
   * Handles the user interface

2. **Business Logic Layer (BLL)**

   * Contains all business rules and validation logic

3. **Data Access Layer (DAL)**

   * Handles database communication with SQL Server

This architecture improves **maintainability, scalability, and separation of concerns**.

---

## 🛠 Technologies Used

* C#
* .NET Framework
* WinForms
* SQL Server
* ADO.NET
* 3-Tier Architecture
* Clean Code principles

---

## 📂 Main Modules

### 1. People Management

* Add new person
* Update person information
* Search by national ID
* Delete person

### 2. Users Management

* Add system users
* Edit user information
* Freeze user accounts
* Assign permissions

### 3. License Applications

* Create new application
* Track application status
* View application history

### 4. License Classes

The system supports multiple license categories such as:

* Small motorcycle
* Heavy motorcycle
* Regular driving license
* Commercial license
* Agricultural vehicles
* Buses
* Heavy trucks

Each class has its own:

* Minimum allowed age
* License validity
* Fees

### 5. Driving Tests

Applicants must pass the following tests:

1. Vision Test
2. Theory Test
3. Practical Driving Test

Each test includes:

* Scheduled date
* Test result
* Test fees

### 6. License Issuing

After passing all tests, the system issues a license containing:

* License ID
* Person information
* License class
* Issue date
* Expiration date

### 7. Additional Services

* License renewal
* Replacement for lost license
* Replacement for damaged license
* International driving license

---

## 🗄 Database

The system uses **SQL Server** as the main database.

Main tables include:

* People
* Users
* Applications
* LicenseClasses
* Tests
* Licenses

---

## 🚀 Features

* Clean and modular architecture
* Business rule validation
* Multi-module management system
* Search and filtering
* User management system

---

## 🎯 Learning Goals

This project was built as a learning exercise to practice:

* Building real-world management systems
* Applying **3-tier architecture**
* Implementing **clean code practices**
* Working with **SQL Server databases**
* Designing modular desktop applications

---

## 📸 Screenshots

(Add screenshots of the application UI here)

---

## 📄 License

This project is for educational purposes.
