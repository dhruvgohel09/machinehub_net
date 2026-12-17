# MachineHub (ASP.NET Web Forms)

## Open and run
1. Extract the ZIP while preserving the `machinehub` folder structure.
2. Open `machinehub.slnx` in a compatible Visual Studio version, or open `machinehub.csproj` directly.
3. Restore NuGet packages if Visual Studio asks, then build the project.
4. Run with IIS Express. The project targets .NET Framework 4.7.2.

## User-panel improvements in this package
- Rental buttons on the equipment listing now lead to the delivery/details form.
- Booking list search filters the visible booking cards by booking ID, equipment, and site.
- Booking list/detail pages stop processing after redirecting unauthenticated visitors to login.
- Account settings require login, validate name/phone, load the registered email and saved phone, and persist name/phone updates in `App_Data/users.txt`.
- Added/retained explanatory comments around authentication, validation, profile updates, and filtering.
- Replaced sample personal information in the account form with actual account values / blank optional fields.

## Important project limitation
The current project uses a text-file user store and the booking list/detail screens still contain demonstration booking cards rather than a database-backed booking repository. Profile name and phone are saved; company and address are kept in the current session. Password-reset pages do not yet send a real email OTP because no email provider/configuration is supplied. Configure an email service and implement OTP delivery before using password reset in production.

## Quick manual test checklist
- Register a new account with valid details, then log in.
- Try an invalid name, email, phone, and password; ensure validation blocks submission.
- Open Equipment and use Rent; it should open the delivery/details form.
- Open Account, update name and phone, save, and refresh to confirm persistence.
- Open My Bookings and search by booking ID/equipment name.
- Sign out and verify My Bookings, Booking Detail, Booking Form, and Account redirect to Login.

## Key Modules & Features
- **Equipment Catalog & Detail (`Machines.aspx`, `EquipmentDetail.aspx`, `Gallery.aspx`):** Browse machinery by category, view specifications, inspect gallery photos, and proceed to rental date selection.
- **Interactive Date & Cost Estimator (`SelectDate.aspx`):** Responsive calendar with month navigation, 1-day/multi-day range selection, and real-time GST/delivery cost calculation.
- **Database-Driven Auth & Settings (`Login.aspx`, `DbHelper.cs`):** PBKDF2-hashed authentication backed by `MachineHubDB` LocalDB with configurable site settings (`dbo.SiteSettings`).
- **Admin Portal (`Admin/`):** Dedicated management dashboard for equipment, categories, bookings, rental records, customers, reports, and settings.

## Tech Stack
- ASP.NET Web Forms (.NET Framework 4.7.2), SQL Server LocalDB (`MachineHubDB.mdf`), Custom CSS & JavaScript.
