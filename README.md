# 📇 Contacts Management System (3-Tier Architecture)

A complete **C# .NET Windows Forms** desktop application developed using **Visual Studio 2026** and **SQL Server**, built upon the **3-Tier Architecture** pattern.

This project started as a guided implementation during my practical training and was further expanded with custom enhancements, UI refinements, and full CRUD operations to showcase my understanding of **Enterprise Application Architecture**, **ADO.NET**, **OOP**, and **Clean Code practices**.

---

# 🧱 Project Architecture (3-Tier Design)

The solution is strictly separated into three independent layers to ensure scalability, maintainability, and separation of responsibilities:

1. **Presentation Layer (`Mini_3_Tier_Contacts_Manager`)**
   - Handles the Windows Forms user interface, user interactions, input validation, and dynamic UI updates.
   - Communicates exclusively with the Business Logic Layer.

2. **Business Logic Layer (`Contacts BL`)**
   - Contains core business entities (`clsContact`, `clsCountry`), business rules, and state management (`AddNew` vs. `Update` modes).
   - Acts as a bridge between the Presentation Layer and the Data Access Layer.

3. **Data Access Layer (`Contacts DAL`)**
   - Manages direct communication with **SQL Server** using **ADO.NET** (`SqlConnection`, `SqlCommand`, `SqlDataReader`).
   - Executes parameterized SQL queries safely to prevent SQL Injection.

---

# ✨ Features

- **View All Contacts:** Displays all records cleanly in a customized `DataGridView` with automatic refresh after any operation.
- **Add New Contact:** Dedicated modal form (`frmAddEditContact`) supporting full contact details and country selection.
- **Edit Contact:** Seamless switching between Add and Edit modes within the same reusable form, pre-loading existing contact data and country automatically.
- **Delete Contact:** Context-menu driven deletion with confirmation dialogs and instant UI updates.
- **Profile Image Management:** Upload, preview (`StretchImage` / `Zoom`), and remove contact profile images dynamically using `OpenFileDialog`.
- **Context Menu Integration:** Right-click support on `DataGridView` rows for quick **Edit** and **Delete** actions.
- **Database Persistence:** Full integration with SQL Server relational tables (`Contacts` and `Countries`).


---

# 🎥 Demo Video

A quick walkthrough demonstrating the application's core features, including viewing, adding, editing, and deleting contacts, as well as profile image handling and real-time SQL Server database persistence:


https://github.com/user-attachments/assets/89fd2182-e14f-4b19-a469-ccebe6ef1244


---

# 🛠️ Technologies Used

- **Language:** C#
- **Framework:** .NET Windows Forms (.NET Framework 4.7.2)
- **Database:** Microsoft SQL Server & T-SQL
- **Data Access:** ADO.NET
- **Architecture:** 3-Tier Architecture (PL, BLL, DAL)
- **IDE:** Visual Studio 2026
- **Platform:** Windows Desktop

---

# 🎛️ Windows Forms Controls Practiced

Throughout this project, I practiced working with key WinForms controls and components, including:

- Form
- DataGridView
- ContextMenuStrip
- TextBox
- ComboBox (`DropDownList`)
- DateTimePicker
- PictureBox
- LinkLabel
- Button
- Label
- OpenFileDialog
- MessageBox

---

# 🚀 How to Run the Project

To run this project locally on your machine, follow these steps:

### 1. Database Setup
1. Open **SQL Server Management Studio (SSMS)**.
2. Navigate to the `Database` folder in this repository and open **`script.sql`**.
3. Execute the script (`F5`) to create the database, tables (`Contacts`, `Countries`), and initial seed data.

### 2. Connection String Configuration
1. Open the solution in **Visual Studio 2026**.
2. Go to `Contacts DAL` -> `clsDataAccessSettings.cs`.
3. Update the `ConnectionString` server name if needed (e.g., `Server=.;Database=ContactsDB;Integrated Security=True;`).

### 3. Build & Run
1. Set **`Mini_3_Tier_Contacts_Manager`** as the **Startup Project**.
2. Press **`F5`** or click **Start** to build and launch the application.

---

# 🎯 Learning Objectives & Concepts Demonstrated

### 🔹 Software Architecture & Design
- 3-Tier Architecture (Presentation, Business Logic, Data Access)
- Separation of Concerns (SoC)
- Divide & Conquer methodology
- Clean Code & Readable Naming Conventions
- Reusable Forms (`Add` & `Update` modes via `enMode`)

### 🔹 Database & ADO.NET
- Relational Database Design (Primary & Foreign Keys)
- Parameterized Queries (SQL Injection prevention)
- Retrieving auto-incremented IDs using `SCOPE_IDENTITY()`
- Working with `DataTable`, `DataRow`, and `SqlDataReader`

### 🔹 C# & Object-Oriented Programming
- Encapsulation & Abstraction
- Static Factory Methods (`Find`, `GetAllContacts`)
- Constructors & Method Overloading
- Event-driven programming & Form Lifecycle management

---

# 🙏 Acknowledgment

Special thanks to:

- **Professor Mohammed Abu-Hadhoud**
- **Programming Advices**

for providing one of the best practical learning paths for mastering **C#**, **Object-Oriented Programming**, **Database Connectivity**, and **3-Tier Windows Forms Development** through real-world projects and professional coding practices.

---

⭐ If you find this project useful, feel free to **star the repository** and use it as a reference while learning **C# .NET & 3-Tier Architecture**.
