# Machine Hub — Page-wise ASP.NET Web Forms Code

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


---

દરેક page નીચે તેનું title, file name અને સંપૂર્ણ code છે. પહેલા ZIPનો project ખોલવો સૌથી સરળ છે. Code copy કરીને બનાવવું હોય તો common files પણ જરૂરી છે.


## 01. Admin Login


### Admin Login — Login.aspx

```html
<%@ Page Title="Admin Login" Language="C#" AutoEventWireup="false" CodeBehind="Login.aspx.cs" Inherits="MachineHub.Login" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Admin Login | Machine Hub</title>
    <link runat="server" href="~/Content/admin.css" rel="stylesheet" />
</head>
<body class="login-page">
<form id="loginForm" runat="server">
    <header class="login-header"><a href="Login.aspx" class="brand brand-light"><span class="brand-icon"><svg class="icon" aria-hidden="true"><use href="Content/icons.svg#tools" /></svg></span><span>Machine<span class="accent">Hub</span><small>Admin Panel</small></span></a></header>
    <main class="login-main">
        <section class="login-card" aria-labelledby="loginHeading">
            <h1 id="loginHeading">Welcome Back</h1>
            <p>Enter your credentials to access your portal.</p>
            <div class="login-tab">Admin Login</div>
            <asp:Label ID="lblMessage" runat="server" CssClass="login-message" role="alert" />
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtEmail" Text="EMAIL ADDRESS" />
                <div class="input-with-icon"><svg class="icon" aria-hidden="true"><use href="Content/icons.svg#mail" /></svg><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="200" placeholder="admin@machinehub.com" autocomplete="username" /></div>
            </div>
            <div class="field">
                <div class="label-row"><asp:Label runat="server" AssociatedControlID="txtPassword" Text="PASSWORD" /><asp:LinkButton ID="btnForgot" runat="server" OnClick="Forgot_Click" CausesValidation="false" Text="Forgot Password?" /></div>
                <div class="input-with-icon"><svg class="icon" aria-hidden="true"><use href="Content/icons.svg#lock" /></svg><asp:TextBox ID="txtPassword" runat="server" ClientIDMode="Static" TextMode="Password" placeholder="Enter your password" autocomplete="current-password" /><button type="button" class="icon-button password-toggle" data-password="txtPassword" aria-label="Show password" aria-pressed="false"><svg class="icon" aria-hidden="true"><use href="Content/icons.svg#eye" /></svg></button></div>
            </div>
            <asp:CheckBox ID="chkRemember" runat="server" Text="Remember me" CssClass="remember" />
            <asp:Button ID="btnLogin" runat="server" Text="Login →" OnClick="Login_Click" CssClass="button primary login-button" />
            <div class="login-footer">Authorized administrators only.</div>
        </section>
    </main>
</form>
<script src="Scripts/admin.js"></script>
</body>
</html>

```


### Admin Login — Login.aspx.cs

```csharp
// Page 01: Admin Login — Login.aspx.cs
using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace MachineHub
{
    public partial class Login : Page
    {
        protected override void OnInit(EventArgs e)
        {
            ViewStateUserKey = Session.SessionID;
            base.OnInit(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsPostBack && Request.IsAuthenticated && User.Identity.Name == "machinehub-admin")
                Response.Redirect("Dashboard.aspx");
        }

        protected void Login_Click(object sender, EventArgs e)
        {
            DateTime? lockedUntil = Session["LoginLockedUntil"] as DateTime?;
            if (lockedUntil.HasValue && lockedUntil.Value > DateTime.UtcNow)
            {
                lblMessage.Text = "Please wait a minute before trying again.";
                return;
            }
            if (lockedUntil.HasValue)
            {
                Session.Remove("LoginLockedUntil");
                Session.Remove("LoginFailures");
            }
            var admin = DemoStore.Read().Admin;
            if (!string.Equals(txtEmail.Text.Trim(), admin.Email, StringComparison.OrdinalIgnoreCase) || !DemoStore.CheckPassword(txtPassword.Text, admin.PasswordHash))
            {
                int failures = (int)(Session["LoginFailures"] ?? 0) + 1;
                Session["LoginFailures"] = failures;
                if (failures >= 6) Session["LoginLockedUntil"] = DateTime.UtcNow.AddMinutes(1);
                lblMessage.Text = "Invalid email address or password.";
                return;
            }
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SetAuthCookie("machinehub-admin", chkRemember.Checked);
            Response.Redirect("Dashboard.aspx");
        }

        protected void Forgot_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Contact the Machine Hub administrator to request a password reset.";
        }
    }
}

```


### Admin Login — Login.aspx.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class Login
    {
        protected System.Web.UI.WebControls.Label lblMessage;
        protected System.Web.UI.WebControls.TextBox txtEmail;
        protected System.Web.UI.WebControls.LinkButton btnForgot;
        protected System.Web.UI.WebControls.TextBox txtPassword;
        protected System.Web.UI.WebControls.CheckBox chkRemember;
        protected System.Web.UI.WebControls.Button btnLogin;
        protected System.Web.UI.HtmlControls.HtmlForm loginForm;
    }
}

```


## 02. Admin Dashboard


### Admin Dashboard — Dashboard.aspx

```html
<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="false" CodeBehind="Dashboard.aspx.cs" Inherits="MachineHub.Dashboard" %>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header"><div><h1>Welcome, Admin 👋</h1><p>Here's what's happening with your equipment today.</p></div><div class="header-actions"><a class="button outline" href="Equipment.aspx"><svg class="icon"><use href="Content/icons.svg#tools" /></svg>Manage Equipment</a><a class="button primary" href="Equipment.aspx?add=1">＋ ADD EQUIPMENT</a></div></div>
    <div class="stats stats-five">
        <article class="stat"><span class="stat-icon"><svg class="icon"><use href="Content/icons.svg#tools" /></svg></span><h2>TOTAL EQUIPMENT</h2><strong><%= EquipmentCount %></strong></article>
        <article class="stat"><span class="stat-icon green"><svg class="icon"><use href="Content/icons.svg#check-circle" /></svg></span><h2>AVAILABLE</h2><strong><%= AvailableCount %></strong></article>
        <article class="stat"><span class="stat-icon blue"><svg class="icon"><use href="Content/icons.svg#users" /></svg></span><h2>TOTAL CUSTOMERS</h2><strong><%= CustomerCount %></strong></article>
        <article class="stat"><span class="stat-icon orange"><svg class="icon"><use href="Content/icons.svg#receipt" /></svg></span><h2>ACTIVE BOOKINGS</h2><strong><%= BookingCount %></strong></article>
        <article class="stat dark"><span class="stat-icon orange-solid">₹</span><h2>TOTAL REVENUE</h2><strong><%= Money(Revenue) %></strong></article>
    </div>
    <section class="panel"><div class="panel-heading"><h2>Recent Booking Requests</h2><a class="text-link" href="Bookings.aspx">VIEW ALL</a></div><div class="table-scroll"><table class="data-table paginated" data-page-size="2"><thead><tr><th>EQUIPMENT</th><th>CUSTOMER</th><th>DATES</th><th>AMOUNT</th><th>STATUS</th><th class="right">ACTIONS</th></tr></thead><tbody>
        <asp:Repeater ID="rptBookings" runat="server" OnItemCommand="Booking_Command"><ItemTemplate><tr><td><div class="item-name"><span class="equipment-icon"><svg class="icon"><use href="Content/icons.svg#tools" /></svg></span><strong><%#: Eval("Equipment") %></strong></div></td><td><%#: Eval("Customer") %></td><td><%#: Eval("Dates") %></td><td class="amount"><%#: Eval("Amount") %></td><td><span class='badge <%# Badge(Eval("Status")) %>'><%#: Eval("Status") %></span></td><td><div class="row-actions"><asp:LinkButton runat="server" CommandName="Approve" CommandArgument='<%# Eval("Id") %>' Visible='<%# Eval("CanApprove") %>' CssClass="action approve" ToolTip="Approve booking">✓</asp:LinkButton><asp:LinkButton runat="server" CommandName="Cancel" CommandArgument='<%# Eval("Id") %>' Visible='<%# Eval("CanCancel") %>' CssClass="action danger" ToolTip="Cancel booking" OnClientClick="return confirm('Cancel this booking?');">×</asp:LinkButton><a class="text-link" href='Bookings.aspx?id=<%# Eval("Id") %>'>VIEW</a></div></td></tr></ItemTemplate></asp:Repeater>
    </tbody></table></div><div class="table-footer" data-pagination></div></section>
</asp:Content>

```


### Admin Dashboard — Dashboard.aspx.cs

```csharp
// Page 02: Admin Dashboard — Dashboard.aspx.cs
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Dashboard : AdminPage
    {
        public int EquipmentCount, AvailableCount, CustomerCount, BookingCount;
        public decimal Revenue;
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); BindData(); }
        private void BindData()
        {
            var d = DemoStore.Read();
            EquipmentCount = d.Equipment.Count;
            AvailableCount = d.Equipment.Count(x => DemoStore.Availability(d, x) == "Available" && d.Categories.Single(c => c.Id == x.CategoryId).Active);
            CustomerCount = d.Customers.Count;
            BookingCount = d.Bookings.Count(x => x.Status == "Pending" || x.Status == "Approved");
            Revenue = d.Bookings.Where(x => x.Paid && x.Status != "Cancelled").Sum(x => x.Amount);
            rptBookings.DataSource = DemoStore.BookingRows(d, d.Bookings.Where(b => (b.Status == "Pending" || b.Status == "Approved") && (Matches(DemoStore.EquipmentName(d, b.EquipmentId)) || Matches(DemoStore.CustomerName(d, b.CustomerId)))).OrderByDescending(b => b.Id));
            rptBookings.DataBind();
        }
        protected void Booking_Command(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            Save(d =>
            {
                if (e.CommandName == "Approve") DemoStore.Approve(d, id);
                else if (e.CommandName == "Cancel")
                {
                    var b = d.Bookings.Single(x => x.Id == id);
                    if (b.Status != "Pending" && b.Status != "Approved") throw new InvalidOperationException("This booking cannot be cancelled.");
                    if (b.Paid) throw new InvalidOperationException("A paid booking requires a refund before cancellation.");
                    b.Status = "Cancelled";
                }
            }, "Booking updated.");
            BindData();
        }
    }
}

```


### Admin Dashboard — Dashboard.aspx.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class Dashboard
    {
        protected System.Web.UI.WebControls.Content PageContent;
        protected System.Web.UI.WebControls.Repeater rptBookings;
    }
}

```


## 03. Equipment Inventory


### Equipment Inventory — Equipment.aspx

```html
<%@ Page Title="Equipment Inventory" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="false" CodeBehind="Equipment.aspx.cs" Inherits="MachineHub.Equipment" %>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header"><div><h1>Equipment Inventory</h1><p>Manage and track your heavy machinery fleet.</p></div><asp:Button ID="btnAdd" runat="server" Text="＋ ADD EQUIPMENT" CssClass="button primary" OnClick="Add_Click" /></div>
    <asp:Panel ID="pnlEditor" runat="server" Visible="false" CssClass="panel editor">
        <h2><asp:Literal ID="litEditorTitle" runat="server" Text="Add Equipment" /></h2>
        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
        <div class="form-grid">
            <div class="field"><asp:Label runat="server" AssociatedControlID="txtName" Text="Equipment Name" /><asp:TextBox ID="txtName" runat="server" MaxLength="200" /></div>
            <div class="field"><asp:Label runat="server" AssociatedControlID="txtCode" Text="Equipment Code" /><asp:TextBox ID="txtCode" runat="server" MaxLength="200" /></div>
            <div class="field"><asp:Label runat="server" AssociatedControlID="ddlCategory" Text="Category" /><asp:DropDownList ID="ddlCategory" runat="server" /></div>
            <div class="field"><asp:Label runat="server" AssociatedControlID="txtLocation" Text="Location" /><asp:TextBox ID="txtLocation" runat="server" MaxLength="200" /></div>
            <div class="field"><asp:Label runat="server" AssociatedControlID="txtPrice" Text="Price Per Day (₹)" /><asp:TextBox ID="txtPrice" runat="server" TextMode="Number" step="0.01" min="1" /></div>
            <div class="field"><asp:Label runat="server" AssociatedControlID="ddlAvailability" Text="Status" /><asp:DropDownList ID="ddlAvailability" runat="server"><asp:ListItem>Available</asp:ListItem><asp:ListItem>Maintenance</asp:ListItem></asp:DropDownList></div>
        </div>
        <div class="header-actions"><asp:Button ID="btnSave" runat="server" Text="Save Equipment" CssClass="button primary" OnClick="Save_Click" /><asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="button outline" OnClick="Cancel_Click" /></div>
    </asp:Panel>
    <section class="panel filters"><div class="field"><asp:Label runat="server" AssociatedControlID="ddlFilterCategory" Text="CATEGORY" /><asp:DropDownList ID="ddlFilterCategory" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="ddlFilterStatus" Text="STATUS" /><asp:DropDownList ID="ddlFilterStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed"><asp:ListItem Value="">Any Status</asp:ListItem><asp:ListItem>Available</asp:ListItem><asp:ListItem>Rented</asp:ListItem><asp:ListItem>Maintenance</asp:ListItem></asp:DropDownList></div></section>
    <section class="panel"><div class="table-scroll"><table class="data-table paginated" data-page-size="3"><thead><tr><th>EQUIPMENT</th><th>CATEGORY</th><th>LOCATION</th><th class="right">PRICE/DAY</th><th>AVAILABILITY</th><th class="right">ACTIONS</th></tr></thead><tbody>
        <asp:Repeater ID="rptEquipment" runat="server" OnItemCommand="Equipment_Command"><ItemTemplate><tr><td><div class="item-name"><span class="equipment-icon"><svg class="icon"><use href="Content/icons.svg#truck" /></svg></span><div><strong><%#: Eval("Name") %></strong><small><%#: Eval("Code") %></small></div></div></td><td><%#: Eval("Category") %></td><td><%#: Eval("Location") %></td><td class="amount right"><%#: Eval("Price") %></td><td><span class='badge <%# Badge(Eval("Status")) %>'><%#: Eval("Status") %></span></td><td><div class="row-actions"><asp:LinkButton runat="server" CssClass="action" CommandName="Edit" CommandArgument='<%# Eval("Id") %>' ToolTip="Edit equipment">Edit</asp:LinkButton><asp:LinkButton runat="server" CssClass="action danger" CommandName="Delete" CommandArgument='<%# Eval("Id") %>' ToolTip="Delete equipment" OnClientClick="return confirm('Delete this equipment?');">Delete</asp:LinkButton></div></td></tr></ItemTemplate></asp:Repeater>
    </tbody></table></div><div class="table-footer" data-pagination></div></section>
</asp:Content>

```


### Equipment Inventory — Equipment.aspx.cs

