<%@ Page Title="Login - MachineHub" Language="C#" AutoEventWireup="true" CodeBehind="UserLogin.aspx.cs" Inherits="machinehub.Auth.UserLogin" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Login - MachineHub</title>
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
            max-width: 420px;
            border-radius: 14px;
            padding: 36px 32px;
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
            margin-bottom: 24px;
        }
        .form-group {
            margin-bottom: 18px;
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
        .input-box {
            position: relative;
        }
        .input-box input[type="email"],
        .input-box input[type="password"],
        .input-box input[type="text"] {
            width: 100%;
            padding: 11px 14px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font-size: 14px;
            color: #0f172a;
            outline: none;
            transition: border-color 0.2s ease, box-shadow 0.2s ease;
        }
        .input-box input:focus {
            border-color: #f97316;
            box-shadow: 0 0 0 3px rgba(249, 115, 22, 0.15);
        }
        .toggle-btn {
            position: absolute;
            right: 12px;
            top: 50%;
            transform: translateY(-50%);
            background: none;
            border: none;
            color: #64748b;
            font-size: 12px;
            font-weight: 600;
            cursor: pointer;
        }
        .validator-msg {
            display: block;
            color: #dc2626;
            font-size: 12px;
            margin-top: 4px;
        }
        .remember-row {
            display: flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 20px;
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
                <h1>Welcome Back</h1>
                <p class="auth-subtitle">Sign in with your MachineHub account credentials.</p>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-error">
                    <asp:Label ID="lblError" runat="server" />
                </asp:Panel>

                <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert-success">
                    <asp:Label ID="lblSuccess" runat="server" />
                </asp:Panel>

                <div class="form-group">
                    <label for="txtEmail">Email Address</label>
                    <div class="input-box">
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" placeholder="user@example.com" />
                    </div>
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
                        ControlToValidate="txtEmail"
                        ErrorMessage="Email address is required."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="LoginGroup" />
                    <asp:RegularExpressionValidator ID="revEmail" runat="server"
                        ControlToValidate="txtEmail"
                        ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
                        ErrorMessage="Enter a valid email address."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="LoginGroup" />
                </div>

                <div class="form-group">
                    <label for="txtPassword">Password</label>
                    <div class="input-box">
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" placeholder="Enter your password" />
                        <button type="button" class="toggle-btn" onclick="toggleLoginPassword(this)">Show</button>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server"
                        ControlToValidate="txtPassword"
                        ErrorMessage="Password is required."
                        CssClass="validator-msg"
                        Display="Dynamic"
                        ValidationGroup="LoginGroup" />
                </div>

                <div class="remember-row">
                    <asp:CheckBox ID="chkRememberMe" runat="server" />
                    <label for="chkRememberMe" style="margin:0; text-transform:none; font-weight:500;">Keep me signed in</label>
                </div>

                <asp:Button ID="btnLogin" runat="server" Text="Login"
                    CssClass="btn-submit"
                    OnClick="btnLogin_Click"
                    ValidationGroup="LoginGroup" />
            </div>
        </main>

        <footer class="auth-footer">
            &copy; 2026 MachineHub Authentication Module
        </footer>
    </form>

    <script type="text/javascript">
        function toggleLoginPassword(btn) {
            var input = document.getElementById('<%= txtPassword.ClientID %>');
            if (input.type === 'password') {
                input.type = 'text';
                btn.textContent = 'Hide';
            } else {
                input.type = 'password';
                btn.textContent = 'Show';
            }
        }
    </script>
</body>
</html>
