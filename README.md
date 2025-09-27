# DVLD Project – Presentation Layer

This is the **Presentation Layer (PL)** of the **DVLD (Driving and Vehicle License Department) Project**, built using **WinForms (.NET)** with **Guna UI2** for a modern interface.  
The Presentation Layer is responsible for handling user interactions and connecting to the **Business Layer (BL)** and **Data Access Layer (DAL)**.

---

## 📌 Project Structure

- **Presentation Layer (PL)**  
  - WinForms application (UI, forms, controls)  
  - References BL and DAL  
  - Uses Guna UI2 for design  

- **Business Layer (BL)**  
  - Contains core logic and operations  
  - Interfaces between PL and DAL  

- **Data Access Layer (DAL)**  
  - Handles database operations using **ADO.NET**  
  - Executes SQL queries directly (no stored procedures)  

---

## 🚀 Features (PL)

- Modern UI with Guna UI2  
- User-friendly forms for booking stadiums, managing clients, and viewing matches  
- Integration with BL for business rules  
- Data visualization with DataGridView  
- Resources embedded in the project (icons, images)  

---

## 🛠️ Technologies

- **C# / .NET (WinForms)**  
- **ADO.NET** for database operations  
- **SQL Server** (inline SQL queries)  
- **Guna UI2 Framework** for UI design  
- **3-tier architecture** (PL, BL, DAL)  

---

## ⚡ How to Run

1. Clone the repository:
   ```bash
   git clone https://github.com/YourUserName/DVLD-Project.git