```csharp
// Page 03: Equipment Inventory — Equipment.aspx.cs
using System;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Equipment : AdminPage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsPostBack)
            {
                var d = DemoStore.Read();
                ddlCategory.DataSource = d.Categories;
                ddlCategory.DataTextField = "Name"; ddlCategory.DataValueField = "Id"; ddlCategory.DataBind();
                ddlFilterCategory.DataSource = d.Categories;
                ddlFilterCategory.DataTextField = "Name"; ddlFilterCategory.DataValueField = "Id"; ddlFilterCategory.DataBind();
                ddlFilterCategory.Items.Insert(0, new ListItem("All Categories", ""));
                if (Request.QueryString["add"] == "1") OpenEditor();
            }
            BindData();
        }

        private void BindData()
        {
            var d = DemoStore.Read();
            rptEquipment.DataSource = d.Equipment.Where(x => (Matches(x.Name) || Matches(x.Code) || Matches(x.Location)) && (ddlFilterCategory.SelectedValue == "" || x.CategoryId.ToString() == ddlFilterCategory.SelectedValue) && (ddlFilterStatus.SelectedValue == "" || DemoStore.Availability(d, x) == ddlFilterStatus.SelectedValue))
                .Select(x => new { x.Id, x.Name, x.Code, Category = DemoStore.CategoryName(d, x.CategoryId), x.Location, Price = Money(x.PricePerDay), Status = DemoStore.Availability(d, x) });
            rptEquipment.DataBind();
        }

        private void OpenEditor(EquipmentItem item = null)
        {
            pnlEditor.Visible = true; hdnId.Value = (item?.Id ?? 0).ToString();
            litEditorTitle.Text = item == null ? "Add Equipment" : "Edit Equipment";
            txtName.Text = item?.Name ?? ""; txtCode.Text = item?.Code ?? ""; txtLocation.Text = item?.Location ?? "";
            txtPrice.Text = (item?.PricePerDay ?? 0).ToString(CultureInfo.InvariantCulture);
            if (item != null) ddlCategory.SelectedValue = item.CategoryId.ToString();
            ddlAvailability.SelectedValue = item?.Status ?? "Available";
        }
        protected void Add_Click(object sender, EventArgs e) { OpenEditor(); }
        protected void Cancel_Click(object sender, EventArgs e) { pnlEditor.Visible = false; }
        protected void Filter_Changed(object sender, EventArgs e) { BindData(); }

        protected void Save_Click(object sender, EventArgs e)
        {
            bool saved = Save(d =>
            {
                int id;
                if (!int.TryParse(hdnId.Value, out id)) throw new InvalidOperationException("Invalid equipment.");
                decimal price;
                if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price <= 0 || price > 10000000) throw new InvalidOperationException("Enter a valid daily price greater than zero.");
                string code = Required(txtCode.Text, "Equipment code");
                if (d.Equipment.Any(x => x.Id != id && x.Code.Equals(code, StringComparison.OrdinalIgnoreCase))) throw new InvalidOperationException("Equipment code already exists.");
                int categoryId = int.Parse(ddlCategory.SelectedValue);
                if (!d.Categories.Any(x => x.Id == categoryId)) throw new InvalidOperationException("Choose a valid category.");
                var x = id == 0 ? new EquipmentItem { Id = d.Equipment.Select(t => t.Id).DefaultIfEmpty(0).Max() + 1 } : d.Equipment.Single(t => t.Id == id);
                if (ddlAvailability.SelectedValue == "Maintenance" && d.Bookings.Any(b => b.EquipmentId == x.Id && b.Status == "Approved" && b.EndDate.Date >= DateTime.Today)) throw new InvalidOperationException("Complete or cancel approved bookings before marking this machine for maintenance.");
                x.Name = Required(txtName.Text, "Equipment name"); x.Code = code; x.Location = Required(txtLocation.Text, "Location");
                x.CategoryId = categoryId; x.PricePerDay = price; x.Status = ddlAvailability.SelectedValue;
                if (id == 0) d.Equipment.Add(x);
            });
            if (saved) pnlEditor.Visible = false;
            BindData();
        }

        protected void Equipment_Command(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Edit") OpenEditor(DemoStore.Read().Equipment.Single(x => x.Id == id));
            else if (e.CommandName == "Delete")
            {
                Save(d =>
                {
                    if (d.Bookings.Any(x => x.EquipmentId == id)) throw new InvalidOperationException("Equipment with booking history cannot be deleted.");
                    d.Equipment.RemoveAll(x => x.Id == id);
                }, "Equipment deleted.");
                BindData();
            }
        }
    }
}

```


### Equipment Inventory — Equipment.aspx.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class Equipment
    {
        protected System.Web.UI.WebControls.Content PageContent;
        protected System.Web.UI.WebControls.Button btnAdd;
        protected System.Web.UI.WebControls.Panel pnlEditor;
        protected System.Web.UI.WebControls.Literal litEditorTitle;
        protected System.Web.UI.WebControls.HiddenField hdnId;
        protected System.Web.UI.WebControls.TextBox txtName;
        protected System.Web.UI.WebControls.TextBox txtCode;
        protected System.Web.UI.WebControls.DropDownList ddlCategory;
        protected System.Web.UI.WebControls.TextBox txtLocation;
        protected System.Web.UI.WebControls.TextBox txtPrice;
        protected System.Web.UI.WebControls.DropDownList ddlAvailability;
        protected System.Web.UI.WebControls.Button btnSave;
        protected System.Web.UI.WebControls.Button btnCancel;
        protected System.Web.UI.WebControls.DropDownList ddlFilterCategory;
        protected System.Web.UI.WebControls.DropDownList ddlFilterStatus;
        protected System.Web.UI.WebControls.Repeater rptEquipment;
    }
}

```


## 04. Equipment Categories


### Equipment Categories — Categories.aspx

```html
<%@ Page Title="Equipment Categories" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="false" CodeBehind="Categories.aspx.cs" Inherits="MachineHub.Categories" %>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header"><div><h1>Equipment Categories</h1><p>Manage and organize your rental fleet classifications.</p></div><asp:Button ID="btnAdd" runat="server" Text="＋ ADD NEW CATEGORY" CssClass="button primary" OnClick="Add_Click" /></div>
    <asp:Panel ID="pnlEditor" runat="server" Visible="false" CssClass="panel editor"><h2>Category Details</h2><asp:HiddenField ID="hdnId" runat="server" Value="0" /><div class="form-grid"><div class="field"><asp:Label runat="server" AssociatedControlID="txtName" Text="Category Name" /><asp:TextBox ID="txtName" runat="server" MaxLength="200" /></div><div class="field checkbox-field"><asp:CheckBox ID="chkActive" runat="server" Text="Active category" Checked="true" /></div></div><div class="header-actions"><asp:Button ID="btnSave" runat="server" Text="Save Category" CssClass="button primary" OnClick="Save_Click" /><asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="button outline" OnClick="Cancel_Click" /></div></asp:Panel>
    <div class="stats stats-three"><article class="stat horizontal"><span class="stat-icon"><svg class="icon"><use href="Content/icons.svg#categories" /></svg></span><div><h2>TOTAL CATEGORIES</h2><strong><%= CategoryCount %></strong></div></article><article class="stat horizontal"><span class="stat-icon"><svg class="icon"><use href="Content/icons.svg#box" /></svg></span><div><h2>TOTAL ACTIVE ITEMS</h2><strong><%= ActiveItemCount %></strong></div></article><article class="stat horizontal"><span class="stat-icon orange"><svg class="icon"><use href="Content/icons.svg#trend" /></svg></span><div><h2>TOP PERFORMING</h2><strong class="category-value"><%: TopCategory %></strong></div></article></div>
    <section class="panel"><div class="panel-heading"><h2>All Categories</h2><div class="header-actions"><asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" aria-label="Filter category status"><asp:ListItem Value="">All Statuses</asp:ListItem><asp:ListItem>Active</asp:ListItem><asp:ListItem>Inactive</asp:ListItem></asp:DropDownList><asp:Button ID="btnExport" runat="server" Text="↓ Export" CssClass="button outline" OnClick="Export_Click" /></div></div><div class="table-scroll"><table class="data-table paginated" data-page-size="5"><thead><tr><th>CATEGORY NAME</th><th>TOTAL ITEMS</th><th>AVG. RENTAL RATE (DAILY)</th><th>STATUS</th><th class="right">ACTIONS</th></tr></thead><tbody>
        <asp:Repeater ID="rptCategories" runat="server" OnItemCommand="Category_Command"><ItemTemplate><tr><td><strong><%#: Eval("Name") %></strong></td><td><%#: Eval("Items") %> items</td><td><%#: Eval("Rate") %></td><td><span class='badge <%# Badge(Eval("Status")) %>'><%#: Eval("Status") %></span></td><td><div class="row-actions"><asp:LinkButton runat="server" CommandName="Edit" CommandArgument='<%# Eval("Id") %>' CssClass="action">Edit</asp:LinkButton><asp:LinkButton runat="server" CommandName="Delete" CommandArgument='<%# Eval("Id") %>' CssClass="action danger" OnClientClick="return confirm('Delete this category?');">Delete</asp:LinkButton></div></td></tr></ItemTemplate></asp:Repeater>
    </tbody></table></div><div class="table-footer" data-pagination></div></section>
</asp:Content>

```


### Equipment Categories — Categories.aspx.cs

```csharp
// Page 04: Equipment Categories — Categories.aspx.cs
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Categories : AdminPage
    {
        public int CategoryCount, ActiveItemCount;
        public string TopCategory;
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); BindData(); }
        private System.Collections.Generic.IEnumerable<CategoryItem> Filter(HubData d) => d.Categories.Where(x => Matches(x.Name) && (ddlStatus.SelectedValue == "" || (x.Active ? "Active" : "Inactive") == ddlStatus.SelectedValue));
        private void BindData()
        {
            var d = DemoStore.Read(); CategoryCount = d.Categories.Count;
            ActiveItemCount = d.Equipment.Count(x => d.Categories.Single(c => c.Id == x.CategoryId).Active);
            TopCategory = d.Categories.OrderByDescending(c => d.Bookings.Count(b => b.Status != "Cancelled" && d.Equipment.Any(x => x.Id == b.EquipmentId && x.CategoryId == c.Id))).FirstOrDefault()?.Name ?? "—";
            rptCategories.DataSource = Filter(d).Select(c => new { c.Id, c.Name, Items = d.Equipment.Count(x => x.CategoryId == c.Id), Rate = Money(d.Equipment.Where(x => x.CategoryId == c.Id).Select(x => x.PricePerDay).DefaultIfEmpty(0).Average()), Status = c.Active ? "Active" : "Inactive" });
            rptCategories.DataBind();
        }
        protected void Add_Click(object sender, EventArgs e) { pnlEditor.Visible = true; hdnId.Value = "0"; txtName.Text = ""; chkActive.Checked = true; }
        protected void Cancel_Click(object sender, EventArgs e) { pnlEditor.Visible = false; }
        protected void Filter_Changed(object sender, EventArgs e) { BindData(); }
        protected void Save_Click(object sender, EventArgs e)
        {
            if (Save(d =>
            {
                int id = int.Parse(hdnId.Value); string name = Required(txtName.Text, "Category name");
                if (d.Categories.Any(x => x.Id != id && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) throw new InvalidOperationException("Category already exists.");
                if (!chkActive.Checked && d.Bookings.Any(b => b.Status == "Approved" && b.EndDate.Date >= DateTime.Today && d.Equipment.Any(x => x.Id == b.EquipmentId && x.CategoryId == id))) throw new InvalidOperationException("This category has approved bookings; finish them before deactivating it.");
                var c = id == 0 ? new CategoryItem { Id = d.Categories.Select(x => x.Id).DefaultIfEmpty(0).Max() + 1 } : d.Categories.Single(x => x.Id == id);
                c.Name = name; c.Active = chkActive.Checked; if (id == 0) d.Categories.Add(c);
            })) pnlEditor.Visible = false;
            BindData();
        }
        protected void Category_Command(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Edit") { var c = DemoStore.Read().Categories.Single(x => x.Id == id); hdnId.Value = id.ToString(); txtName.Text = c.Name; chkActive.Checked = c.Active; pnlEditor.Visible = true; }
            else if (e.CommandName == "Delete")
            {
                Save(d => { if (d.Equipment.Any(x => x.CategoryId == id)) throw new InvalidOperationException("Move or delete equipment in this category first."); d.Categories.RemoveAll(x => x.Id == id); }, "Category deleted.");
                BindData();
            }
        }
        protected void Export_Click(object sender, EventArgs e)
        {
            var d = DemoStore.Read();
            DownloadCsv("categories.csv", new[] { "Category", "Items", "Status" }, Filter(d).Select(c => new[] { c.Name, d.Equipment.Count(x => x.CategoryId == c.Id).ToString(), c.Active ? "Active" : "Inactive" }));
        }
    }
}

```


### Equipment Categories — Categories.aspx.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class Categories
    {
        protected System.Web.UI.WebControls.Content PageContent;
        protected System.Web.UI.WebControls.Button btnAdd;
        protected System.Web.UI.WebControls.Panel pnlEditor;
        protected System.Web.UI.WebControls.HiddenField hdnId;
        protected System.Web.UI.WebControls.TextBox txtName;
        protected System.Web.UI.WebControls.CheckBox chkActive;
        protected System.Web.UI.WebControls.Button btnSave;
        protected System.Web.UI.WebControls.Button btnCancel;
        protected System.Web.UI.WebControls.DropDownList ddlStatus;
        protected System.Web.UI.WebControls.Button btnExport;
        protected System.Web.UI.WebControls.Repeater rptCategories;
    }
}

```


## 05. Customers


### Customers — Customers.aspx

```html
<%@ Page Title="Customers" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="false" CodeBehind="Customers.aspx.cs" Inherits="MachineHub.Customers" %>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header"><div><h1>Customers</h1><p>Manage your customer database and rental history.</p></div><asp:Button ID="btnAdd" runat="server" Text="＋ ADD CUSTOMER" CssClass="button primary" OnClick="Add_Click" /></div>
    <asp:Panel ID="pnlEditor" runat="server" Visible="false" CssClass="panel editor"><h2>Customer Details</h2><asp:HiddenField ID="hdnId" runat="server" Value="0" /><div class="form-grid"><div class="field"><asp:Label runat="server" AssociatedControlID="txtName" Text="Customer Name" /><asp:TextBox ID="txtName" runat="server" MaxLength="200" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" /><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="200" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtPhone" Text="Phone" /><asp:TextBox ID="txtPhone" runat="server" MaxLength="200" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtCompany" Text="Company" /><asp:TextBox ID="txtCompany" runat="server" MaxLength="200" /></div><div class="field checkbox-field"><asp:CheckBox ID="chkActive" runat="server" Text="Active customer" Checked="true" /></div></div><div class="header-actions"><asp:Button ID="btnSave" runat="server" Text="Save Customer" CssClass="button primary" OnClick="Save_Click" /><asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="button outline" OnClick="Cancel_Click" /></div></asp:Panel>
    <section class="panel"><div class="panel-heading"><div class="header-actions"><asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" aria-label="Filter customer status"><asp:ListItem Value="">All Customers</asp:ListItem><asp:ListItem>Active</asp:ListItem><asp:ListItem>Inactive</asp:ListItem></asp:DropDownList><asp:Button ID="btnExport" runat="server" Text="↓ Export" CssClass="button outline" OnClick="Export_Click" /></div></div><div class="table-scroll"><table class="data-table paginated" data-page-size="4"><thead><tr><th>NAME</th><th>EMAIL</th><th>PHONE</th><th>TOTAL BOOKINGS</th><th>STATUS</th><th class="right">ACTIONS</th></tr></thead><tbody>
        <asp:Repeater ID="rptCustomers" runat="server" OnItemCommand="Customer_Command"><ItemTemplate><tr><td><div class="item-name"><span class="avatar"><%#: Eval("Initials") %></span><strong><%#: Eval("Name") %></strong></div></td><td><%#: Eval("Email") %></td><td><%#: Eval("Phone") %></td><td><%#: Eval("Bookings") %></td><td><span class='badge <%# Badge(Eval("Status")) %>'><%#: Eval("Status") %></span></td><td><div class="row-actions"><asp:LinkButton runat="server" CommandName="Edit" CommandArgument='<%# Eval("Id") %>' CssClass="action">Edit</asp:LinkButton><asp:LinkButton runat="server" CommandName="Delete" CommandArgument='<%# Eval("Id") %>' CssClass="action danger" OnClientClick="return confirm('Delete this customer?');">Delete</asp:LinkButton></div></td></tr></ItemTemplate></asp:Repeater>
    </tbody></table></div><div class="table-footer" data-pagination></div></section>
</asp:Content>

```


