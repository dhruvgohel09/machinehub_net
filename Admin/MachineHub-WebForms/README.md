# Machine Hub — ASP.NET Web Forms Admin Panel

આ project **ASP.NET Web Forms, .NET Framework 4.8 અને C#**માં છે.

## Run કરવાના steps

1. ZIP extract કરો.
2. Visual Studioમાં `MachineHub.sln` ખોલો.
3. Visual Studio Installerમાં **ASP.NET and web development** workload અને **.NET Framework 4.8 targeting pack** ઉપલબ્ધ હોવા જોઈએ.
4. Solution Explorerમાં `Login.aspx` પર right-click કરીને **Set As Start Page** કરો.
5. **F5** દબાવો અથવા IIS Express Run button દબાવો.

આ files VS Codeમાં HTML તરીકે double-click કરીને ચલાવી શકાતી નથી; Web Forms માટે Windows પર ASP.NET/.NET Framework server જોઈએ.

## Demo login

- Email: `admin@machinehub.com`
- Password: `Admin@123`

Settingsમાં name, email, phone, location અને password બદલી શકો છો. Email/password બદલ્યા પછી આગલા login માટે નવા credentials વાપરો.

## Page order

| ક્રમ | Page | Design file | C# file |
| --- | --- | --- | --- |
| 1 | Admin Login | Login.aspx | Login.aspx.cs |
| 2 | Dashboard | Dashboard.aspx | Dashboard.aspx.cs |
| 3 | Equipment Inventory | Equipment.aspx | Equipment.aspx.cs |
| 4 | Equipment Categories | Categories.aspx | Categories.aspx.cs |
| 5 | Customers | Customers.aspx | Customers.aspx.cs |
| 6 | Bookings | Bookings.aspx | Bookings.aspx.cs |
| 7 | Rental Records | RentalRecords.aspx | RentalRecords.aspx.cs |
| 8 | Reports & Analytics | Reports.aspx | Reports.aspx.cs |
| 9 | Administrator Profile / Settings | Settings.aspx | Settings.aspx.cs |

દરેક page સાથેનું `.designer.cs` file server controls declare કરે છે. તેને projectમાં રાખવું જરૂરી છે. ZIPમાં આ files પહેલેથી છે.

`Admin.Master`માં common sidebar, header, search અને logout છે. `Content/admin.css` બધા pagesની theme માટે છે; `Scripts/admin.js` password toggle, mobile menu અને table pagination માટે છે.

## Existing Web Forms projectમાં મૂકવું હોય તો

તમારો project **ASP.NET Web Application (.NET Framework)** અને target **4.8** હોવો જોઈએ. Pagesનાં `.aspx`, `.aspx.cs` અને `.designer.cs` files સાથે add કરો. `Admin.Master`નાં ત્રણ files, `Infrastructure`, `Content` અને `Scripts` folders પણ add કરો. Referencesમાં `System.Web.Extensions` અને `System.Core` હોવા જોઈએ.

Codeમાં `MachineHub` namespace અને `Inherits="MachineHub..."` names એકબીજા સાથે match થાય છે; projectનું display name અલગ હોય તો પણ આ namespace જ રાખી શકો છો.

Existing `Web.config` હોય તો authentication, authorization અને framework settings સમજથી merge કરો. તમારા જૂના configને અંધાધૂંધ replace ન કરો. નવા project માટે ZIPમાં આપેલો complete config વાપરો.

**ASP.NET Web Site** template વાપરતા હો તો તેનું `CodeFile`/`App_Code` structure અલગ છે. આ ZIP precompiled **Web Application** structure માટે છે.

## Included behaviour

- Admin login, remember me, password visibility and logout.
- Protected admin pages and session-bound ViewState.
- Equipment/category/customer add, edit, delete and validation.
- Search, status/category filters and table pagination.
- Booking creation, inclusive daily-rate calculation, overlap checks, approval, cancellation and completion.
- Rental payment recording and CSV exports.
- Monthly reports calculated from stored records.
- Profile editing and password changes.

## Data and scope

Data `App_Data/MachineHub.json`માં પ્રથમ request વખતે sample records સાથે બનાવવામાં આવે છે અને changes પછી save થાય છે. SQL Server/database connection આ versionમાં નથી. `App_Data` writable હોવું જોઈએ.

આ એક સ્થાનિક college-project demo છે. Password salted PBKDF2 hash તરીકે store થાય છે. Demo accountને real data માટે વાપરતા પહેલાં credentials બદલો.

બીજા pagesના counts અને amounts stored recordsમાંથી ગણાય છે, એટલે screenshotsનાં decorative totalsથી અલગ હોઈ શકે છે. Date rangesમાં start અને end બંને દિવસ bill થાય છે. Booking history સાથે જોડાયેલા equipment/customer records delete કરવા કરતાં retained રહે છે.

તમારી અગાઉની સૂચના મુજબ Loginમાં ઉપર Machine Hub logo અને centered form રાખ્યાં છે. Loginની construction background photo, User Login tab અને Request Access backend આ admin-only packageમાં સામેલ નથી. Forgot Password હાલમાં administratorને સંપર્ક કરવા માટેનો message બતાવે છે; email reset workflow implement થયેલો નથી. Original font/icon source assets મળેલા નથી, એટલે local SVG icons અને Segoe UI fallback વપરાય છે.

## Verification

Project references, server-control declarations, page-event handler names, associated labels, local navigation/assets, XML and JavaScript syntax were checked. The ASP.NET/.NET Framework runtime and Windows IIS Express are unavailable in the authoring environment, so the project has **not been compiled or run here**. Verify the Windows build with F5 in Visual Studio before submitting it.

## Microsoft references

- [Create a Web Forms project and run it in Visual Studio](https://learn.microsoft.com/en-us/aspnet/web-forms/overview/getting-started/getting-started-with-aspnet-45-web-forms/create-the-project)
- [Forms authentication](https://learn.microsoft.com/en-us/aspnet/web-forms/overview/older-versions-security/introduction/an-overview-of-forms-authentication-cs)
