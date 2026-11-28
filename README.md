# ⚙️ Elderly Care Management System – Backend

A RESTful API developed using ASP.NET Core Web API to handle the backend operations of the Elderly Care Management System. It manages application data, implements business logic, handles user authentication and authorization, and provides APIs for communication with the frontend.

---

## 📌 Project Overview

The backend serves as the core of the system, responsible for processing requests, managing data, and ensuring secure access to system functionalities based on user roles and permissions.

### 📌 Main Responsibilities

#### 🔐 Authentication
- Login
- Register

#### 👑 Admin
- Dashboard
- Users Management
- Residents Management
- Residents' Rooms Management
- Activities Management
- Donations Management
- Nurses Management
- Messages Management

#### 🧑‍⚕️ Nurse
- Residents Management
- Daily Checkups Management
- Medications Management
- Meals Management

#### 🩺 Doctor
- Residents' Requests
- Resident Follow-up
- Medical Reports Upload

#### 🤝 Sponsor
- Medication Tracking
- Daily Follow-up
- Best Doctor Selection (AI-based recommendation)

#### 🤖 AI Doctor Recommendation (Fuzzy Logic)
- Integrating the Fuzzy Logic-based Doctor Recommendation service.
- Sending resident and doctor data to the recommendation API.
- Retrieving and displaying the top three recommended doctors with their matching scores.

---

## 🛠️ Technologies Used
- **Framework:** ASP.NET Core Web API
- **Language:** C#
- **ORM:** Entity Framework Core
- **Database:** SQL Server
- **Authentication:** ASP.NET Core Identity
- **Authorization:** Role-Based Authorization
- **Token-Based Authentication:** JWT
- **Email Service:** SMTP (Gmail) via `IEmailSender`
- **Architecture:** N-Tier Architecture
- **Design Pattern:** Repository Pattern
- **Data Transfer:** DTOs (Request / Response models)
- **API Testing:** Postman
- **API Documentation:** Swagger

---

## 📸 Screenshots

<h3 align="center">Home Page | Register Page</h3>
<p align="center">
  <img src="https://github.com/user-attachments/assets/7fbe6728-ac3d-4db5-a0c4-9886fc0ed4ae" width="48%" alt="Home Page" />
  <img src="https://github.com/user-attachments/assets/3239b3e6-67d7-4d7f-8b5c-a2f3da05eabe" width="48%" alt="Register Page" />
</p>

<h3 align="center">Admin Dashboard | Nurse Dashboard</h3>
<p align="center">
  <img src="https://github.com/user-attachments/assets/c7945803-f41a-43e3-984c-78e6e9730c41" width="48%" alt="Admin Dashboard" />
  <img src="https://github.com/user-attachments/assets/2310bb63-47b2-420a-9577-0151b70617af" width="48%" alt="Nurse Dashboard" />
</p>

<h3 align="center">Doctor Pages | Sponsor Pages (AI Doctor Recommendation)</h3>
<p align="center">
  <img src="https://github.com/user-attachments/assets/782cf0e9-620e-440f-8151-1b0e1419f0ed" width="48%" alt="Doctor Pages" />
  <img src="https://github.com/user-attachments/assets/2ffad026-583c-4601-ab17-2296c172d51c" width="48%" alt="Sponsor Pages - AI Doctor Recommendation" />
</p>