### Customers — Customers.aspx.cs

```csharp
// Page 05: Customers — Customers.aspx.cs
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Customers : AdminPage
    {
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); BindData(); }
        private System.Collections.Generic.IEnumerable<CustomerItem> Filter(HubData d) => d.Customers.Where(x => (Matches(x.Name) || Matches(x.Email) || Matches(x.Phone)) && (ddlStatus.SelectedValue == "" || (x.Active ? "Active" : "Inactive") == ddlStatus.SelectedValue));
        private void BindData()
        {
            var d = DemoStore.Read();
            rptCustomers.DataSource = Filter(d).Select(x => new { x.Id, x.Name, Initials = DemoStore.Initials(x.Name), x.Email, x.Phone, Bookings = d.Bookings.Count(b => b.CustomerId == x.Id), Status = x.Active ? "Active" : "Inactive" });
            rptCustomers.DataBind();
        }
        protected void Add_Click(object sender, EventArgs e) { hdnId.Value = "0"; txtName.Text = txtEmail.Text = txtPhone.Text = txtCompany.Text = ""; chkActive.Checked = true; pnlEditor.Visible = true; }
        protected void Cancel_Click(object sender, EventArgs e) { pnlEditor.Visible = false; }
        protected void Filter_Changed(object sender, EventArgs e) { BindData(); }
        protected void Save_Click(object sender, EventArgs e)
        {
            if (Save(d =>
            {
                int id = int.Parse(hdnId.Value); string email = Email(txtEmail.Text);
                if (d.Customers.Any(x => x.Id != id && x.Email.Equals(email, StringComparison.OrdinalIgnoreCase))) throw new InvalidOperationException("A customer with this email already exists.");
                if (!chkActive.Checked && d.Bookings.Any(b => b.CustomerId == id && b.Status == "Approved" && b.EndDate.Date >= DateTime.Today)) throw new InvalidOperationException("Complete approved bookings before deactivating this customer.");
                var x = id == 0 ? new CustomerItem { Id = d.Customers.Select(c => c.Id).DefaultIfEmpty(0).Max() + 1 } : d.Customers.Single(c => c.Id == id);
                x.Name = Required(txtName.Text, "Customer name"); x.Email = email; x.Phone = Required(txtPhone.Text, "Phone");
                if (txtCompany.Text.Length > 200) throw new InvalidOperationException("Company name is too long.");
                x.Company = txtCompany.Text.Trim(); x.Active = chkActive.Checked; if (id == 0) d.Customers.Add(x);
            })) pnlEditor.Visible = false;
            BindData();
        }
        protected void Customer_Command(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Edit") { var x = DemoStore.Read().Customers.Single(c => c.Id == id); hdnId.Value = id.ToString(); txtName.Text = x.Name; txtEmail.Text = x.Email; txtPhone.Text = x.Phone; txtCompany.Text = x.Company; chkActive.Checked = x.Active; pnlEditor.Visible = true; }
            else if (e.CommandName == "Delete")
            {
                Save(d => { if (d.Bookings.Any(b => b.CustomerId == id)) throw new InvalidOperationException("A customer with booking history cannot be deleted."); d.Customers.RemoveAll(c => c.Id == id); }, "Customer deleted.");
                BindData();
            }
        }
        protected void Export_Click(object sender, EventArgs e) { var d = DemoStore.Read(); DownloadCsv("customers.csv", new[] { "Name", "Email", "Phone", "Company", "Status" }, Filter(d).Select(c => new[] { c.Name, c.Email, c.Phone, c.Company, c.Active ? "Active" : "Inactive" })); }
    }
}

```


### Customers — Customers.aspx.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class Customers
    {
        protected System.Web.UI.WebControls.Content PageContent;
        protected System.Web.UI.WebControls.Button btnAdd;
        protected System.Web.UI.WebControls.Panel pnlEditor;
        protected System.Web.UI.WebControls.HiddenField hdnId;
        protected System.Web.UI.WebControls.TextBox txtName;
        protected System.Web.UI.WebControls.TextBox txtEmail;
        protected System.Web.UI.WebControls.TextBox txtPhone;
        protected System.Web.UI.WebControls.TextBox txtCompany;
        protected System.Web.UI.WebControls.CheckBox chkActive;
        protected System.Web.UI.WebControls.Button btnSave;
        protected System.Web.UI.WebControls.Button btnCancel;
        protected System.Web.UI.WebControls.DropDownList ddlStatus;
        protected System.Web.UI.WebControls.Button btnExport;
        protected System.Web.UI.WebControls.Repeater rptCustomers;
    }
}

```


## 06. Bookings


### Bookings — Bookings.aspx

```html
<%@ Page Title="Bookings" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="false" CodeBehind="Bookings.aspx.cs" Inherits="MachineHub.Bookings" %>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header"><div><h1>Bookings</h1><p>Review and manage equipment booking requests.</p></div><asp:Button ID="btnAdd" runat="server" Text="＋ New Booking" CssClass="button primary" OnClick="Add_Click" /></div>
    <asp:Panel ID="pnlEditor" runat="server" Visible="false" CssClass="panel editor"><h2>New Booking</h2><div class="form-grid"><div class="field"><asp:Label runat="server" AssociatedControlID="ddlCustomer" Text="Customer" /><asp:DropDownList ID="ddlCustomer" runat="server" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="ddlEquipment" Text="Equipment" /><asp:DropDownList ID="ddlEquipment" runat="server" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtStart" Text="Start Date" /><asp:TextBox ID="txtStart" runat="server" TextMode="Date" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtEnd" Text="End Date" /><asp:TextBox ID="txtEnd" runat="server" TextMode="Date" /></div></div><p class="muted">Amount is calculated from the daily rate, including both the start and end date.</p><div class="header-actions"><asp:Button ID="btnSave" runat="server" Text="Create Booking" CssClass="button primary" OnClick="Save_Click" /><asp:Button ID="btnCancelEditor" runat="server" Text="Cancel" CssClass="button outline" OnClick="CancelEditor_Click" /></div></asp:Panel>
    <asp:Panel ID="pnlDetails" runat="server" Visible="false" CssClass="panel editor"><h2>Booking Details</h2><asp:Literal ID="litDetails" runat="server" /><asp:Button ID="btnClose" runat="server" Text="Close" CssClass="button outline" OnClick="Close_Click" /></asp:Panel>
    <section class="filters booking-filters"><div class="field"><asp:Label runat="server" AssociatedControlID="ddlStatus" Text="STATUS" /><asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed"><asp:ListItem Value="">All Statuses</asp:ListItem><asp:ListItem>Pending</asp:ListItem><asp:ListItem>Approved</asp:ListItem><asp:ListItem>Completed</asp:ListItem><asp:ListItem>Cancelled</asp:ListItem></asp:DropDownList></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtFrom" Text="DATE RANGE" /><asp:TextBox ID="txtFrom" runat="server" TextMode="Date" /></div><span class="muted range-to">to</span><div class="field"><asp:Label runat="server" AssociatedControlID="txtTo" Text="END DATE" /><asp:TextBox ID="txtTo" runat="server" TextMode="Date" /></div><asp:Button ID="btnFilter" runat="server" Text="Apply" CssClass="button outline" OnClick="Filter_Changed" /></section>
    <section class="panel"><div class="table-scroll"><table class="data-table paginated" data-page-size="4"><thead><tr><th>BOOKING ID</th><th>CUSTOMER</th><th>EQUIPMENT</th><th>RENTAL PERIOD</th><th>AMOUNT (₹)</th><th>STATUS</th><th class="right">ACTIONS</th></tr></thead><tbody>
        <asp:Repeater ID="rptBookings" runat="server" OnItemCommand="Booking_Command"><ItemTemplate><tr><td><strong><%#: Eval("Code") %></strong></td><td><div class="item-name"><span class="avatar"><%#: Eval("Initials") %></span><strong><%#: Eval("Customer") %></strong></div></td><td><%#: Eval("Equipment") %></td><td><%#: Eval("Dates") %></td><td class="amount"><%#: Eval("Amount") %></td><td><span class='badge <%# Badge(Eval("Status")) %>'><%#: Eval("Status") %></span></td><td><div class="row-actions"><asp:LinkButton runat="server" CommandName="View" CommandArgument='<%# Eval("Id") %>' CssClass="action" ToolTip="View booking">View</asp:LinkButton><asp:LinkButton runat="server" CommandName="Approve" CommandArgument='<%# Eval("Id") %>' Visible='<%# Eval("CanApprove") %>' CssClass="action approve" ToolTip="Approve booking">✓</asp:LinkButton><asp:LinkButton runat="server" CommandName="Complete" CommandArgument='<%# Eval("Id") %>' Visible='<%# Eval("CanComplete") %>' CssClass="action approve" ToolTip="Complete booking">Done</asp:LinkButton><asp:LinkButton runat="server" CommandName="Cancel" CommandArgument='<%# Eval("Id") %>' Visible='<%# Eval("CanCancel") %>' CssClass="action danger" ToolTip="Cancel booking" OnClientClick="return confirm('Cancel this booking?');">×</asp:LinkButton></div></td></tr></ItemTemplate></asp:Repeater>
    </tbody></table></div><div class="table-footer" data-pagination></div></section>
</asp:Content>

```


### Bookings — Bookings.aspx.cs

```csharp
// Page 06: Bookings — Bookings.aspx.cs
using System;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Bookings : AdminPage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsPostBack)
            {
                var d = DemoStore.Read();
                ddlCustomer.DataSource = d.Customers.Where(x => x.Active); ddlCustomer.DataTextField = "Name"; ddlCustomer.DataValueField = "Id"; ddlCustomer.DataBind();
                ddlEquipment.DataSource = d.Equipment.Where(x => x.Status == "Available" && d.Categories.Single(c => c.Id == x.CategoryId).Active); ddlEquipment.DataTextField = "Name"; ddlEquipment.DataValueField = "Id"; ddlEquipment.DataBind();
                int id; if (int.TryParse(Request.QueryString["id"], out id)) ShowDetails(id);
            }
            BindData();
        }
        private void BindData()
        {
            var d = DemoStore.Read(); var source = d.Bookings.Where(b => (ddlStatus.SelectedValue == "" || b.Status == ddlStatus.SelectedValue) && (Matches("#BK-" + b.Id) || Matches(DemoStore.CustomerName(d, b.CustomerId)) || Matches(DemoStore.EquipmentName(d, b.EquipmentId))));
            DateTime from, to;
            if (DateTime.TryParseExact(txtFrom.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out from)) source = source.Where(b => b.EndDate >= from);
            if (DateTime.TryParseExact(txtTo.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out to)) source = source.Where(b => b.StartDate <= to);
            if (!string.IsNullOrEmpty(txtFrom.Text) && !string.IsNullOrEmpty(txtTo.Text) && txtFrom.Text.CompareTo(txtTo.Text) > 0) { Notice("End date must be on or after start date."); source = source.Take(0); }
            rptBookings.DataSource = DemoStore.BookingRows(d, source.OrderByDescending(b => b.Id)); rptBookings.DataBind();
        }
        protected void Add_Click(object sender, EventArgs e) { pnlEditor.Visible = true; txtStart.Text = txtEnd.Text = DateTime.Today.ToString("yyyy-MM-dd"); }
        protected void CancelEditor_Click(object sender, EventArgs e) { pnlEditor.Visible = false; }
        protected void Close_Click(object sender, EventArgs e) { pnlDetails.Visible = false; }
        protected void Filter_Changed(object sender, EventArgs e) { BindData(); }
        protected void Save_Click(object sender, EventArgs e)
        {
            if (Save(d =>
            {
                DateTime start, end; int customerId, equipmentId;
                if (!int.TryParse(ddlCustomer.SelectedValue, out customerId) || !int.TryParse(ddlEquipment.SelectedValue, out equipmentId)) throw new InvalidOperationException("Add an active customer and available equipment before booking.");
                if (!DateTime.TryParseExact(txtStart.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out start) || !DateTime.TryParseExact(txtEnd.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out end) || end < start || (end - start).TotalDays > 365) throw new InvalidOperationException("Choose valid dates within a one-year rental period.");
                var equipment = d.Equipment.Single(x => x.Id == equipmentId);
                if (equipment.Status != "Available" || !d.Categories.Single(c => c.Id == equipment.CategoryId).Active || !d.Customers.Single(x => x.Id == customerId).Active) throw new InvalidOperationException("Choose available equipment and an active customer.");
                var b = new BookingItem { Id = d.Bookings.Select(x => x.Id).DefaultIfEmpty(9000).Max() + 1, CustomerId = customerId, EquipmentId = equipmentId, StartDate = start, EndDate = end, Amount = equipment.PricePerDay * ((end - start).Days + 1) };
                if (DemoStore.HasConflict(d, b)) throw new InvalidOperationException("The equipment is already booked for these dates.");
                d.Bookings.Add(b);
            }, "Booking request created.")) pnlEditor.Visible = false;
            BindData();
        }
        private void ShowDetails(int id)
        {
            var d = DemoStore.Read(); var b = d.Bookings.FirstOrDefault(x => x.Id == id);
            if (b == null) { Notice("Booking not found."); return; }
            litDetails.Text = "<dl class=\"details\"><dt>Booking</dt><dd>#BK-" + id + "</dd><dt>Customer</dt><dd>" + E(DemoStore.CustomerName(d, b.CustomerId)) + "</dd><dt>Equipment</dt><dd>" + E(DemoStore.EquipmentName(d, b.EquipmentId)) + "</dd><dt>Dates</dt><dd>" + b.StartDate.ToString("dd MMM yyyy") + " – " + b.EndDate.ToString("dd MMM yyyy") + "</dd><dt>Amount</dt><dd>" + Money(b.Amount) + "</dd><dt>Status</dt><dd>" + E(b.Status) + "</dd><dt>Payment</dt><dd>" + (b.Paid ? "Paid" : "Pending") + "</dd></dl>";
            pnlDetails.Visible = true;
        }
        protected void Booking_Command(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "View") { ShowDetails(id); return; }
            Save(d =>
            {
                var b = d.Bookings.Single(x => x.Id == id);
                if (e.CommandName == "Approve") DemoStore.Approve(d, id);
                else if (e.CommandName == "Complete") { if (b.Status != "Approved") throw new InvalidOperationException("Only approved bookings can be completed."); b.Status = "Completed"; }
                else if (e.CommandName == "Cancel") { if (b.Status != "Pending" && b.Status != "Approved") throw new InvalidOperationException("This booking cannot be cancelled."); if (b.Paid) throw new InvalidOperationException("A paid booking requires a refund before cancellation."); b.Status = "Cancelled"; }
            }, "Booking updated.");
            BindData(); if (pnlDetails.Visible) ShowDetails(id);
        }
    }
}

