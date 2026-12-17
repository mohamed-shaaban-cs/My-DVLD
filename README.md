<h1 align="center">My-DVLD</h1>

<p align="center">
  <b>Driver and Vehicle Licensing Department (DVLD) management system</b><br/>
  A Windows Forms desktop application built with C#, SQL Server, and a 3-tier architecture.
</p>

<p align="center">
  <img alt="C#" src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" />
  <img alt=".NET Framework 4.8.1" src="https://img.shields.io/badge/.NET%20Framework-4.8.1-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" />
  <img alt="Architecture: 3-Tier" src="https://img.shields.io/badge/Architecture-3--Tier-blue?style=for-the-badge" />
  <img alt="Last commit" src="https://img.shields.io/github/last-commit/mohamed-shaaban-cs/My-DVLD?style=for-the-badge" />
  <a href="LICENSE"><img alt="License" src="https://img.shields.io/github/license/mohamed-shaaban-cs/My-DVLD?style=for-the-badge" /></a>
</p>

---

## Screenshots

<table>
  <tr>
    <td align="center"><img src="Screenshots/LoginScreen.png" alt="Login screen with Remember Me option" width="450" /><br/><sub><b>Login</b> with a Remember Me option</sub></td>
    <td align="center"><img src="Screenshots/MainScreen.png" alt="Main screen with the side menu" width="450" /><br/><sub><b>Main screen</b> with a collapsible side menu</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Screenshots/PeopleScreen.png" alt="Manage People screen" width="450" /><br/><sub><b>Manage People</b></sub></td>
    <td align="center"><img src="Screenshots/contaxtMenuOfTheTestsinL_App_List.png" alt="Local driving license applications list with its context menu" width="450" /><br/><sub><b>Local driving license applications</b> and their actions</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Screenshots/IssueLicenseFirstTime.png" alt="Issue a driver license for the first time" width="450" /><br/><sub><b>Issue a license</b> for the first time</sub></td>
    <td align="center"><img src="Screenshots/LicensesHistoryForDrivers.png" alt="Driver license history" width="450" /><br/><sub><b>License history</b> of a driver</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Screenshots/DetainLicesne.png" alt="Detain license screen" width="450" /><br/><sub><b>Detain a license</b> with a fine</sub></td>
    <td align="center"><img src="Screenshots/ReplacementForLost.png" alt="Replacement for a lost license" width="450" /><br/><sub><b>Replace</b> a lost or damaged license</sub></td>
  </tr>
</table>

<details>
<summary><b>More screenshots</b></summary>
<br/>

<table>
  <tr>
    <td align="center"><img src="Screenshots/AddPerson.png" alt="Add new person form" width="450" /><br/><sub>Add a new person</sub></td>
    <td align="center"><img src="Screenshots/SearchInPeopleScreen.png" alt="Filtering the people list" width="450" /><br/><sub>Filter people by a chosen field</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Screenshots/ManageUser.png" alt="Manage users screen" width="450" /><br/><sub>Manage users</sub></td>
    <td align="center"><img src="Screenshots/DriversList.png" alt="Manage drivers screen" width="450" /><br/><sub>Manage drivers</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Screenshots/ManageTypeApplications.png" alt="Manage application types" width="450" /><br/><sub>Manage application types</sub></td>
    <td align="center"><img src="Screenshots/ManageTypeTests.png" alt="Manage test types" width="450" /><br/><sub>Manage test types</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Screenshots/AddNewLocalLicenseApplication.png" alt="New local driving license application" width="450" /><br/><sub>New local driving license application</sub></td>
    <td align="center"><img src="Screenshots/VisionTestAppointmentsForm.png" alt="Vision test appointments" width="450" /><br/><sub>Vision test appointments</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Screenshots/ScheduleVisionTest.png" alt="Schedule a vision test" width="450" /><br/><sub>Schedule a test</sub></td>
    <td align="center"><img src="Screenshots/ScheduledVisionTest.png" alt="Record the result of a scheduled vision test" width="450" /><br/><sub>Record a test result</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="Screenshots/ReplacementForDamaged.png" alt="Replacement for a damaged license" width="450" /><br/><sub>Replacement for a damaged license</sub></td>
    <td align="center"><img src="Screenshots/DetainLicesneList.png" alt="List of detained licenses" width="450" /><br/><sub>List of detained licenses</sub></td>
  </tr>
  <tr>
    <td align="center" colspan="2"><img src="Screenshots/ReleaseLicense.png" alt="Release a detained license" width="450" /><br/><sub>Release a detained license</sub></td>
  </tr>
</table>

