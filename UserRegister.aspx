<%@ Page Title="Register - MachineHub" Language="C#" AutoEventWireup="true" CodeBehind="UserRegister.aspx.cs" Inherits="machinehub.Auth.UserRegister" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Create Account - MachineHub</title>
    <style>
        * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
        }
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #0f172a 0%, #1e293b 100%);
            min-height: 100vh;
            display: flex;
            flex-direction: column;
            color: #1e293b;
        }
        .auth-header {
            background-color: #0b1220;
            padding: 16px 32px;
            border-bottom: 1px solid rgba(255, 255, 255, 0.08);
        }
        .brand-logo {
            font-size: 22px;
            font-weight: 800;
            color: #ffffff;
            letter-spacing: -0.5px;
        }
        .brand-logo span {
            color: #f97316;
        }
        .auth-container {
            flex: 1;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 32px 16px;
        }
        .auth-card {
            background: #ffffff;
            width: 100%;
            max-width: 460px;
            border-radius: 14px;
            padding: 34px 32px;
            box-shadow: 0 20px 45px rgba(0, 0, 0, 0.35);
        }
        .auth-card h1 {
            font-size: 24px;
            font-weight: 700;
            color: #0f172a;
            margin-bottom: 6px;
        }
        .auth-subtitle {
            font-size: 14px;
            color: #64748b;
            margin-bottom: 22px;
        }
        .form-group {
            margin-bottom: 16px;
        }
        .form-group label {
            display: block;
            font-size: 12px;
            font-weight: 700;
            color: #334155;
            letter-spacing: 0.5px;
            margin-bottom: 6px;
            text-transform: uppercase;
        }
        .form-group input[type="text"],
        .form-group input[type="email"],
        .form-group input[type="tel"],
        .form-group input[type="password"] {
            width: 100%;
            padding: 11px 14px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font-size: 14px;
            color: #0f172a;
            outline: none;
            transition: border-color 0.2s ease, box-shadow 0.2s ease;
        }
        .form-group input:focus {
            border-color: #f97316;
            box-shadow: 0 0 0 3px rgba(249, 115, 22, 0.15);
        }
        .validator-msg {
            display: block;
            color: #dc2626;
            font-size: 12px;
            margin-top: 4px;
        }
        .hint-text {
            font-size: 11px;
            color: #64748b;
            margin-top: 4px;
        }
        .terms-row {
            display: flex;
            align-items: center;
            gap: 8px;
            margin: 14px 0 20px;
            font-size: 13px;
            color: #475569;
        }
        .btn-submit {
            width: 100%;
            padding: 12px;
            background-color: #f97316;
            color: #ffffff;
            border: none;
            border-radius: 8px;
            font-size: 15px;
            font-weight: 700;
            cursor: pointer;
            transition: background-color 0.2s ease;
        }
        .btn-submit:hover {
            background-color: #ea580c;
        }
        .alert-error {
            background-color: #fef2f2;
            border: 1px solid #fecaca;
            color: #b91c1c;
            padding: 10px 14px;
            border-radius: 8px;
            font-size: 13px;
            margin-bottom: 16px;
        }
        .alert-success {
            background-color: #f0fdf4;
            border: 1px solid #bbf7d0;
            color: #15803d;
            padding: 10px 14px;
            border-radius: 8px;
            font-size: 13px;
            margin-bottom: 16px;
        }
        .auth-footer {
            text-align: center;
            padding: 14px;
            color: #94a3b8;
            font-size: 12px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <header class="auth-header">
            <div class="brand-logo">Machine<span>Hub</span></div>
        </header>

        <main class="auth-container">
            <div class="auth-card">
                <h1>Create Account</h1>
                <p class="auth-subtitle">Register a new MachineHub user account.</p>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-error">
                    <asp:Label ID="lblError" runat="server" />
                </asp:Panel>

                <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert-success">
                    <asp:Label ID="lblSuccess" runat="server" />
                </asp:Panel>

                <div class="form-group">
                    <label>Full Name</label>
                    <asp:TextBox ID="txtFullName" runat="server" placeholder="Parth Bhadarka" />
                    <asp:RequiredFieldValidator ID="rfvFullName" runat="server"
                        ControlToValidate="txtFullName"
                        ErrorMessage="Full name is required."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                    <asp:RegularExpressionValidator ID="revFullName" runat="server"
                        ControlToValidate="txtFullName"
                        ValidationExpression="^[a-zA-Z\s]{3,50}$"
                        ErrorMessage="Name must be 3 to 50 letters only."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <div class="form-group">
                    <label>Email Address</label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" placeholder="name@example.com" />
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
                        ControlToValidate="txtEmail"
                        ErrorMessage="Email address is required."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                    <asp:RegularExpressionValidator ID="revEmail" runat="server"
                        ControlToValidate="txtEmail"
                        ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
                        ErrorMessage="Enter a valid email address."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <div class="form-group">
                    <label>Mobile Number</label>
                    <asp:TextBox ID="txtPhone" runat="server" TextMode="Phone" MaxLength="10" placeholder="9876543210" />
                    <asp:RequiredFieldValidator ID="rfvPhone" runat="server"
                        ControlToValidate="txtPhone"
                        ErrorMessage="Mobile number is required."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                    <asp:RegularExpressionValidator ID="revPhone" runat="server"
                        ControlToValidate="txtPhone"
                        ValidationExpression="^[6-9]\d{9}$"
                        ErrorMessage="Enter a valid 10-digit mobile number."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <div class="form-group">
                    <label>Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" placeholder="Create password" />
                    <div class="hint-text">Minimum 8 chars with uppercase, lowercase, digit, and special character.</div>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server"
                        ControlToValidate="txtPassword"
                        ErrorMessage="Password is required."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                    <asp:RegularExpressionValidator ID="revPassword" runat="server"
                        ControlToValidate="txtPassword"
                        ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#_]).{8,}$"
                        ErrorMessage="Use 8+ chars with upper, lower, digit, and special char."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <div class="form-group">
                    <label>Confirm Password</label>
                    <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" placeholder="Re-enter password" />
                    <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server"
                        ControlToValidate="txtConfirmPassword"
                        ErrorMessage="Please confirm your password."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                    <asp:CompareValidator ID="cvConfirmPassword" runat="server"
                        ControlToValidate="txtConfirmPassword"
                        ControlToCompare="txtPassword"
                        ErrorMessage="Passwords do not match."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <div class="terms-row">
                    <asp:CheckBox ID="chkAcceptTerms" runat="server" />
                    <span>I confirm that the registration details entered above are accurate.</span>
                </div>

                <asp:Button ID="btnRegister" runat="server" Text="Create Account"
                    CssClass="btn-submit"
                    OnClick="btnRegister_Click"
                    ValidationGroup="RegisterGroup" />
            </div>
        </main>

        <footer class="auth-footer">
            &copy; 2026 MachineHub Authentication Module
        </footer>
    </form>
</body>
</html>