```


### Bookings — Bookings.aspx.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class Bookings
    {
        protected System.Web.UI.WebControls.Content PageContent;
        protected System.Web.UI.WebControls.Button btnAdd;
        protected System.Web.UI.WebControls.Panel pnlEditor;
        protected System.Web.UI.WebControls.DropDownList ddlCustomer;
        protected System.Web.UI.WebControls.DropDownList ddlEquipment;
        protected System.Web.UI.WebControls.TextBox txtStart;
        protected System.Web.UI.WebControls.TextBox txtEnd;
        protected System.Web.UI.WebControls.Button btnSave;
        protected System.Web.UI.WebControls.Button btnCancelEditor;
        protected System.Web.UI.WebControls.Panel pnlDetails;
        protected System.Web.UI.WebControls.Literal litDetails;
        protected System.Web.UI.WebControls.Button btnClose;
        protected System.Web.UI.WebControls.DropDownList ddlStatus;
        protected System.Web.UI.WebControls.TextBox txtFrom;
        protected System.Web.UI.WebControls.TextBox txtTo;
        protected System.Web.UI.WebControls.Button btnFilter;
        protected System.Web.UI.WebControls.Repeater rptBookings;
    }
}

```


## 07. Rental Records


### Rental Records — RentalRecords.aspx

```html
<%@ Page Title="Rental Records" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="false" CodeBehind="RentalRecords.aspx.cs" Inherits="MachineHub.RentalRecords" %>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header"><div><h1>Rental Records</h1><p>Manage and view all historical and active equipment rentals.</p></div><div class="header-actions"><asp:DropDownList ID="ddlPayment" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" aria-label="Filter payment status"><asp:ListItem Value="">All Payments</asp:ListItem><asp:ListItem>Paid</asp:ListItem><asp:ListItem>Pending</asp:ListItem></asp:DropDownList><asp:Button ID="btnExport" runat="server" Text="↓ EXPORT CSV" CssClass="button primary" OnClick="Export_Click" /></div></div>
    <div class="stats stats-three"><article class="stat"><h2>TOTAL REVENUE</h2><strong><%= Money(Revenue) %></strong><p class="green-text">Paid rental revenue</p></article><article class="stat"><h2>ACTIVE RENTALS</h2><strong><%= ActiveRentals %></strong><p>Currently deployed equipment</p></article><article class="stat"><h2>PENDING PAYMENTS</h2><strong><%= Money(PendingPayments) %></strong><p class="danger-text"><%= UnpaidCount %> unpaid rental records</p></article></div>
    <section class="panel"><div class="table-scroll"><table class="data-table paginated" data-page-size="4"><thead><tr><th>RECORD ID</th><th>CUSTOMER</th><th>EQUIPMENT</th><th>RENTAL PERIOD</th><th>TOTAL AMOUNT (₹)</th><th>STATUS</th><th class="right">ACTIONS</th></tr></thead><tbody>
        <asp:Repeater ID="rptRentals" runat="server" OnItemCommand="Rental_Command"><ItemTemplate><tr><td><strong><%#: Eval("RecordCode") %></strong></td><td><%#: Eval("Customer") %><small><%#: Eval("Company") %></small></td><td><%#: Eval("Equipment") %><small><%#: Eval("EquipmentCode") %></small></td><td><%#: Eval("Dates") %><small><%#: Eval("Days") %> Days</small></td><td class="amount"><%#: Eval("Amount") %></td><td><span class='badge <%# Badge(Eval("Payment")) %>'><%#: Eval("Payment") %></span></td><td><div class="row-actions"><a class="action" href='Bookings.aspx?id=<%# Eval("Id") %>'>View</a><asp:LinkButton runat="server" CommandName="Pay" CommandArgument='<%# Eval("Id") %>' Visible='<%# Eval("CanPay") %>' CssClass="action approve" OnClientClick="return confirm('Confirm that payment has been received?');">Mark Paid</asp:LinkButton></div></td></tr></ItemTemplate></asp:Repeater>
    </tbody></table></div><div class="table-footer" data-pagination></div></section>
</asp:Content>

```


### Rental Records — RentalRecords.aspx.cs

```csharp
// Page 07: Rental Records — RentalRecords.aspx.cs
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class RentalRecords : AdminPage
    {
        public decimal Revenue, PendingPayments;
        public int ActiveRentals, UnpaidCount;
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); BindData(); }
        private System.Collections.Generic.IEnumerable<BookingItem> Filter(HubData d) => d.Bookings.Where(b => (b.Status == "Approved" || b.Status == "Completed") && (ddlPayment.SelectedValue == "" || (b.Paid ? "Paid" : "Pending") == ddlPayment.SelectedValue) && (Matches("#RR-" + b.Id) || Matches(DemoStore.CustomerName(d, b.CustomerId)) || Matches(DemoStore.EquipmentName(d, b.EquipmentId))));
        private void BindData()
        {
            var d = DemoStore.Read(); var all = d.Bookings.Where(b => b.Status == "Approved" || b.Status == "Completed").ToList();
            Revenue = all.Where(b => b.Paid).Sum(b => b.Amount); PendingPayments = all.Where(b => !b.Paid).Sum(b => b.Amount); UnpaidCount = all.Count(b => !b.Paid);
            ActiveRentals = all.Count(b => b.Status == "Approved" && b.StartDate <= DateTime.Today && b.EndDate >= DateTime.Today);
            rptRentals.DataSource = DemoStore.BookingRows(d, Filter(d).OrderByDescending(b => b.Id)); rptRentals.DataBind();
        }
        protected void Filter_Changed(object sender, EventArgs e) { BindData(); }
        protected void Rental_Command(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Pay") return;
            int id = Convert.ToInt32(e.CommandArgument);
            Save(d => { var b = d.Bookings.Single(x => x.Id == id); if (b.Status != "Approved" && b.Status != "Completed") throw new InvalidOperationException("Only approved or completed rentals can be paid."); if (b.Paid) throw new InvalidOperationException("This rental is already paid."); b.Paid = true; b.PaidOn = DateTime.Today; }, "Payment recorded.");
            BindData();
        }
        protected void Export_Click(object sender, EventArgs e)
        {
            var d = DemoStore.Read(); DownloadCsv("rental-records.csv", new[] { "Record", "Customer", "Equipment", "Start", "End", "Amount INR", "Payment" }, Filter(d).Select(b => new[] { "RR-" + b.Id, DemoStore.CustomerName(d, b.CustomerId), DemoStore.EquipmentName(d, b.EquipmentId), b.StartDate.ToString("yyyy-MM-dd"), b.EndDate.ToString("yyyy-MM-dd"), b.Amount.ToString(System.Globalization.CultureInfo.InvariantCulture), b.Paid ? "Paid" : "Pending" }));
        }
    }
}

```


### Rental Records — RentalRecords.aspx.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class RentalRecords
    {
        protected System.Web.UI.WebControls.Content PageContent;
        protected System.Web.UI.WebControls.DropDownList ddlPayment;
        protected System.Web.UI.WebControls.Button btnExport;
        protected System.Web.UI.WebControls.Repeater rptRentals;
    }
}

```


## 08. Reports & Analytics


### Reports & Analytics — Reports.aspx

```html
<%@ Page Title="Reports &amp; Analytics" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="false" CodeBehind="Reports.aspx.cs" Inherits="MachineHub.Reports" %>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header"><div><h1>Reports &amp; Analytics</h1><p>Overview of rental operations and financial performance.</p></div><div class="header-actions"><asp:DropDownList ID="ddlMonth" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Month_Changed" aria-label="Reporting month" /><asp:Button ID="btnExport" runat="server" Text="↓ EXPORT REPORT" CssClass="button primary" OnClick="Export_Click" /></div></div>
    <div class="stats stats-four"><article class="stat"><h2>TOTAL REVENUE</h2><strong><%= Money(Revenue) %></strong><p class="accent">Payments received this month</p></article><article class="stat"><h2>MOST RENTED</h2><strong class="category-value"><%: TopCategory %></strong><p><%= TopShare %>% of rentals in this month</p></article><article class="stat"><h2>ACTIVE RENTALS</h2><strong><%= ActiveRentals %></strong><p>Currently deployed in this period</p></article><article class="stat"><h2>UTILIZATION RATE</h2><strong><%= Utilization %>%</strong><div class="progress-track"><span style="width:<%= Utilization %>%"></span></div></article></div>
    <section class="panel"><div class="panel-heading"><h2>Recent Transactions</h2><a class="text-link" href="RentalRecords.aspx">VIEW RENTALS</a></div><div class="table-scroll"><table class="data-table paginated" data-page-size="4"><thead><tr><th>TRANSACTION ID</th><th>CUSTOMER NAME</th><th>EQUIPMENT</th><th>DATE</th><th class="right">AMOUNT (₹)</th></tr></thead><tbody>
        <asp:Repeater ID="rptTransactions" runat="server"><ItemTemplate><tr><td><strong>TRX-<%#: Eval("Id") %></strong></td><td><%#: Eval("Customer") %></td><td><%#: Eval("Equipment") %></td><td><%#: Eval("PaidDate") %></td><td class="amount right"><%#: Eval("Amount") %></td></tr></ItemTemplate></asp:Repeater>
    </tbody></table></div><div class="table-footer" data-pagination></div></section>
</asp:Content>

```


### Reports & Analytics — Reports.aspx.cs

```csharp
// Page 08: Reports and Analytics — Reports.aspx.cs
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Reports : AdminPage
    {
        public decimal Revenue;
        public string TopCategory;
        public int ActiveRentals, Utilization, TopShare;
        private DateTime MonthStart => DateTime.ParseExact(ddlMonth.SelectedValue + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsPostBack)
                for (int i = 0; i < 12; i++) { var month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-i); ddlMonth.Items.Add(new ListItem(month.ToString("MMMM yyyy"), month.ToString("yyyy-MM"))); }
            BindData();
        }
        private IEnumerable<BookingItem> Transactions(HubData d) => d.Bookings.Where(b => b.Paid && b.Status != "Cancelled" && b.PaidOn.HasValue && b.PaidOn.Value >= MonthStart && b.PaidOn.Value < MonthStart.AddMonths(1) && (Matches("TRX-" + b.Id) || Matches(DemoStore.CustomerName(d, b.CustomerId)) || Matches(DemoStore.EquipmentName(d, b.EquipmentId))));
        private void BindData()
        {
            var d = DemoStore.Read(); var transactions = Transactions(d).ToList(); Revenue = transactions.Sum(b => b.Amount);
            var bookings = d.Bookings.Where(b => (b.Status == "Approved" || b.Status == "Completed") && b.StartDate < MonthStart.AddMonths(1) && b.EndDate >= MonthStart).ToList();
            var top = bookings.GroupBy(b => DemoStore.CategoryName(d, d.Equipment.Single(x => x.Id == b.EquipmentId).CategoryId)).OrderByDescending(g => g.Count()).FirstOrDefault();
            TopCategory = top?.Key ?? "—"; TopShare = top == null ? 0 : (int)Math.Round(100.0 * top.Count() / bookings.Count);
            ActiveRentals = bookings.Count(b => b.Status == "Approved" && b.StartDate <= DateTime.Today && b.EndDate >= DateTime.Today);
            var occupiedDays = new HashSet<string>();
            foreach (var b in bookings)
                for (DateTime day = b.StartDate > MonthStart ? b.StartDate.Date : MonthStart; day <= b.EndDate && day < MonthStart.AddMonths(1); day = day.AddDays(1)) occupiedDays.Add(b.EquipmentId + ":" + day.ToString("yyyy-MM-dd"));
            int capacity = d.Equipment.Count * DateTime.DaysInMonth(MonthStart.Year, MonthStart.Month);
            Utilization = capacity == 0 ? 0 : Math.Min(100, (int)Math.Round(100.0 * occupiedDays.Count / capacity));
            rptTransactions.DataSource = DemoStore.BookingRows(d, transactions.OrderByDescending(b => b.PaidOn)); rptTransactions.DataBind();
        }
        protected void Month_Changed(object sender, EventArgs e) { BindData(); }
        protected void Export_Click(object sender, EventArgs e)
        {
            var d = DemoStore.Read(); DownloadCsv("report-" + ddlMonth.SelectedValue + ".csv", new[] { "Transaction", "Customer", "Equipment", "Paid Date", "Amount INR" }, Transactions(d).Select(b => new[] { "TRX-" + b.Id, DemoStore.CustomerName(d, b.CustomerId), DemoStore.EquipmentName(d, b.EquipmentId), b.PaidOn.Value.ToString("yyyy-MM-dd"), b.Amount.ToString(CultureInfo.InvariantCulture) }));
        }
    }
}

```


### Reports & Analytics — Reports.aspx.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class Reports
    {
        protected System.Web.UI.WebControls.Content PageContent;
        protected System.Web.UI.WebControls.DropDownList ddlMonth;
        protected System.Web.UI.WebControls.Button btnExport;
        protected System.Web.UI.WebControls.Repeater rptTransactions;
    }
}

```


## 09. Administrator Profile / Settings


### Administrator Profile / Settings — Settings.aspx

