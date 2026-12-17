# Changelog

## [2026-12-04]

_Covers 2026-11-23 to 2026-12-04._

### Features

- Added the **Drivers** module: a manage-drivers list showing the number of active licenses per driver, with quick access to person details and license history.
- Added **international licenses**: a new international license application form, reusable application-info and license-info controls, a driver international license info form, and a list of international license applications.
- Added a reusable local driver license info control with a license filter.
- Added the **Renew Local License** application form.
- Added the **Replacement for Damaged or Lost License** form.
- Added the **Detain License**, **Release Detained License**, and **List Detained Licenses** forms, including fines and release applications.

### Chores

- Refactored business-logic and data-access code for drivers, licenses, detained licenses, international licenses, and license renewal.
- Reviewed and polished the new license-service forms and controls.

### Documentation

- Rewrote `README.md` with a screenshots gallery, feature overview, business rules, ER diagram, setup instructions, and a usage guide.
- Added 21 screenshots in `Screenshots/`.
- Added `Database/MyDVLDScript.sql`, the schema script for the `MyDVLD` database (14 tables and 4 views).
- Added the MIT license.
- Added author links (GitHub and LinkedIn).

### Breaking Changes

- None identified in the recent commits.

## [2026-11-22]

_Covers 2026-11-07 to 2026-11-22._

### Features

- Added test scheduling and test taking: a test appointments list, a schedule-test form and control, and a take-test form and control (vision, written, and street tests).
- Added first-time driver license issuance. The applicant becomes a driver and the application is marked as completed.
- Added the local driver license info screen and the driver license history screen.

### Bug Fixes

- Fixed bugs in the schedule-test control and in the new local driving license application form.

### Chores

- Refactored the schedule-test, test appointments, take-test, issue-license, license-info, and license-history forms and controls.

### Breaking Changes

- None identified in the recent commits.

## [2026-10-28]

_Covers 2026-09-12 to 2026-10-28._

### Features

- Added the general application base class in the business and data-access layers.
- Added the new and edit local driving license application form.
- Added the local driving license applications list with Edit, Delete, Cancel, and Schedule Tests actions in its context menu.
- Added a reusable application basic-info control, a local driving license application info control, and an application info form.

### Bug Fixes

- Fixed a casting issue in the application class.
- Fixed the local driving license application info control showing empty data.

### Chores

- Updated the license business class and the applications list to support the new application flow.

### Breaking Changes

- None identified in the recent commits.

## [2026-09-08]

### Features

- Added management screens for application types and test types, including create, update, list, and validation workflows.
- Added user management, user details, password changes, and account settings.
- Added login validation, password protection, and a Remember Me option.
- Added people search, detailed person profiles, filtering, and improved people management screens.
- Added reusable person and user cards, updated application resources, and refreshed the desktop application's visual assets.

### Bug Fixes

- Corrected test type creation and update behavior so changes are saved and reflected consistently.
- Fixed application type form flows and validation issues in the existing screens.
- Corrected image handling for person records and improved person information reset and loading behavior.
- Fixed login, user-management, and legacy form-flow issues discovered during the recent feature work.

### Chores

- Refactored person, user, and application data-access and business-layer code for the updated forms.
- Improved shared UI controls, validation, resource registration, and form layouts.
- Added GitHub Actions support for the .NET desktop build and updated workflow environment paths.
- Renamed `Gendor` to `Gender` throughout the application.

### Breaking Changes

- None identified in the recent commits.
