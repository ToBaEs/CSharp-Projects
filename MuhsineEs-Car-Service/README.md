\# MuhsineEs Car Service Management System



A robust and scalable \*\*Automotive Service Management System\*\* developed in C# using Windows Forms and integrated with a relational database. This application is designed to streamline automotive workshop operations, automate service appointments, track vehicle repair stages, and manage inventory/parts waitlists efficiently.



\## 🚀 Project Overview \& Purpose



The **MuhsineEs Car Service Management System** is engineered to replace traditional, manual paperwork in automotive repair shops with a streamlined digital workflow. The core objective is to centralize and automate workshop ecosystem operations.



\### Key Workflows:

\- **Vehicle \& Service Registration:** Easily log customer details, vehicle specifications (license plate, model, mileage), and specific repair requests.

\- **MDI Child Form Architecture:** Features a centralized Main Dashboard that handles all sub-interfaces (Appointments, Profile, Admin Panels) seamlessly as child forms inside a unified window wrapper, preventing desktop clutter and enhancing user experience.

\- **Real-Time Status Tracking:** Monitor and update vehicle repair stages seamlessly (e.g., Diagnostics, In Progress, Awaiting Parts, Completed).

\- **Role-Based Access Control (RBAC):** Secure user management with distinct roles (Admins and Service Staff) featuring customized dashboard views and profile configurations.

\- **Data Validation \& Integrity:** Robust backend data validation mechanisms implemented within Windows Forms to prevent bad data entry and ensure database stability.

\- **Automated Waiting List:** Specialized queue management for vehicles awaiting specific automotive parts or technical assignments.



\## 🛠️ Development Environment \& Tech Stack



To ensure full compatibility and prevent build errors, please verify that your development environment matches or exceeds the following specifications:



\- **IDE:** Microsoft Visual Studio 2022 (With Windows Forms Core or .NET Framework workloads)

\- **Database Management:** SQL Server Management Studio (SSMS) 2022 

\- **Language \& Framework:** C# Object-Oriented Development



\## 📂 Repository Structure



The project is structured under a multi-project repository system to support professional portfolio organization:

```text

CSharp-Projects/

└── MuhsineEs-Car-Service/

&#x20;   ├── App.config

&#x20;   ├── Program.cs

&#x20;   ├── Database/            # Contains the database schema (.bacpac file)

&#x20;   ├── Forms/               # Main MDI Container, Profile, and Service Child Forms

&#x20;   ├── Models/              # Database entities and data structures

&#x20;   └── MuhsineEs-Car-Service.sln



\## 💾 Database Setup \& `.bacpac` Import Guide



This project includes a fully configured `.bacpac` file (Data-tier Application package) located inside the `Database/` folder. This package contains the complete relational database schema, tables, relationships, and sample data records. 



Follow these systematic steps to import the database into your local SQL Server instance using SQL Server Management Studio (SSMS):



\### Step 1: Open SSMS \& Connect to Server

1\. Launch **SQL Server Management Studio (SSMS) 2022**.

2\. Connect to your local SQL Server instance (e.g., `.` or `localhost` or `(localdb)\\MSSQLLocalDB`).



\### Step 2: Execute the Import Wizard

1\. In the **Object Explorer** panel on the left side, right-click directly on the **Databases** folder.

2\. Select **Import Data-tier Application...** from the context menu to launch the deployment wizard.

3\. On the **Introduction** screen, click **Next**.

4\. On the **Import Settings** tab, select **Import from local disk**.

5\. Click **Browse...** and navigate to your local repository directory:

```text

&#x20;  .../CSharp-Projects/MuhsineEs-Car-Service/Database/

6\. Select the target **.bacpac** file, click Open, and then click Next.

7\. On the Database Settings tab, specify your preferred database name **(e.g., MuhsineEsCarServiceDB)** or leave it as default, then click Next.

8\. Review the configuration summary settings and click Finish.

9\. Wait for the schema and data extraction processes to complete successfully, then close the wizard window.



\### Step 3: Update the Connection String

1. Open the source project solution **(MuhsineEs-Car-Service.sln)** inside Microsoft Visual Studio 2022.

2\. Locate and open the **App.config** configuration file positioned at the structural root folder layer.

3\. Update the **connectionString** attribute property parameters to align precisely with your local database server settings:



**<connectionStrings>**

&#x20;   **<add name="CarServiceDB"** 

&#x20;        **connectionString="Data Source=YOUR\_SERVER\_NAME;Initial Catalog=MuhsineEsCarServiceDB;Integrated Security=True;"** 

&#x20;        **providerName="System.Data.SqlClient" />**

**</connectionStrings>**