```html
<%@ Page Title="Administrator Profile" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="false" CodeBehind="Settings.aspx.cs" Inherits="MachineHub.Settings" %>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="profile-content"><div class="page-header"><div><h1>Administrator Profile</h1><p>Manage your account settings and preferences.</p></div></div>
    <div class="profile-layout">
        <section class="panel profile-card"><div class="profile-banner"></div><div class="profile-avatar"><svg class="icon"><use href="Content/icons.svg#user-circle" /></svg><asp:LinkButton ID="btnAvatarEdit" runat="server" OnClick="Edit_Click" CssClass="avatar-edit" ToolTip="Edit profile">✎</asp:LinkButton></div><h2><%: Profile.Name %></h2><span class="role-badge">● Administrator</span><div class="profile-contact"><p><svg class="icon"><use href="Content/icons.svg#mail" /></svg><%: Profile.Email %></p><p><svg class="icon"><use href="Content/icons.svg#phone" /></svg><%: Profile.Phone %></p><p><svg class="icon"><use href="Content/icons.svg#pin" /></svg><%: Profile.Location %></p></div></section>
        <div class="settings-grid">
            <asp:LinkButton ID="btnEdit" runat="server" OnClick="Edit_Click" CssClass="panel settings-tile"><span class="stat-icon"><svg class="icon"><use href="Content/icons.svg#user" /></svg></span><span class="tile-arrow">→</span><h2>Edit Profile</h2><p>Update your personal details.</p></asp:LinkButton>
            <asp:LinkButton ID="btnPassword" runat="server" OnClick="Password_Click" CssClass="panel settings-tile"><span class="stat-icon"><svg class="icon"><use href="Content/icons.svg#lock" /></svg></span><span class="tile-arrow">→</span><h2>Change Password</h2><p>Manage your security settings.</p></asp:LinkButton>
            <asp:LinkButton ID="btnHelp" runat="server" OnClick="Help_Click" CssClass="panel settings-tile"><span class="stat-icon"><svg class="icon"><use href="Content/icons.svg#help" /></svg></span><span class="tile-arrow">→</span><h2>Help &amp; Support</h2><p>Access admin resources.</p></asp:LinkButton>
            <asp:LinkButton ID="btnLogout" runat="server" OnClick="Logout_Click" CssClass="panel settings-tile logout-tile"><span class="stat-icon"><svg class="icon"><use href="Content/icons.svg#logout" /></svg></span><h2>Logout</h2><p>End your current session.</p></asp:LinkButton>
        </div>
    </div>
    <asp:Panel ID="pnlProfile" runat="server" Visible="false" CssClass="panel editor"><h2>Edit Profile</h2><div class="form-grid"><div class="field"><asp:Label runat="server" AssociatedControlID="txtName" Text="Name" /><asp:TextBox ID="txtName" runat="server" MaxLength="200" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" /><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="200" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtPhone" Text="Phone" /><asp:TextBox ID="txtPhone" runat="server" MaxLength="200" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtLocation" Text="Location" /><asp:TextBox ID="txtLocation" runat="server" MaxLength="200" /></div></div><div class="header-actions"><asp:Button ID="btnSaveProfile" runat="server" Text="Save Profile" CssClass="button primary" OnClick="SaveProfile_Click" /><asp:Button ID="btnCancelProfile" runat="server" Text="Cancel" CssClass="button outline" OnClick="Close_Click" /></div></asp:Panel>
    <asp:Panel ID="pnlPassword" runat="server" Visible="false" CssClass="panel editor"><h2>Change Password</h2><div class="form-grid"><div class="field"><asp:Label runat="server" AssociatedControlID="txtCurrent" Text="Current Password" /><asp:TextBox ID="txtCurrent" runat="server" TextMode="Password" autocomplete="current-password" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtNew" Text="New Password" /><asp:TextBox ID="txtNew" runat="server" TextMode="Password" autocomplete="new-password" /></div><div class="field"><asp:Label runat="server" AssociatedControlID="txtConfirm" Text="Confirm New Password" /><asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" autocomplete="new-password" /></div></div><p class="muted">Use at least 8 characters.</p><div class="header-actions"><asp:Button ID="btnSavePassword" runat="server" Text="Update Password" CssClass="button primary" OnClick="SavePassword_Click" /><asp:Button ID="btnCancelPassword" runat="server" Text="Cancel" CssClass="button outline" OnClick="Close_Click" /></div></asp:Panel>
    <asp:Panel ID="pnlHelp" runat="server" Visible="false" CssClass="panel editor"><h2>Admin Help</h2><p>Add equipment and customers before creating a booking. Approve requests after checking the dates. Use Rental Records to record payments received, and Reports to export monthly transactions.</p><p>Complete active bookings before placing a machine in maintenance. Records with booking history are retained so your rental history stays complete.</p><asp:Button ID="btnCloseHelp" runat="server" Text="Close" CssClass="button outline" OnClick="Close_Click" /></asp:Panel>
    </div>
</asp:Content>

```


### Administrator Profile / Settings — Settings.aspx.cs

```csharp
// Page 09: Administrator Profile and Settings — Settings.aspx.cs
using System;
using System.Web.Security;

namespace MachineHub
{
    public partial class Settings : AdminPage
    {
        public AdminProfile Profile;
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e); Profile = DemoStore.Read().Admin;
            if (!IsPostBack) { txtName.Text = Profile.Name; txtEmail.Text = Profile.Email; txtPhone.Text = Profile.Phone; txtLocation.Text = Profile.Location; }
        }
        private void CloseEditors() { pnlProfile.Visible = pnlPassword.Visible = pnlHelp.Visible = false; }
        protected void Edit_Click(object sender, EventArgs e) { CloseEditors(); pnlProfile.Visible = true; }
        protected void Password_Click(object sender, EventArgs e) { CloseEditors(); pnlPassword.Visible = true; }
        protected void Help_Click(object sender, EventArgs e) { CloseEditors(); pnlHelp.Visible = true; }
        protected void Close_Click(object sender, EventArgs e) { CloseEditors(); }
        protected void SaveProfile_Click(object sender, EventArgs e)
        {
            if (Save(d => { d.Admin.Name = Required(txtName.Text, "Name"); d.Admin.Email = Email(txtEmail.Text); d.Admin.Phone = Required(txtPhone.Text, "Phone"); d.Admin.Location = Required(txtLocation.Text, "Location"); }))
            {
                CloseEditors(); Profile = DemoStore.Read().Admin;
            }
        }
        protected void SavePassword_Click(object sender, EventArgs e)
        {
            if (Save(d =>
            {
                if (!DemoStore.CheckPassword(txtCurrent.Text, d.Admin.PasswordHash)) throw new InvalidOperationException("Current password is incorrect.");
                if (txtNew.Text.Length < 8 || txtNew.Text.Length > 128) throw new InvalidOperationException("Use a new password between 8 and 128 characters.");
                if (txtNew.Text != txtConfirm.Text) throw new InvalidOperationException("New password and confirmation do not match.");
                d.Admin.PasswordHash = DemoStore.HashPassword(txtNew.Text);
            }, "Password updated. Use your new password the next time you sign in.")) CloseEditors();
        }
        protected void Logout_Click(object sender, EventArgs e) { FormsAuthentication.SignOut(); Session.Abandon(); Response.Redirect("Login.aspx"); }
    }
}

```


### Administrator Profile / Settings — Settings.aspx.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class Settings
    {
        protected System.Web.UI.WebControls.Content PageContent;
        protected System.Web.UI.WebControls.LinkButton btnAvatarEdit;
        protected System.Web.UI.WebControls.LinkButton btnEdit;
        protected System.Web.UI.WebControls.LinkButton btnPassword;
        protected System.Web.UI.WebControls.LinkButton btnHelp;
        protected System.Web.UI.WebControls.LinkButton btnLogout;
        protected System.Web.UI.WebControls.Panel pnlProfile;
        protected System.Web.UI.WebControls.TextBox txtName;
        protected System.Web.UI.WebControls.TextBox txtEmail;
        protected System.Web.UI.WebControls.TextBox txtPhone;
        protected System.Web.UI.WebControls.TextBox txtLocation;
        protected System.Web.UI.WebControls.Button btnSaveProfile;
        protected System.Web.UI.WebControls.Button btnCancelProfile;
        protected System.Web.UI.WebControls.Panel pnlPassword;
        protected System.Web.UI.WebControls.TextBox txtCurrent;
        protected System.Web.UI.WebControls.TextBox txtNew;
        protected System.Web.UI.WebControls.TextBox txtConfirm;
        protected System.Web.UI.WebControls.Button btnSavePassword;
        protected System.Web.UI.WebControls.Button btnCancelPassword;
        protected System.Web.UI.WebControls.Panel pnlHelp;
        protected System.Web.UI.WebControls.Button btnCloseHelp;
    }
}

```


## 10. Common files — બધા pages માટે જરૂરી


### Common file — Admin.Master

```html
<%@ Master Language="C#" AutoEventWireup="false" CodeBehind="Admin.Master.cs" Inherits="MachineHub.AdminMaster" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Machine Hub Admin</title>
    <link runat="server" href="~/Content/admin.css" rel="stylesheet" />
    <asp:ContentPlaceHolder ID="HeadContent" runat="server" />
</head>
<body>
<form id="adminForm" runat="server">
    <aside class="sidebar" aria-label="Admin navigation">
        <a class="brand" href="Dashboard.aspx"><span class="brand-icon"><%= Icon("tools") %></span><span>Machine<span class="accent">Hub</span><small>Admin Panel</small></span></a>
        <nav>
            <a class="<%= Active("Dashboard") %>" href="Dashboard.aspx"><%= Icon("dashboard") %>Dashboard</a>
            <a class="<%= Active("Equipment") %>" href="Equipment.aspx"><%= Icon("tools") %>Equipment</a>
            <a class="<%= Active("Categories") %>" href="Categories.aspx"><%= Icon("categories") %>Categories</a>
            <a class="<%= Active("Customers") %>" href="Customers.aspx"><%= Icon("users") %>Customers</a>
            <a class="<%= Active("Bookings") %>" href="Bookings.aspx"><%= Icon("calendar") %>Bookings</a>
            <a class="<%= Active("RentalRecords") %>" href="RentalRecords.aspx"><%= Icon("receipt") %>Rental Records</a>
            <a class="<%= Active("Reports") %>" href="Reports.aspx"><%= Icon("chart") %>Reports</a>
            <a class="<%= Active("Settings") %>" href="Settings.aspx"><%= Icon("settings") %>Settings</a>
        </nav>
        <div class="sidebar-footer">
            <asp:LinkButton ID="btnLogout" runat="server" OnClick="Logout_Click" CssClass="logout-link" CausesValidation="false"><svg class="icon" aria-hidden="true"><use href="Content/icons.svg#logout" /></svg>Logout</asp:LinkButton>
            <a href="Settings.aspx"><%= Icon("user-circle") %><%: Profile.Name %></a>
        </div>
    </aside>
    <div class="admin-main">
        <header class="topbar">
            <button type="button" class="icon-button menu-button" data-menu aria-label="Toggle navigation"><%= Icon("menu") %></button>
            <div class="search-box">
                <asp:LinkButton ID="btnSearch" runat="server" OnClick="Search_Click" CssClass="icon-button" CausesValidation="false" ToolTip="Search this page"><svg class="icon" aria-hidden="true"><use href="Content/icons.svg#search" /></svg></asp:LinkButton>
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search..." aria-label="Search this page" />
            </div>
            <a class="top-profile" href="Settings.aspx"><%: Profile.Name %><%= Icon("user-circle") %><%= Icon("chevron") %></a>
        </header>
        <main class="content">
            <asp:Literal ID="litNotice" runat="server" />
            <asp:ContentPlaceHolder ID="MainContent" runat="server" />
        </main>
    </div>
</form>
<script src="<%= ResolveUrl("~/Scripts/admin.js") %>"></script>
</body>
</html>

```


### Common file — Admin.Master.cs

```csharp
// Common sidebar, header, search and logout for all admin pages.
using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace MachineHub
{
    public partial class AdminMaster : MasterPage
    {
        private AdminProfile profile;
        public AdminProfile Profile => profile ?? (profile = DemoStore.Read().Admin);
        public string Active(string page) => Request.AppRelativeCurrentExecutionFilePath.EndsWith("/" + page + ".aspx", StringComparison.OrdinalIgnoreCase) ? "active" : "";
        public string Icon(string name) => "<svg class=\"icon\" aria-hidden=\"true\"><use href=\"" + ResolveUrl("~/Content/icons.svg") + "#" + name + "\" /></svg>";

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsPostBack) txtSearch.Text = Request.QueryString["q"] ?? "";
        }

        public void ShowNotice(string message, bool success)
        {
            litNotice.Text = "<div class=\"notice " + (success ? "success" : "error") + "\" role=\"status\">" + HttpUtility.HtmlEncode(message) + "</div>";
        }

        protected void Search_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Path + "?q=" + HttpUtility.UrlEncode(txtSearch.Text.Trim()));
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            Response.Redirect(ResolveUrl("~/Login.aspx"));
        }
    }
}

```


### Common file — Admin.Master.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class AdminMaster
    {
        protected System.Web.UI.WebControls.ContentPlaceHolder HeadContent;
        protected System.Web.UI.WebControls.LinkButton btnLogout;
        protected System.Web.UI.WebControls.LinkButton btnSearch;
        protected System.Web.UI.WebControls.TextBox txtSearch;
        protected System.Web.UI.WebControls.Literal litNotice;
        protected System.Web.UI.WebControls.ContentPlaceHolder MainContent;
        protected System.Web.UI.HtmlControls.HtmlForm adminForm;
    }
}

```


### Common file — Infrastructure/HubData.cs

```csharp
// Shared models used by all Machine Hub admin pages.
using System;
using System.Collections.Generic;

namespace MachineHub
{
    public class HubData
    {
        public AdminProfile Admin { get; set; } = new AdminProfile();
        public List<EquipmentItem> Equipment { get; set; } = new List<EquipmentItem>();
        public List<CategoryItem> Categories { get; set; } = new List<CategoryItem>();
        public List<CustomerItem> Customers { get; set; } = new List<CustomerItem>();
        public List<BookingItem> Bookings { get; set; } = new List<BookingItem>();
    }

    public class AdminProfile
    {
        public string Name { get; set; } = "Dhruv Gohel";
        public string Email { get; set; } = "admin@machinehub.com";
        public string Phone { get; set; } = "+1 (555) 123-4567";
        public string Location { get; set; } = "HQ - Seattle";
        public string PasswordHash { get; set; }
    }

    public class CategoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; } = true;
    }

    public class EquipmentItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int CategoryId { get; set; }
        public string Location { get; set; }
        public decimal PricePerDay { get; set; }
        public string Status { get; set; } = "Available";
    }

    public class CustomerItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Company { get; set; }
        public bool Active { get; set; } = true;
    }

    public class BookingItem
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int EquipmentId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public bool Paid { get; set; }
        public DateTime? PaidOn { get; set; }
    }
}

```


### Common file — Infrastructure/DemoStore.cs