</details>

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Business Rules](#business-rules)
- [Tech Stack and Architecture](#tech-stack-and-architecture)
- [Database Design](#database-design)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Usage](#usage)
- [Build and CI](#build-and-ci)
- [Known Limitations](#known-limitations)
- [Changelog](#changelog)
- [License](#license)
- [Author](#author)

---

## Overview

**My-DVLD** is a desktop application that models the daily work of a **Driver and Vehicle Licensing Department**. Staff sign in, register people, and process the full life of a driving license: applying for a local license, scheduling and recording the vision, written, and street tests, issuing the first license, and then renewing it, replacing it when it is lost or damaged, detaining and releasing it, or issuing an international license based on it.

The solution is split into three projects (UI, business logic, and data access), and all data is stored in **Microsoft SQL Server**.

**Who it is for:** developers who want to study a layered C# / Windows Forms / SQL Server code base, and anyone exploring how a licensing workflow can be modeled in a desktop application. It is a personal, learning-oriented project and is not deployed anywhere.

---

## Features

### Accounts and users
- Login with credential validation, active/inactive accounts, and a **Remember Me** option.
- User management: add, edit, delete, filter, show details, and change password.
- Account settings for the signed-in user (current user info and change password) and a **Sign Out** action.

### People
- Add, edit, delete, and search people with filtering on a chosen field.
- Person details with a photo, plus quick actions to send an email or call.
- Reusable person card and find-person controls shared across screens.

### Drivers
- List of drivers with the number of active licenses per driver.
- Open a person's details or their full license history from the list.

### Reference data
- Manage **application types** and their fees.
- Manage **test types** (vision, written, street), their descriptions, and fees.

### Local driving license workflow
- Create, edit, cancel, and delete local driving license applications.
- Schedule each test, record its result, and **retake** a failed test with a retake application and fee.
- Issue the **first license** once all tests are passed; the applicant becomes a driver and the application is marked *Completed*.
- Show license details and the applicant's license history from the applications list.

### License services
- **Renew** an expired license.
- **Replace** a lost or damaged license.
- **Detain** a license with a fine, **release** it, and manage the list of detained licenses.
- Issue an **international license** from an eligible local license and list international license applications.

### Interface
- Dark themed UI with a collapsible side menu, custom animations, and double-buffering helpers for smoother grids (`ModrenUI_Interface`).

---

## Business Rules

The rules below are enforced by the business layer and the forms.

| Area | Rule |
| --- | --- |
| New local application | The applicant must meet the minimum age of the selected license class. |
| New local application | A person cannot have two active applications for the same class, or apply for a class they already hold an active license for. |
| Tests | Tests are taken in order: **Vision, Written, Street**. A failed test can be retaken after paying the retake fee. |
| First-time issue | Allowed only after the applicant has passed all three tests (`Passed Tests: 3/3`). |
| License validity | A new or renewed license expires after the license class's default validity length (years). |
| Renewal | Only for a license that is **expired**, **active**, and **not detained**. The old license is deactivated and a new one is issued. |
| Replacement | Only for a license that is **not expired**, **active**, and **not detained**. The new license keeps the original expiration date; the old one is deactivated. |
| Detain / release | A detained license cannot be detained again, only a detained license can be released, and a release is linked to a release application. |
| International license | Requires an **active**, **non-expired**, **non-detained** local license of **class 3**. Valid for **1 year**, and a driver can be issued only one at a time. |

---

## Tech Stack and Architecture

| Category | Technology |
| --- | --- |
| Language | C# |
| Framework | .NET Framework 4.8.1 |
| UI | Windows Forms |
| Database | Microsoft SQL Server (script uses `CONCAT_WS`, which needs SQL Server 2017 or later) |
| Data access | ADO.NET with parameterized commands |
| IDE / solution | Visual Studio, `.slnx` solution format |

### 3-tier architecture

```mermaid
flowchart LR
    UI["DVLD<br/>Windows Forms UI"] --> BL["DVLD_Buisness<br/>Business logic"]
    BL --> DAL["DVLD_DataAccess<br/>Data access"]
    DAL --> DB[("SQL Server<br/>MyDVLD")]
```

| Tier | Project | Responsibility |
| --- | --- | --- |
| Presentation | `DVLD` | Forms, user controls, validation, and the application entry point (`Program.cs` starts `frmLogin`). |
| Business logic | `DVLD_Buisness` | Entity classes (`clsPerson`, `clsUser`, `clsApplication`, `clsLicense`, ...) that hold rules and workflows. |
| Data access | `DVLD_DataAccess` | One static `cls*Data` class per entity running SQL commands, plus `clsDataAccessSettings` for the connection string. |

> `DVLD_Buisness` is the actual folder and assembly name in the repository (including the spelling), so it is kept as is.

---

## Database Design

The database is named **`MyDVLD`** and is created by [`Database/MyDVLDScript.sql`](Database/MyDVLDScript.sql). The script contains **14 tables** and **4 views**.

```mermaid
erDiagram
    Countries ||--o{ People : "nationality"
    People ||--o{ Users : "has account"
    People ||--o{ Drivers : "becomes"
    People ||--o{ Applications : "applies"
    ApplicationTypes ||--o{ Applications : "typed as"
    Applications ||--o{ LocalDrivingLicenseApplications : "extended by"
    LicenseClasses ||--o{ LocalDrivingLicenseApplications : "for class"
    LocalDrivingLicenseApplications ||--o{ TestAppointments : "scheduled"
    TestTypes ||--o{ TestAppointments : "of type"
    Applications ||--o{ TestAppointments : "retake application"
    TestAppointments ||--o{ Tests : "result"
    Drivers ||--o{ Licenses : "holds"
    LicenseClasses ||--o{ Licenses : "of class"
    Applications ||--o{ Licenses : "issued by"
    Drivers ||--o{ InternationalLicenses : "holds"
    Licenses ||--o{ InternationalLicenses : "issued using"
    Applications ||--o{ InternationalLicenses : "issued by"
    Licenses ||--o{ DetainedLicenses : "detained"
    Applications ||--o{ DetainedLicenses : "release application"
```

> Relationships to `Users` through `CreatedByUserID` (and `ReleasedByUserID`) are omitted from the diagram for readability.

<details>
<summary><b>Tables and views</b></summary>

| Table | Purpose |
| --- | --- |
| `People` | Personal data (national number, names, date of birth, gender, contact details, nationality, image path). |
| `Users` | System accounts linked to a person (`UserName`, `Password`, `IsActive`). |
| `Countries` | Nationality lookup. |
| `Drivers` | People who have been issued a license. |
| `ApplicationTypes` | Service types and their fees. |
| `Applications` | Generic application record (applicant, type, status, fees, dates). Status: 1 New, 2 Cancelled, 3 Completed. |
| `LocalDrivingLicenseApplications` | Local license application linked to an application and a license class. |
| `LicenseClasses` | License classes with minimum age, default validity (years), and fees. |
| `TestTypes` | Vision, written, and street test definitions and fees. |
| `TestAppointments` | Scheduled tests, with a locked flag and an optional retake application. |
| `Tests` | Test results for an appointment. |
| `Licenses` | Issued local licenses, with issue reason (first time, renew, replacement for lost, replacement for damaged). |
| `InternationalLicenses` | International licenses linked to the local license they were issued from. |
| `DetainedLicenses` | Detain and release records with fine fees. |

| View | Purpose |
| --- | --- |
| `LocalDrivingLicenseApplicationsView` | Applications list with class, applicant, passed test count, and status text. |
| `DriversView` / `view_DriversInfo` | Drivers list with the number of active licenses. |
| `DetainedLicenseView` | Detained licenses with the license holder's name and national number. |

</details>

---

## Project Structure

```text
My-DVLD/
├── .github/workflows/
│   └── dotnet-desktop.yml        # GitHub Actions workflow (template, see "Build and CI")
├── Database/
│   └── MyDVLDScript.sql          # Schema script: 14 tables and 4 views
├── DVLD/                         # Presentation layer (Windows Forms)
│   ├── Applications/             # Application types, local, international, renew, replacement, release
│   ├── Drivers/                  # Drivers list
│   ├── Global Classes/           # Current user, Remember Me, utilities, validation, crypto helper
│   ├── Licenses/                 # License info, license history, detain, international license info
│   ├── Login/                    # Login form
│   ├── ModrenUI_Interface/       # Animations and UI helpers
│   ├── People/                   # People forms and person cards
│   ├── Resources/                # Icons and images
│   ├── Tests/                    # Test types, scheduling, appointments, test results
│   ├── Users/                    # User forms and user card
│   ├── frmMain.cs                # Main window with the side menu
│   └── Program.cs                # Entry point (starts frmLogin)
├── DVLD_Buisness/                # Business logic layer (14 entity classes)
├── DVLD_DataAccess/              # Data access layer (cls*Data classes and connection settings)
├── Screenshots/                  # Screenshots used in this README
├── .gitignore
├── CHANGELOG.md
└── DVLD.slnx                     # Visual Studio solution
```

---

## Getting Started

### Prerequisites

- **Windows** (Windows Forms on .NET Framework).
- **Visual Studio** with the **.NET desktop development** workload, recent enough to open `.slnx` solutions, and the **.NET Framework 4.8.1** targeting pack.
- **Microsoft SQL Server 2017 or later** and **SQL Server Management Studio (SSMS)**.

### Installation

```bash
git clone https://github.com/mohamed-shaaban-cs/My-DVLD.git
cd My-DVLD
```

### Database setup

1. In SSMS, create an empty database named **`MyDVLD`**.
2. Open [`Database/MyDVLDScript.sql`](Database/MyDVLDScript.sql) and execute it. The script starts with `USE [MyDVLD]` and creates the tables and views.
3. Add the initial data the application needs. The script creates the **schema only**, so the following tables must be filled before the first login:
   - `Countries`, `LicenseClasses`, and `TestTypes` (IDs 1, 2, 3 for vision, written, and street).
   - `ApplicationTypes` with the IDs used by the code: `1` new local license, `2` renew, `3` replacement for lost, `4` replacement for damaged, `5` release detained license, `6` new international license, and `9` retake test.
   - At least one row in `People` and one active row in `Users`, so you can sign in.

### Configuration

The connection string is defined in `DVLD_DataAccess/clsDataAccessSettings.cs` (the `ConnectionString` field). By default it points to a local SQL Server instance (`Server=.`) and the `MyDVLD` database using SQL authentication.

Update it to match your environment. Windows Authentication is recommended for local development:

```csharp
static public string ConnectionString =
    "Server=.;Database=MyDVLD;Integrated Security=True;TrustServerCertificate=True;";
```

> Never commit real credentials to the repository.

### Build and run

1. Open `DVLD.slnx` in Visual Studio.
2. Set **`DVLD`** as the startup project.
3. Build the solution (`Ctrl + Shift + B`) and run it (`F5`). The application opens the login window.

---

## Usage

```mermaid
flowchart LR
    A["Login"] --> B["Add people<br/>and users"]
    B --> C["New local driving<br/>license application"]
    C --> D["Vision, Written,<br/>Street tests"]
    D --> E["Issue license<br/>(first time)"]
    E --> F["Renew, Replace,<br/>Detain / Release"]
    E --> G["International<br/>license (class 3)"]
```

1. **Sign in** from the login window (optionally tick **Remember Me**).
2. Open **People** to add the applicant, and **Users** to manage system accounts.
3. Open **Applications → Driving Licenses Services → New Driving License → Local License** to create an application for a person and a license class.
4. Open **Applications → Manage Applications → Local Driving License Applications**, right-click the application, and use **Schedule Tests** to schedule and record the vision, written, and street tests in order.
5. Right-click the application and choose **Issue Driving License (First Time)**. The person becomes a driver and the application is marked *Completed*.
6. Use **Show License** and **Show Person License History** to review what was issued.
7. Use **Renew Driving License**, **Replacement for Lost or Damaged License**, **Detain Licenses**, **Release Detained License**, or **International License** from the Applications menu for later services.

---

## Build and CI

The repository contains `.github/workflows/dotnet-desktop.yml`, which is the default GitHub **.NET Core Desktop** template. It still references placeholder names (`My-DVLD.sln`, `MyTests/MyTests.csproj`, and a packaging project) that do not exist in this solution, so it is not yet configured to build this project. Build and run the solution from Visual Studio as described above.

---

## Known Limitations

- The database script contains the schema only; reference data and a first user must be added manually (see [Database setup](#database-setup)).
- Passwords are stored as plain text in the `Users` table, and the connection string is hard-coded in source. This is acceptable for a learning project but not for production use.
- **Remember Me** stores the username and password, encrypted with a fixed key in the source code, in a `data.txt` file next to the executable.
- No automated tests are included.
- The GitHub Actions workflow is an unconfigured template (see [Build and CI](#build-and-ci)).
- Windows only, because the UI uses Windows Forms on .NET Framework.

---

## Changelog

Notable changes are listed in [CHANGELOG.md](CHANGELOG.md).

---

## License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.

---

## Author

**Mohamed Shaaban**

<p>
  <a href="https://github.com/mohamed-shaaban-cs"><img alt="GitHub" src="https://img.shields.io/badge/GitHub-mohamed--shaaban--cs-181717?style=for-the-badge&logo=github&logoColor=white" /></a>
  <a href="https://www.linkedin.com/in/mohamed-shaaban-cs"><img alt="LinkedIn" src="https://img.shields.io/badge/LinkedIn-mohamed--shaaban--cs-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white" /></a>
</p>
