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
    <header class="login-header"><a href="Login.aspx" class="brand brand-light"><span class="brand-icon"><svg class="icon" aria-hidden="true"><use href="../Content/icons.svg#tools" /></svg></span><span>Machine<span class="accent">Hub</span><small>Admin Panel</small></span></a></header>
    <main class="login-main">
        <section class="login-card" aria-labelledby="loginHeading">
            <h1 id="loginHeading">Welcome Back</h1>
            <p>Enter your credentials to access your portal.</p>
            <div class="login-tab">Admin Login</div>
            <asp:Label ID="lblMessage" runat="server" CssClass="login-message" role="alert" />
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtEmail" Text="EMAIL ADDRESS" />
                <div class="input-with-icon"><svg class="icon" aria-hidden="true"><use href="../Content/icons.svg#mail" /></svg><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="200" placeholder="admin@machinehub.com" autocomplete="username" /></div>
            </div>
            <div class="field">
                <div class="label-row"><asp:Label runat="server" AssociatedControlID="txtPassword" Text="PASSWORD" /><asp:LinkButton ID="btnForgot" runat="server" OnClick="Forgot_Click" CausesValidation="false" Text="Forgot Password?" /></div>
                <div class="input-with-icon"><svg class="icon" aria-hidden="true"><use href="../Content/icons.svg#lock" /></svg><asp:TextBox ID="txtPassword" runat="server" ClientIDMode="Static" TextMode="Password" placeholder="Enter your password" autocomplete="current-password" /><button type="button" class="icon-button password-toggle" data-password="txtPassword" aria-label="Show password" aria-pressed="false"><svg class="icon" aria-hidden="true"><use href="../Content/icons.svg#eye" /></svg></button></div>
            </div>
            <asp:CheckBox ID="chkRemember" runat="server" Text="Remember me" CssClass="remember" />
            <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="Login_Click" CssClass="button primary login-button" />
            <div class="login-footer">Authorized administrators only. &bull; <a href="../Default.aspx" style="color:#f97316;font-weight:600;">Customer Site &rarr;</a></div>
        </section>
    </main>
</form>
<script src="<%= ResolveUrl("~/Scripts/admin.js") %>"></script>
</body>
</html>