```csharp
// Persistent local demo storage. All mutations run under one lock.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

namespace MachineHub
{
    public static class DemoStore
    {
        private static readonly object Gate = new object();
        private static string PathName => HttpContext.Current.Server.MapPath("~/App_Data/MachineHub.json");

        public static HubData Read()
        {
            lock (Gate) { return ReadUnsafe(); }
        }

        public static void Update(Action<HubData> action)
        {
            lock (Gate)
            {
                HubData data = ReadUnsafe();
                action(data);
                WriteUnsafe(data);
            }
        }

        private static HubData ReadUnsafe()
        {
            if (!File.Exists(PathName)) WriteUnsafe(Seed());
            return new JavaScriptSerializer().Deserialize<HubData>(File.ReadAllText(PathName));
        }

        private static void WriteUnsafe(HubData data)
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PathName));
            string temp = PathName + ".tmp";
            File.WriteAllText(temp, new JavaScriptSerializer().Serialize(data), new UTF8Encoding(false));
            if (File.Exists(PathName)) File.Replace(temp, PathName, null);
            else File.Move(temp, PathName);
        }

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var kdf = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(kdf.GetBytes(32));
        }

        public static bool CheckPassword(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored)) return false;
            string[] parts = stored.Split(':');
            if (parts.Length != 2) return false;
            try
            {
                byte[] expected = Convert.FromBase64String(parts[1]);
                using (var kdf = new Rfc2898DeriveBytes(password, Convert.FromBase64String(parts[0]), 100000, HashAlgorithmName.SHA256))
                {
                    byte[] actual = kdf.GetBytes(32);
                    int different = expected.Length ^ actual.Length;
                    for (int i = 0; i < Math.Min(expected.Length, actual.Length); i++) different |= expected[i] ^ actual[i];
                    return different == 0;
                }
            }
            catch (FormatException) { return false; }
        }

        public static string Money(decimal value) => "₹" + value.ToString("N0", CultureInfo.GetCultureInfo("en-IN"));
        public static string CategoryName(HubData d, int id) => d.Categories.FirstOrDefault(x => x.Id == id)?.Name ?? "—";
        public static string CustomerName(HubData d, int id) => d.Customers.FirstOrDefault(x => x.Id == id)?.Name ?? "—";
        public static string EquipmentName(HubData d, int id) => d.Equipment.FirstOrDefault(x => x.Id == id)?.Name ?? "—";
        public static string Initials(string name) => string.Concat((name ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Take(2).Select(x => x.Substring(0, 1))).ToUpperInvariant();
        public static bool HasConflict(HubData d, BookingItem candidate) => d.Bookings.Any(x => x.Id != candidate.Id && x.EquipmentId == candidate.EquipmentId && x.Status == "Approved" && x.StartDate <= candidate.EndDate && candidate.StartDate <= x.EndDate);

        public static void Approve(HubData d, int id)
        {
            var b = d.Bookings.Single(x => x.Id == id);
            if (b.Status != "Pending") throw new InvalidOperationException("Only a pending booking can be approved.");
            var equipment = d.Equipment.Single(x => x.Id == b.EquipmentId);
            if (equipment.Status != "Available" || !d.Categories.Single(x => x.Id == equipment.CategoryId).Active || !d.Customers.Single(x => x.Id == b.CustomerId).Active)
                throw new InvalidOperationException("The equipment, category and customer must be available and active.");
            if (HasConflict(d, b)) throw new InvalidOperationException("These dates overlap an approved booking for this machine.");
            b.Status = "Approved";
        }

        public static string Availability(HubData d, EquipmentItem e)
        {
            if (e.Status != "Available") return e.Status;
            return d.Bookings.Any(b => b.EquipmentId == e.Id && b.Status == "Approved" && b.StartDate.Date <= DateTime.Today && b.EndDate.Date >= DateTime.Today) ? "Rented" : "Available";
        }

        public static IEnumerable<object> BookingRows(HubData d, IEnumerable<BookingItem> source)
        {
            return source.Select(b => new
            {
                b.Id, Code = "#BK-" + b.Id, RecordCode = "#RR-" + b.Id,
                Customer = CustomerName(d, b.CustomerId), Initials = Initials(CustomerName(d, b.CustomerId)),
                Company = d.Customers.FirstOrDefault(c => c.Id == b.CustomerId)?.Company,
                Equipment = EquipmentName(d, b.EquipmentId),
                EquipmentCode = d.Equipment.FirstOrDefault(e => e.Id == b.EquipmentId)?.Code,
                Dates = b.StartDate.ToString("dd MMM") + " - " + b.EndDate.ToString("dd MMM"),
                Days = (b.EndDate.Date - b.StartDate.Date).Days + 1,
                Amount = Money(b.Amount), b.Status,
                CanApprove = b.Status == "Pending", CanCancel = b.Status == "Pending" || b.Status == "Approved",
                CanComplete = b.Status == "Approved", CanPay = !b.Paid && (b.Status == "Approved" || b.Status == "Completed"),
                Payment = b.Paid ? "Paid" : "Pending", PaidDate = b.PaidOn?.ToString("MMM dd, yyyy") ?? "—"
            }).Cast<object>();
        }

        public static byte[] Csv(string[] headers, IEnumerable<string[]> rows)
        {
            Func<string, string> cell = value =>
            {
                string s = value ?? "";
                if (s.Length > 0 && "=+-@".IndexOf(s[0]) >= 0) s = "'" + s;
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            };
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", headers.Select(cell)));
            foreach (var row in rows) sb.AppendLine(string.Join(",", row.Select(cell)));
            return new UTF8Encoding(true).GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        }

        private static HubData Seed()
        {
            var d = new HubData();
            d.Admin.PasswordHash = HashPassword("Admin@123");
            string[] categories = { "Earthmoving", "Lifting", "Power Tools", "Compaction", "Material Handling", "Aerial Lifts" };
            for (int i = 0; i < categories.Length; i++) d.Categories.Add(new CategoryItem { Id = i + 1, Name = categories[i], Active = i != 3 });
            d.Equipment.AddRange(new[]
            {
                new EquipmentItem { Id=1, Name="CAT 320 Excavator", Code="EQ-1042", CategoryId=1, Location="Site Alpha - Yard 2", PricePerDay=450 },
                new EquipmentItem { Id=2, Name="Komatsu Forklift 5T", Code="EQ-2291", CategoryId=2, Location="Main Warehouse", PricePerDay=120 },
                new EquipmentItem { Id=3, Name="Honda Generator 10kVA", Code="EQ-5011", CategoryId=3, Location="Service Bay B", PricePerDay=85, Status="Maintenance" },
                new EquipmentItem { Id=4, Name="JCB 3DX Backhoe", Code="EQ-3084", CategoryId=1, Location="Rajkot Yard", PricePerDay=2000 },
                new EquipmentItem { Id=5, Name="JLG 450AJ Boom Lift", Code="EQ-4050", CategoryId=6, Location="Main Warehouse", PricePerDay=8500 },
                new EquipmentItem { Id=6, Name="Bobcat S650 Skid Steer", Code="EQ-6010", CategoryId=1, Location="Rajkot Yard", PricePerDay=12000 }
            });
            d.Customers.AddRange(new[]
            {
                new CustomerItem { Id=1, Name="Amit Patel", Email="amit.patel@example.com", Phone="+91 98765 43210", Company="Patel Infra" },
                new CustomerItem { Id=2, Name="Sneha Gupta", Email="sneha.g@example.com", Phone="+91 87654 32109", Company="Gupta Builders" },
                new CustomerItem { Id=3, Name="Vikram Singh", Email="vikram.singh@example.com", Phone="+91 76543 21098", Company="Singh Contractors", Active=false },
                new CustomerItem { Id=4, Name="Rajesh Kumar", Email="rajesh.k@example.com", Phone="+91 65432 10987", Company="L&T Construction" },
                new CustomerItem { Id=5, Name="John Smith", Email="john@example.com", Phone="+91 90000 11111", Company="Smith Construction" },
                new CustomerItem { Id=6, Name="Alice Johnson", Email="alice@example.com", Phone="+91 90000 22222", Company="Johnson Infra" },
                new CustomerItem { Id=7, Name="Priya Sharma", Email="priya@example.com", Phone="+91 90000 33333", Company="Sharma Enterprises" }
            });
            DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            d.Bookings.AddRange(new[]
            {
                new BookingItem { Id=9021, CustomerId=5, EquipmentId=1, StartDate=month.AddDays(11), EndDate=month.AddDays(14), Amount=1800, Status="Pending" },
                new BookingItem { Id=9020, CustomerId=6, EquipmentId=4, StartDate=month.AddDays(13), EndDate=month.AddDays(17), Amount=10000, Status="Approved" },
                new BookingItem { Id=9018, CustomerId=4, EquipmentId=5, StartDate=month.AddDays(-4), EndDate=month.AddDays(3), Amount=68000, Status="Completed", Paid=true, PaidOn=month.AddDays(3) },
                new BookingItem { Id=9015, CustomerId=7, EquipmentId=6, StartDate=month, EndDate=month.AddDays(2), Amount=36000, Status="Cancelled" }
            });
            return d;
        }
    }
}

```


### Common file — Infrastructure/AdminPage.cs

```csharp
// Authentication and shared helpers for every admin page.
using System;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace MachineHub
{
    public class AdminPage : Page
    {
        protected override void OnInit(EventArgs e)
        {
            if (!Request.IsAuthenticated || User.Identity.Name != "machinehub-admin")
                Response.Redirect(ResolveUrl("~/Login.aspx"), true);
            ViewStateUserKey = Session.SessionID;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            base.OnInit(e);
        }

        protected string Search => (Request.QueryString["q"] ?? "").Trim();
        protected bool Matches(string text) => string.IsNullOrEmpty(Search) || (text ?? "").IndexOf(Search, StringComparison.OrdinalIgnoreCase) >= 0;
        public string E(object value) => HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.InvariantCulture));
        public string Badge(object value) => (Convert.ToString(value) ?? "").ToLowerInvariant().Replace(" ", "-");
        public string Money(decimal value) => DemoStore.Money(value);

        protected bool Save(Action<HubData> mutation, string success = "Changes saved successfully.")
        {
            try { DemoStore.Update(mutation); Notice(success, true); return true; }
            catch (InvalidOperationException ex) { Notice(ex.Message, false); return false; }
        }

        protected void Notice(string message, bool success = false)
        {
            var layout = Master as AdminMaster;
            if (layout != null) layout.ShowNotice(message, success);
        }

        protected static string Required(string value, string field)
        {
            string s = (value ?? "").Trim();
            if (s.Length == 0 || s.Length > 200) throw new InvalidOperationException(field + " is required and must be at most 200 characters.");
            return s;
        }

        protected static string Email(string value)
        {
            string s = Required(value, "Email address");
            try { if (new MailAddress(s).Address != s) throw new FormatException(); }
            catch (FormatException) { throw new InvalidOperationException("Enter a valid email address."); }
            return s;
        }

        protected void DownloadCsv(string filename, string[] headers, System.Collections.Generic.IEnumerable<string[]> rows)
        {
            byte[] bytes = DemoStore.Csv(headers, rows);
            Response.Clear();
            Response.ContentType = "text/csv; charset=utf-8";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
            Response.BinaryWrite(bytes);
            Response.End();
        }
    }
}

```


### Common file — Content/admin.css

