# 🏦 BankIsra — Digital Banking Simulation System

A comprehensive desktop banking simulation application built with **C#** and **WPF (Windows Presentation Foundation)**, backed by a **Microsoft Access** database (`BoskBank.mdb`). 

The system provides an end-to-end banking experience with role-based access control, separating customer operations from administrative management.

---

### 🔐 Security & Advanced WPF Mechanisms
* **Password Hashing (`HashUtil.cs`):** Implemented cryptographic password hashing before storing or verifying credentials in the database, ensuring sensitive user data is never saved in plain text.
* **Custom Value Converters (`IValueConverter`):** Utilized XAML Value Converters (`Converters.cs`) to dynamically transform data models into visual UI states (such as formatting balances, statuses, and conditional visibility) directly through WPF Data Binding.
* **Input Validation (`ValidationRules.cs`):** Built custom WPF validation rules to enforce data integrity and prevent invalid transactions at the UI level.

## ✨ Key Features

### 👤 Customer Portal
* **Account Management:** Open new bank accounts and view real-time account balances and details.
* **Money Transfers:** Execute secure fund transfers between accounts with transaction tracking.
* **Loans:** Apply for and manage personal loans.
* **Savings Plans:** Create, monitor, and manage custom savings plans.
* **Input Validation & Security:** Built-in client-side validation rules and password hashing utilities.

### 🛡️ Admin Panel
* **System Oversight:** Dedicated administrative login and dashboard (`AdminLogin`) to monitor system activity.
* **User & Account Administration:** Manage customer accounts, review transactions, and oversee banking operations.

---

## 🏗️ Project Architecture

The solution is structured following clean separation of concerns:

* **`View/`** — WPF XAML windows, user controls, and UI code-behind (e.g., `Login`, `AdminLogin`, `AddAccount`, `DisplayAccounts`, `CustomerSavingPlans`).
* **`Models/`** — Core domain entities representing customers, accounts, transactions, loans, and savings plans.
* **`DAL/`** — Data Access Layer (`DAL.cs`) managing `OleDbConnection`, queries, and `DataSet` operations against the MS Access database using dynamic relative paths.
* **`Validation/`** — Custom WPF validation rules (`ValidationRules.cs`) ensuring data integrity on user inputs.
* **`ValueConverter/`** — XAML value converters (`Converters.cs`) for dynamic UI formatting and state binding.
* **`Utilities/`** — Helper classes including cryptographic hashing (`HashUtil.cs`).
* **`DB/`** — Local Microsoft Access database file (`BoskBank.mdb`).

---

## 🛠️ Tech Stack

* **Language:** C# (.NET Framework)
* **UI Framework:** WPF (Windows Presentation Foundation) & XAML
* **Database:** Microsoft Access (`OleDb` / `BoskBank.mdb`)
* **IDE:** Visual Studio

---

## 🚀 Getting Started

### Prerequisites
* Windows OS
* [Visual Studio](https://visualstudio.microsoft.com/) (with **.NET desktop development** workload installed)
* Microsoft Access Database Engine (32-bit / x86) for `OleDb` connectivity

### Installation & Running
1. **Clone the repository:**
   ```bash
   git clone [https://github.com/HaiHai869/BankIsra.git](https://github.com/HaiHai869/BankIsra.git)