```css
/* Shared design for all nine Machine Hub pages. */
:root{--navy:#0b1c30;--orange:#ff7700;--canvas:#f8f9ff;--line:#e9eaf0;--text:#1a1f2b;--muted:#555861;--blue:#d3e4fe;--green:#13834b;--red:#cf1730;--sidebar:300px}
*{box-sizing:border-box}body{margin:0;background:var(--canvas);color:var(--navy);font-family:"Segoe UI",Arial,sans-serif;font-size:15px;line-height:1.5}a{color:inherit;text-decoration:none}button,input,select{font:inherit}button,a,input,select{touch-action:manipulation}button,input[type=submit],a{cursor:pointer}a:focus-visible,button:focus-visible,input:focus-visible,select:focus-visible{outline:3px solid #ffbc7a;outline-offset:3px}h1,h2,p{margin:0}h1{font-size:30px;line-height:1.3;font-weight:650;color:var(--navy)}h2{font-size:23px;font-weight:500}p{color:var(--muted)}small{display:block;font-size:14px;color:var(--muted);margin-top:5px}strong{font-weight:650}.icon{width:22px;height:22px;display:inline-block;vertical-align:middle;fill:none;stroke:currentColor;stroke-width:1.9;stroke-linecap:round;stroke-linejoin:round;flex-shrink:0}.accent,.text-link{color:var(--orange)}.text-link{font-size:13px;white-space:nowrap}.muted{color:var(--muted)}.green-text{color:#00a676}.danger-text,.danger{color:var(--red)}.right{text-align:right}
.sidebar{position:fixed;inset:0 auto 0 0;width:var(--sidebar);background:var(--navy);color:#c3c7ce;display:flex;flex-direction:column;z-index:20}.brand{display:flex;align-items:flex-start;gap:12px;padding:32px;font-size:29px;font-weight:700;color:white;line-height:1.4;white-space:nowrap}.brand-icon{width:40px;height:40px;display:flex;align-items:center;justify-content:center;border-radius:9px;background:var(--orange);color:white;margin-top:2px}.brand small{font-size:14px;font-weight:400;color:#bfc5cd;margin-top:8px}.sidebar nav{display:flex;flex-direction:column;gap:14px;padding:10px 30px}.sidebar nav a{display:flex;align-items:center;gap:15px;min-height:54px;padding:13px 18px;border-radius:13px;border-left:4px solid transparent}.sidebar nav a:hover{background:#172a3e}.sidebar nav a.active{background:#24282c;border-left-color:var(--orange);color:var(--orange)}.sidebar-footer{margin-top:auto;padding:27px 48px 42px;border-top:1px solid #304054}.sidebar-footer a{display:flex;align-items:center;gap:15px;min-height:40px;margin-top:12px}.sidebar-footer a:last-child{margin-top:28px}.admin-main{margin-left:var(--sidebar);min-height:100vh}.topbar{height:89px;padding:18px 48px 18px 80px;display:flex;align-items:center;justify-content:space-between;gap:24px;border-bottom:1px solid #c9cbd2}.search-box{width:400px;height:49px;border-radius:14px;background:#eff4ff;display:flex;align-items:center;padding:0 15px;gap:12px;color:#7b7d83}.search-box input{background:transparent;border:0;width:100%;outline:0;color:var(--navy);padding:8px 0}.search-box input::placeholder{color:#aaaeb7}.icon-button{border:0;background:none;padding:0;display:inline-flex;align-items:center;justify-content:center;color:inherit}.top-profile{display:flex;align-items:center;gap:16px;font-weight:650;color:#494b52}.top-profile .icon:first-of-type{width:30px;height:30px}.top-profile .icon:last-child{width:15px;height:15px}.menu-button{display:none}.content{padding:44px 48px 64px}.page-header{display:flex;align-items:center;justify-content:space-between;gap:24px;margin-bottom:38px}.page-header p{margin-top:12px;letter-spacing:.2px}.header-actions{display:flex;align-items:center;gap:16px;flex-wrap:wrap}.button{display:inline-flex;align-items:center;justify-content:center;gap:12px;min-height:52px;padding:12px 23px;border-radius:12px;border:1px solid transparent;font-size:14px;font-weight:500;line-height:1.4}.primary{background:var(--orange);color:white}.primary:hover{background:#e66b00}.outline{background:transparent;border-color:#c6c8d1;color:var(--navy)}.outline:hover{background:#eff1f8}.panel{border:1px solid var(--line);border-radius:17px;background:var(--canvas);box-shadow:0 3px 4px #0b1c3010;overflow:hidden;margin-bottom:30px}.panel-heading{padding:32px;display:flex;align-items:center;justify-content:space-between;gap:18px;min-height:104px}.panel-heading h2{font-size:23px}.stats{display:grid;gap:30px;margin-bottom:39px}.stats-five{grid-template-columns:repeat(5,minmax(0,1fr))}.stats-four{grid-template-columns:repeat(4,minmax(0,1fr))}.stats-three{grid-template-columns:repeat(3,minmax(0,1fr))}.stat{min-height:180px;padding:30px 32px;border:1px solid var(--line);border-radius:17px;box-shadow:0 3px 4px #0b1c3010;overflow:hidden}.stat h2{font-size:15px;font-weight:650;letter-spacing:.6px;color:#4a4c54;margin:14px 0 11px}.stat strong{display:block;font-weight:400;font-size:41px;line-height:1.15;white-space:nowrap}.stat p{font-size:14px;margin-top:18px}.stat-icon{width:48px;height:48px;background:#e5eeff;border-radius:13px;display:inline-flex;align-items:center;justify-content:center;color:var(--navy)}.stat-icon.green{background:#e7f5ea;color:#238c30}.stat-icon.blue{background:#e3f2ff;color:#1268da}.stat-icon.orange{background:#fff4e0;color:var(--orange)}.stat-icon.orange-solid{background:var(--orange);color:white;font-size:24px;border-radius:50%}.dark{background:#1a1f2b;border-color:#1a1f2b}.dark h2{color:#888c9a}.dark strong{color:var(--orange)}.horizontal{display:flex;align-items:center;gap:24px}.horizontal h2{margin-top:0}.category-value{font-size:31px!important;white-space:normal!important}.table-scroll{width:100%;overflow-x:auto}.data-table{border-collapse:collapse;width:100%;font-size:15px;min-width:780px}.data-table th{background:white;font-size:13px;letter-spacing:.6px;text-align:left;color:#4b4d55;padding:21px 32px;white-space:nowrap;border-top:1px solid var(--line);border-bottom:1px solid var(--line)}.data-table th.right{text-align:right}.data-table td{padding:27px 32px;border-bottom:1px solid #eceef5;color:#4e5059;vertical-align:middle}.data-table td:first-child strong,.amount{color:var(--navy)!important}.item-name{display:flex;align-items:center;gap:16px;color:var(--navy)}.equipment-icon{height:48px;width:48px;min-width:48px;display:flex;align-items:center;justify-content:center;border-radius:13px;background:var(--blue);color:var(--text)}.avatar{height:40px;width:40px;min-width:40px;border-radius:50%;background:#dde2f6;display:flex;align-items:center;justify-content:center;font-size:12px;color:var(--navy)}.amount{font-weight:650;white-space:nowrap}.badge{display:inline-block;border-radius:20px;padding:3px 12px;font-size:12px;white-space:nowrap;font-weight:600}.badge.pending,.badge.rented,.badge.active{color:#cb7200;background:#fff2dd}.badge.available,.badge.paid{color:#007553;background:#d8f8e8}.badge.approved{color:#258c32;background:#e7f5e9}.badge.cancelled,.badge.maintenance{color:#be1931;background:#ffe2e8}.badge.completed,.badge.inactive{color:#555d6a;background:#e9ebf1}.row-actions{display:flex;justify-content:flex-end;align-items:center;gap:14px}.action{font-size:13px;background:none;border:0;padding:5px 0;white-space:nowrap;color:#576278}.action:hover{text-decoration:underline}.action.approve{color:#238c30}.action.danger{color:#d9152c}.table-footer{display:flex;align-items:center;justify-content:space-between;gap:16px;padding:24px;background:white;min-height:90px;color:#565961;font-size:14px}.pagination-buttons{display:flex;gap:8px}.pagination-buttons button{min-width:40px;height:42px;padding:0 13px;border:1px solid #d7dae3;background:white;border-radius:9px;color:var(--text)}.pagination-buttons button.current{background:var(--orange);color:white;border-color:var(--orange)}.pagination-buttons button:disabled{opacity:.4;cursor:default}.empty-row td{text-align:center;padding:52px;color:#686c76}.filters{display:flex;align-items:flex-end;gap:24px;padding:23px 24px;margin-bottom:32px;flex-wrap:wrap}.filters .field{min-width:210px;margin:0}.field{display:flex;flex-direction:column;gap:7px;margin-bottom:18px}.field label{font-size:13px;font-weight:650;letter-spacing:.4px;color:#434650}.field input,.field select,select{border:1px solid #c5c7d0;border-radius:11px;background:white;min-height:50px;padding:11px 16px;color:var(--navy);max-width:100%;width:100%}.field input:focus,.field select:focus{border-color:var(--orange)}.header-actions>select,.panel-heading select{width:auto;min-width:145px}.booking-filters{padding:0}.booking-filters .field{min-width:170px}.range-to{padding-bottom:14px}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:0 24px}.editor{padding:30px}.editor h2{margin-bottom:24px}.editor p{margin-bottom:20px}.checkbox-field{justify-content:center;min-height:50px}.checkbox-field span{display:flex;align-items:center;gap:12px}.checkbox-field input{width:18px;min-height:18px;accent-color:var(--orange)}.notice{padding:15px 20px;border-radius:10px;margin-bottom:24px;border:1px solid #efb4ba}.notice.error{color:#a51e32;background:#fff0f2}.notice.success{color:#08794c;background:#eaf9f0;border-color:#afd8c0}.details{display:grid;grid-template-columns:150px 1fr;gap:12px;margin-bottom:28px}.details dt{color:#686c76}.details dd{margin:0}.progress-track{height:12px;background:#dbe8ff;border-radius:10px;margin-top:25px;overflow:hidden}.progress-track span{height:100%;display:block;background:var(--orange);border-radius:10px}
.profile-content{max-width:1090px;margin:0 auto;padding-top:0}.profile-layout{display:grid;grid-template-columns:340px 1fr;gap:32px}.profile-card{min-height:514px;text-align:center;position:relative}.profile-banner{background:var(--blue);height:129px}.profile-avatar{height:145px;width:145px;margin:-64px auto 25px;background:#e5eeff;position:relative;border-radius:50%;border:4px solid #f8f9ff;display:flex;align-items:center;justify-content:center}.profile-avatar>.icon{width:84px;height:84px;color:#4a4c54;stroke-width:2}.avatar-edit{width:40px;height:40px;background:var(--orange);border-radius:50%;position:absolute;right:2px;bottom:2px;display:flex;align-items:center;justify-content:center;font-size:21px}.profile-card h2{font-size:23px}.role-badge{display:inline-block;padding:6px 14px;background:#dce8ff;border-radius:24px;font-size:13px;margin-top:10px}.profile-contact{border-top:1px solid var(--line);margin:38px 40px 26px;padding-top:20px;text-align:left;word-break:break-word}.profile-contact p{display:flex;gap:16px;align-items:center;margin:11px 0}.profile-contact .icon{width:20px;height:20px}.settings-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:30px 24px;align-content:start}.settings-tile{padding:32px;min-height:210px;position:relative;margin:0}.settings-tile:hover{border-color:#ffbc7a;box-shadow:0 5px 15px #0b1c3014}.settings-tile h2{font-size:21px;margin-top:22px}.settings-tile p{font-size:15px;margin-top:7px}.tile-arrow{position:absolute;right:28px;top:23px;color:#bfc3cd;font-size:28px}.logout-tile{background:#f9f7fb;border-color:#fae9ed}.logout-tile h2,.logout-tile .stat-icon{color:#d71325}.logout-tile .stat-icon{background:#fdeef1}.profile-content>.editor{margin-top:30px}
.login-header{height:89px;background:white;border-bottom:1px solid var(--line);display:flex;align-items:center}.brand-light{color:var(--navy);padding:15px 40px;font-size:27px}.brand-light small{color:#727680;font-size:12px;margin-top:0}.login-main{min-height:calc(100vh - 89px);padding:42px 20px;display:flex;align-items:center;justify-content:center}.login-card{width:460px;max-width:100%;padding:38px 40px;background:white;border:1px solid #dfe2eb;border-radius:15px;box-shadow:0 8px 28px #0b1c300c}.login-card h1{font-size:34px;text-align:center}.login-card>p{text-align:center;font-size:14px;margin:7px 0 24px}.login-tab{text-align:center;font-weight:650;color:var(--navy);padding-bottom:12px;border-bottom:2px solid var(--orange);margin-bottom:26px}.login-message{display:block;font-size:13px;color:var(--red);margin-bottom:14px}.login-message:empty{display:none}.input-with-icon{border:1px solid #c6c8d1;background:#f8f9ff;border-radius:7px;display:flex;align-items:center;height:50px;padding:0 10px;gap:12px;box-shadow:0 1px 2px #0b1c3010}.input-with-icon:focus-within{border-color:var(--orange);outline:2px solid #ffdab8}.input-with-icon .icon{color:#7b7e88;width:20px;height:20px}.input-with-icon input{background:transparent;border:0!important;min-width:0;width:100%;padding:10px 0;outline:0;box-shadow:none}.label-row{display:flex;align-items:center;justify-content:space-between;gap:10px}.label-row a{color:var(--orange);font-size:12px}.remember{display:flex;align-items:center;gap:8px;margin:4px 0 22px;font-size:13px;color:#5b5f69}.remember input{width:17px;height:17px;accent-color:var(--orange)}.login-button{width:100%;font-size:21px;font-weight:600;border-radius:7px;box-shadow:0 3px 5px #0b1c3010}.login-footer{margin-top:25px;padding-top:16px;border-top:1px solid #dce1ef;text-align:center;font-size:13px;color:#626670}.password-toggle{height:28px;width:30px}
@media(min-width:1550px){.content{padding-top:46px}.profile-content{padding-top:4px}.stats-five .stat{padding:30px 32px}}
@media(max-width:1450px){:root{--sidebar:250px}.brand{font-size:24px;padding:27px 24px}.sidebar nav{padding:10px 20px}.sidebar-footer{padding-left:35px}.content{padding:34px 32px}.topbar{padding-left:40px;padding-right:32px}.stats{gap:18px}.stat{padding:24px 20px}.stat strong{font-size:34px}.data-table th,.data-table td{padding-left:23px;padding-right:23px}.profile-layout{grid-template-columns:300px 1fr}.settings-tile{padding:25px}.page-header{gap:15px}.header-actions{gap:12px}.button{padding-left:19px;padding-right:19px}}
@media(max-width:1150px){.stats-five{grid-template-columns:repeat(3,minmax(0,1fr))}.stats-four{grid-template-columns:repeat(2,minmax(0,1fr))}.stats-three{grid-template-columns:repeat(3,minmax(0,1fr))}.horizontal{display:block}.horizontal h2{margin-top:13px}.category-value{font-size:24px!important}.page-header{align-items:flex-start;flex-direction:column}.profile-layout{grid-template-columns:1fr}.profile-card{max-width:420px;width:100%;margin:0 auto}.search-box{width:300px}.top-profile{gap:9px}}
@media(max-width:850px){:root{--sidebar:270px}.sidebar{transform:translateX(-100%);transition:transform .2s}.nav-open .sidebar{transform:translateX(0);box-shadow:8px 0 25px #0b1c3040}.admin-main{margin-left:0}.topbar{padding:16px 20px;gap:16px}.menu-button{display:inline-flex}.search-box{width:100%;max-width:380px}.top-profile{font-size:12px;white-space:nowrap}.top-profile .icon:first-of-type{width:23px;height:23px}.content{padding:28px 20px}.stats-three{grid-template-columns:1fr}.stats-five{grid-template-columns:repeat(2,minmax(0,1fr))}.stats-five .stat:last-child{grid-column:1/-1}.table-footer{flex-wrap:wrap}.panel-heading{padding:22px;flex-wrap:wrap}.filters{gap:16px}.filters .field{flex:1;min-width:180px}.profile-contact{margin-left:30px;margin-right:30px}h1{font-size:26px}}
@media(max-width:520px){.stats-five,.stats-four,.settings-grid,.form-grid{grid-template-columns:1fr}.stats-five .stat:last-child{grid-column:auto}.top-profile{font-size:0;gap:5px}.topbar{gap:12px}.top-profile .icon:last-child{display:none}.login-card{padding:29px 24px}.login-card h1{font-size:29px}.brand-light{padding-left:24px}.button{min-height:46px}.header-actions{width:100%}.header-actions>.button{flex:1}.editor{padding:22px}.pagination-buttons{gap:5px}.pagination-buttons button{min-width:32px;padding:0 10px}.details{grid-template-columns:100px 1fr}.range-to{display:none}.profile-layout{gap:24px}}

```


### Common file — Content/icons.svg

```xml
<svg xmlns="http://www.w3.org/2000/svg">
  <symbol id="tools" viewBox="0 0 24 24"><path d="m14 5 5 5M3 21l8-8M14 3l-3 3 2 3 3 1 3-3 2 2-5 5-5-1-1-5 5-5zM3 3l5 5m-5-5 4 1 1 4m7 7 6 6-3 1-5-6"/></symbol>
  <symbol id="dashboard" viewBox="0 0 24 24"><path d="M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z"/></symbol>
  <symbol id="categories" viewBox="0 0 24 24"><path d="m12 3 4 7H8zM3 14h7v7H3z"/><circle cx="18" cy="17.5" r="3.5"/></symbol>
  <symbol id="users" viewBox="0 0 24 24"><circle cx="9" cy="7" r="3"/><path d="M2 21v-3c0-3 3-5 7-5s7 2 7 5v3H2zM16 4a3 3 0 0 1 0 6m2 4c3 0 4 2 4 5v2"/></symbol>
  <symbol id="user" viewBox="0 0 24 24"><circle cx="12" cy="7" r="3"/><path d="M4 21v-3c0-3 4-5 8-5s8 2 8 5v3H4z"/></symbol>
  <symbol id="user-circle" viewBox="0 0 24 24"><circle cx="12" cy="12" r="10"/><circle cx="12" cy="9" r="3"/><path d="M4 19c2-5 14-5 16 0"/></symbol>
  <symbol id="calendar" viewBox="0 0 24 24"><path d="M3 5h18v16H3zM3 10h18M7 3v4m10-4v4m-9 9 3 3 5-5"/></symbol>
  <symbol id="receipt" viewBox="0 0 24 24"><path d="M5 2l2 2 2-2 3 2 3-2 2 2 2-2v20l-2-2-2 2-3-2-3 2-2-2-2 2zM8 8h8m-8 4h8m-8 4h5"/></symbol>
  <symbol id="chart" viewBox="0 0 24 24"><path d="M3 3h18v18H3zM7 17v-5m5 5V7m5 10v-8"/></symbol>
  <symbol id="settings" viewBox="0 0 24 24"><path d="m9 3 1-2h4l1 2 3 2 2-1 2 4-2 2v4l2 2-2 4-2-1-3 2-1 2h-4l-1-2-3-2-2 1-2-4 2-2v-4L2 8l2-4 2 1z"/><circle cx="12" cy="12" r="3"/></symbol>
  <symbol id="logout" viewBox="0 0 24 24"><path d="M10 3H3v18h7m5-14 5 5-5 5M8 12h12"/></symbol>
  <symbol id="mail" viewBox="0 0 24 24"><path d="M3 5h18v14H3zM3 5l9 7 9-7"/></symbol>
  <symbol id="lock" viewBox="0 0 24 24"><rect x="4" y="10" width="16" height="11" rx="2"/><path d="M8 10V6a4 4 0 0 1 8 0v4m-4 5v2"/></symbol>
  <symbol id="eye" viewBox="0 0 24 24"><path d="M2 12s3-7 10-7 10 7 10 7-3 7-10 7S2 12 2 12z"/><circle cx="12" cy="12" r="3"/></symbol>
  <symbol id="search" viewBox="0 0 24 24"><circle cx="10" cy="10" r="7"/><path d="m15 15 7 7"/></symbol>
  <symbol id="menu" viewBox="0 0 24 24"><path d="M3 5h18M3 12h18M3 19h18"/></symbol>
  <symbol id="chevron" viewBox="0 0 24 24"><path d="m5 9 7 7 7-7"/></symbol>
  <symbol id="check-circle" viewBox="0 0 24 24"><circle cx="12" cy="12" r="10"/><path d="m7 12 3 3 7-7"/></symbol>
  <symbol id="truck" viewBox="0 0 24 24"><path d="M2 5h12v12H2zM14 9h4l4 5v3h-8"/><circle cx="6" cy="18" r="2"/><circle cx="18" cy="18" r="2"/></symbol>
  <symbol id="trend" viewBox="0 0 24 24"><path d="m3 17 6-6 4 4 8-10m-6 0h6v6"/></symbol>
  <symbol id="box" viewBox="0 0 24 24"><path d="M3 3h18v18H3zM3 8h18m-13 5h8"/></symbol>
  <symbol id="phone" viewBox="0 0 24 24"><path d="m4 3 4-1 3 6-3 2c1 3 3 5 6 6l2-3 6 3-1 4c-1 4-18-6-17-17z"/></symbol>
  <symbol id="pin" viewBox="0 0 24 24"><path d="M20 10c0 6-8 12-8 12S4 16 4 10a8 8 0 0 1 16 0z"/><circle cx="12" cy="10" r="3"/></symbol>
  <symbol id="help" viewBox="0 0 24 24"><circle cx="12" cy="12" r="10"/><path d="M9 8a3 3 0 1 1 4 3c-1 1-1 2-1 3m0 3h.01"/></symbol>
</svg>

```


### Common file — Scripts/admin.js

```javascript
// Password visibility, responsive navigation and real table pagination.
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('.search-box input').forEach(function (input) {
        input.addEventListener('keydown', function (event) {
            if (event.key !== 'Enter') return;
            event.preventDefault();
            var button = input.closest('.search-box').querySelector('a');
            if (button) button.click();
        });
    });
    document.querySelectorAll('[data-password]').forEach(function (button) {
        button.addEventListener('click', function () {
            var field = document.getElementById(button.dataset.password);
            if (!field) return;
            var visible = field.type === 'password';
            field.type = visible ? 'text' : 'password';
            button.setAttribute('aria-pressed', String(visible));
            button.setAttribute('aria-label', visible ? 'Hide password' : 'Show password');
        });
    });
    document.querySelectorAll('[data-menu]').forEach(function (button) {
        button.setAttribute('aria-expanded', 'false');
        button.addEventListener('click', function () {
            var open = document.body.classList.toggle('nav-open');
            button.setAttribute('aria-expanded', String(open));
        });
    });
    document.addEventListener('click', function (event) {
        if (document.body.classList.contains('nav-open') && !event.target.closest('.sidebar') && !event.target.closest('[data-menu]')) {
            document.body.classList.remove('nav-open');
            document.querySelectorAll('[data-menu]').forEach(function (button) { button.setAttribute('aria-expanded', 'false'); });
        }
    });
    document.querySelectorAll('.paginated').forEach(function (table) {
        var body = table.tBodies[0];
        if (!body) return;
        var rows = Array.from(body.rows);
        var footer = table.closest('.panel').querySelector('[data-pagination]');
        if (!footer) return;
        var size = Math.max(1, Number(table.dataset.pageSize) || 5);
        var pages = Math.max(1, Math.ceil(rows.length / size));
        var page = 1;
        if (!rows.length) {
            var row = body.insertRow();
            row.className = 'empty-row';
            var cell = row.insertCell();
            cell.colSpan = table.tHead.rows[0].cells.length;
            cell.textContent = 'No matching records found.';
        }
        function addButton(container, label, target, disabled, selected) {
            var button = document.createElement('button');
            button.type = 'button';
            button.textContent = label;
            button.disabled = disabled;
            if (selected) { button.className = 'current'; button.setAttribute('aria-current', 'page'); }
            button.addEventListener('click', function () { page = target; render(); });
            container.appendChild(button);
        }
        function render() {
            rows.forEach(function (row, index) { row.hidden = index < (page - 1) * size || index >= page * size; });
            footer.replaceChildren();
            var label = document.createElement('span');
            label.textContent = rows.length ? 'Showing ' + ((page - 1) * size + 1) + ' to ' + Math.min(page * size, rows.length) + ' of ' + rows.length + ' entries' : 'Showing 0 entries';
            footer.appendChild(label);
            var buttons = document.createElement('div');
            buttons.className = 'pagination-buttons';
            addButton(buttons, 'Prev', page - 1, page === 1, false);
            var first = Math.max(1, Math.min(page - 1, pages - 2));
            for (var i = first; i <= Math.min(pages, first + 2); i++) addButton(buttons, String(i), i, false, i === page);
            addButton(buttons, 'Next', page + 1, page === pages, false);
            footer.appendChild(buttons);
        }
        render();
    });
});

```


### Common file — Web.config

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <system.web>
    <compilation debug="true" targetFramework="4.8" />
    <httpRuntime targetFramework="4.8" />
    <authentication mode="Forms">
      <forms loginUrl="~/Login.aspx" defaultUrl="~/Dashboard.aspx" timeout="60" slidingExpiration="false" cookieless="UseCookies" cookieSameSite="Lax" />
    </authentication>
    <authorization><deny users="?" /></authorization>
    <pages validateRequest="true" enableViewStateMac="true" enableEventValidation="true" />
    <sessionState mode="InProc" timeout="30" cookieless="UseCookies" cookieSameSite="Lax" />
    <httpCookies httpOnlyCookies="true" sameSite="Lax" />
    <customErrors mode="RemoteOnly" />
  </system.web>
  <location path="Login.aspx"><system.web><authorization><allow users="*" /></authorization></system.web></location>
  <location path="Content"><system.web><authorization><allow users="*" /></authorization></system.web></location>
  <location path="Scripts"><system.web><authorization><allow users="*" /></authorization></system.web></location>
  <system.webServer>
    <defaultDocument><files><clear /><add value="Default.aspx" /></files></defaultDocument>
  </system.webServer>
</configuration>

```


### Common file — Default.aspx

```html
<%@ Page Language="C#" AutoEventWireup="false" CodeBehind="Default.aspx.cs" Inherits="MachineHub.DefaultPage" %>

```


### Common file — Default.aspx.cs

```csharp
using System;
using System.Web.UI;
namespace MachineHub
{
    public partial class DefaultPage : Page
    {
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); Response.Redirect(Request.IsAuthenticated ? "Dashboard.aspx" : "Login.aspx"); }
    }
}

```


### Common file — Default.aspx.designer.cs

```csharp
// ASP.NET Web Forms control declarations. Keep with its page.
namespace MachineHub
{
    public partial class DefaultPage
    {
    }
}

```


### Common file — Properties/AssemblyInfo.cs

```csharp
using System.Reflection;
using System.Runtime.InteropServices;
[assembly: AssemblyTitle("MachineHub")]
[assembly: AssemblyDescription("Machine Hub ASP.NET Web Forms admin panel")]
[assembly: AssemblyCompany("Machine Hub")]
[assembly: AssemblyProduct("Machine Hub")]
[assembly: ComVisible(false)]
[assembly: Guid("d129d738-278c-42b3-b06c-9f7f7db8d042")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

```


### Common file — MachineHub.csproj

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project ToolsVersion="15.0" DefaultTargets="Build" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <Import Project="$(MSBuildBinPath)\Microsoft.Common.props" Condition="Exists('$(MSBuildBinPath)\Microsoft.Common.props')" />
  <PropertyGroup>
    <Configuration Condition="'$(Configuration)' == ''">Debug</Configuration>
    <Platform Condition="'$(Platform)' == ''">AnyCPU</Platform>
    <ProjectGuid>{D129D738-278C-42B3-B06C-9F7F7DB8D042}</ProjectGuid>
    <ProjectTypeGuids>{349C5851-65DF-11DA-9384-00065B846F21};{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}</ProjectTypeGuids>
    <OutputType>Library</OutputType><RootNamespace>MachineHub</RootNamespace><AssemblyName>MachineHub</AssemblyName>
    <TargetFrameworkVersion>v4.8</TargetFrameworkVersion><LangVersion>7.3</LangVersion><UseIISExpress>true</UseIISExpress>
    <VisualStudioVersion Condition="'$(VisualStudioVersion)' == ''">17.0</VisualStudioVersion>
    <VSToolsPath Condition="'$(VSToolsPath)' == ''">$(MSBuildExtensionsPath32)\Microsoft\VisualStudio\v$(VisualStudioVersion)</VSToolsPath>
  </PropertyGroup>
  <PropertyGroup Condition="'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'"><DebugSymbols>true</DebugSymbols><DebugType>full</DebugType><Optimize>false</Optimize><OutputPath>bin\</OutputPath><DefineConstants>DEBUG;TRACE</DefineConstants></PropertyGroup>
  <PropertyGroup Condition="'$(Configuration)|$(Platform)' == 'Release|AnyCPU'"><DebugType>pdbonly</DebugType><Optimize>true</Optimize><OutputPath>bin\</OutputPath><DefineConstants>TRACE</DefineConstants></PropertyGroup>
  <ItemGroup>
    <Reference Include="System" /><Reference Include="System.Core" /><Reference Include="System.Web" /><Reference Include="System.Web.Extensions" /><Reference Include="System.Xml" /><Reference Include="System.Configuration" />
  </ItemGroup>
  <ItemGroup>
    <Compile Include="Admin.Master.cs"><DependentUpon>Admin.Master</DependentUpon></Compile>
    <Compile Include="Admin.Master.designer.cs"><DependentUpon>Admin.Master</DependentUpon></Compile>
    <Compile Include="Bookings.aspx.cs"><DependentUpon>Bookings.aspx</DependentUpon></Compile>
    <Compile Include="Bookings.aspx.designer.cs"><DependentUpon>Bookings.aspx</DependentUpon></Compile>
    <Compile Include="Categories.aspx.cs"><DependentUpon>Categories.aspx</DependentUpon></Compile>
    <Compile Include="Categories.aspx.designer.cs"><DependentUpon>Categories.aspx</DependentUpon></Compile>
    <Compile Include="Customers.aspx.cs"><DependentUpon>Customers.aspx</DependentUpon></Compile>
    <Compile Include="Customers.aspx.designer.cs"><DependentUpon>Customers.aspx</DependentUpon></Compile>
    <Compile Include="Dashboard.aspx.cs"><DependentUpon>Dashboard.aspx</DependentUpon></Compile>
    <Compile Include="Dashboard.aspx.designer.cs"><DependentUpon>Dashboard.aspx</DependentUpon></Compile>
    <Compile Include="Default.aspx.cs"><DependentUpon>Default.aspx</DependentUpon></Compile>
    <Compile Include="Default.aspx.designer.cs"><DependentUpon>Default.aspx</DependentUpon></Compile>
    <Compile Include="Equipment.aspx.cs"><DependentUpon>Equipment.aspx</DependentUpon></Compile>
    <Compile Include="Equipment.aspx.designer.cs"><DependentUpon>Equipment.aspx</DependentUpon></Compile>
    <Compile Include="Infrastructure\AdminPage.cs"></Compile>
    <Compile Include="Infrastructure\DemoStore.cs"></Compile>
    <Compile Include="Infrastructure\HubData.cs"></Compile>
    <Compile Include="Login.aspx.cs"><DependentUpon>Login.aspx</DependentUpon></Compile>
    <Compile Include="Login.aspx.designer.cs"><DependentUpon>Login.aspx</DependentUpon></Compile>
    <Compile Include="Properties\AssemblyInfo.cs"></Compile>
    <Compile Include="RentalRecords.aspx.cs"><DependentUpon>RentalRecords.aspx</DependentUpon></Compile>
    <Compile Include="RentalRecords.aspx.designer.cs"><DependentUpon>RentalRecords.aspx</DependentUpon></Compile>
    <Compile Include="Reports.aspx.cs"><DependentUpon>Reports.aspx</DependentUpon></Compile>
    <Compile Include="Reports.aspx.designer.cs"><DependentUpon>Reports.aspx</DependentUpon></Compile>
    <Compile Include="Settings.aspx.cs"><DependentUpon>Settings.aspx</DependentUpon></Compile>
    <Compile Include="Settings.aspx.designer.cs"><DependentUpon>Settings.aspx</DependentUpon></Compile>
  </ItemGroup>
  <ItemGroup>
    <Content Include="Admin.Master" />
    <Content Include="Bookings.aspx" />
    <Content Include="Categories.aspx" />
    <Content Include="Content\admin.css" />
    <Content Include="Content\icons.svg" />
    <Content Include="Customers.aspx" />
    <Content Include="Dashboard.aspx" />
    <Content Include="Default.aspx" />
    <Content Include="Equipment.aspx" />
    <Content Include="Login.aspx" />
    <Content Include="RentalRecords.aspx" />
    <Content Include="Reports.aspx" />
    <Content Include="Scripts\admin.js" />
    <Content Include="Settings.aspx" />
    <Content Include="Web.config" />
  </ItemGroup>
  <Import Project="$(MSBuildBinPath)\Microsoft.CSharp.targets" />
  <Import Project="$(VSToolsPath)\WebApplications\Microsoft.WebApplication.targets" />
  <ProjectExtensions><VisualStudio><FlavorProperties GUID="{349C5851-65DF-11DA-9384-00065B846F21}"><WebProjectProperties><UseIIS>True</UseIIS><AutoAssignPort>True</AutoAssignPort><IISUrl>http://localhost:51482/</IISUrl><SaveServerSettingsInUserFile>False</SaveServerSettingsInUserFile></WebProjectProperties></FlavorProperties></VisualStudio></ProjectExtensions>
</Project>

```


### Common file — MachineHub.sln

```text
Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
VisualStudioVersion = 17.0.31903.59
MinimumVisualStudioVersion = 10.0.40219.1
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "MachineHub", "MachineHub.csproj", "{D129D738-278C-42B3-B06C-9F7F7DB8D042}"
EndProject
Global
    GlobalSection(SolutionConfigurationPlatforms) = preSolution
        Debug|Any CPU = Debug|Any CPU
        Release|Any CPU = Release|Any CPU
    EndGlobalSection
    GlobalSection(ProjectConfigurationPlatforms) = postSolution
        {D129D738-278C-42B3-B06C-9F7F7DB8D042}.Debug|Any CPU.ActiveCfg = Debug|AnyCPU
        {D129D738-278C-42B3-B06C-9F7F7DB8D042}.Debug|Any CPU.Build.0 = Debug|AnyCPU
        {D129D738-278C-42B3-B06C-9F7F7DB8D042}.Release|Any CPU.ActiveCfg = Release|AnyCPU
        {D129D738-278C-42B3-B06C-9F7F7DB8D042}.Release|Any CPU.Build.0 = Release|AnyCPU
    EndGlobalSection
EndGlobal

```
