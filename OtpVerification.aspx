<%@ Page Title="OTP Verification - MachineHub" Language="C#" AutoEventWireup="true" CodeBehind="OtpVerification.aspx.cs" Inherits="machinehub.Auth.OtpVerification" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>OTP Verification - MachineHub</title>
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
        .otp-card {
            background: #ffffff;
            width: 100%;
            max-width: 440px;
            border-radius: 14px;
            padding: 36px 32px;
            box-shadow: 0 20px 45px rgba(0, 0, 0, 0.35);
            text-align: center;
        }
        .otp-card h1 {
            font-size: 24px;
            font-weight: 700;
            color: #0f172a;
            margin-bottom: 8px;
        }
        .otp-subtitle {
            font-size: 14px;
            color: #64748b;
            line-height: 1.5;
            margin-bottom: 20px;
        }
        .otp-preview {
            background-color: #fffbeb;
            border: 1px dashed #f59e0b;
            border-radius: 10px;
            padding: 12px;
            margin-bottom: 22px;
        }
        .otp-preview-title {
            font-size: 11px;
            font-weight: 700;
            color: #92400e;
            text-transform: uppercase;
            letter-spacing: 0.8px;
        }
        .otp-preview-code {
            font-size: 26px;
            font-weight: 800;
            color: #b45309;
            letter-spacing: 6px;
            font-family: Consolas, monospace;
            margin-top: 4px;
        }
        .otp-label {
            display: block;
            font-size: 12px;
            font-weight: 700;
            color: #334155;
            text-transform: uppercase;
            letter-spacing: 0.6px;
            margin-bottom: 10px;
        }
        .otp-boxes {
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            margin-bottom: 22px;
        }
        .otp-box {
            width: 46px;
            height: 52px;
            text-align: center;
            font-size: 20px;
            font-weight: 700;
            color: #0f172a;
            border: 1.5px solid #cbd5e1;
            border-radius: 8px;
            outline: none;
            transition: border-color 0.2s ease, box-shadow 0.2s ease;
        }
        .otp-box:focus {
            border-color: #f97316;
            box-shadow: 0 0 0 3px rgba(249, 115, 22, 0.15);
        }
        .otp-dash {
            font-size: 18px;
            font-weight: 700;
            color: #94a3b8;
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
        .resend-wrap {
            margin-top: 18px;
            font-size: 13px;
            color: #64748b;
        }
        .resend-link {
            color: #ea580c;
            font-weight: 700;
            text-decoration: none;
            margin-left: 4px;
        }
        .resend-link:hover {
            text-decoration: underline;
        }
        .alert-error {
            background-color: #fef2f2;
            border: 1px solid #fecaca;
            color: #b91c1c;
            padding: 10px 14px;
            border-radius: 8px;
            font-size: 13px;
            margin-bottom: 16px;
            text-align: left;
        }
        .alert-success {
            background-color: #f0fdf4;
            border: 1px solid #bbf7d0;
            color: #15803d;
            padding: 10px 14px;
            border-radius: 8px;
            font-size: 13px;
            margin-bottom: 16px;
            text-align: left;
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
            <div class="otp-card">
                <h1>Verify Your Identity</h1>
                <p class="otp-subtitle">
                    Enter the 6-digit verification code sent to<br />
                    <strong><asp:Label ID="lblTargetEmail" runat="server" Text="user@example.com" /></strong>
                </p>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-error">
                    <asp:Label ID="lblError" runat="server" />
                </asp:Panel>

                <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert-success">
                    <asp:Label ID="lblSuccess" runat="server" />
                </asp:Panel>

                <div class="otp-preview">
                    <div class="otp-preview-title">Generated Verification Code</div>
                    <div class="otp-preview-code">
                        <asp:Label ID="lblGeneratedOtp" runat="server" Text="000000" />
                    </div>
                </div>

                <label class="otp-label">6-Digit OTP Code</label>
                <div class="otp-boxes">
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-box" autofocus />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-box" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-box" />
                    <span class="otp-dash">-</span>
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-box" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-box" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-box" />
                </div>

                <asp:HiddenField ID="hfOtp" runat="server" />

                <asp:Button ID="btnVerify" runat="server" Text="Verify OTP"
                    CssClass="btn-submit"
                    OnClick="btnVerify_Click"
                    OnClientClick="return collectOtpDigits();" />

                <div class="resend-wrap">
                    Didn't get the code?
                    <asp:LinkButton ID="btnResend" runat="server" CssClass="resend-link" OnClick="btnResend_Click">
                        Resend OTP
                    </asp:LinkButton>
                </div>
            </div>
        </main>

        <footer class="auth-footer">
            &copy; 2026 MachineHub Authentication Module
        </footer>
    </form>

    <script type="text/javascript">
        function collectOtpDigits() {
            var boxes = document.querySelectorAll('.otp-box');
            var code = '';
            boxes.forEach(function (box) {
                code += box.value.trim();
            });
            document.getElementById('<%= hfOtp.ClientID %>').value = code;
            return true;
        }

        document.addEventListener('DOMContentLoaded', function () {
            var boxes = document.querySelectorAll('.otp-box');
            boxes.forEach(function (box, index) {
                box.addEventListener('input', function () {
                    this.value = this.value.replace(/[^0-9]/g, '');
                    if (this.value.length === 1 && index < boxes.length - 1) {
                        boxes[index + 1].focus();
                    }
                });

                box.addEventListener('keydown', function (e) {
                    if (e.key === 'Backspace' && this.value === '' && index > 0) {
                        boxes[index - 1].focus();
                    }
                });

                box.addEventListener('paste', function (e) {
                    var pasted = (e.clipboardData || window.clipboardData).getData('text').replace(/[^0-9]/g, '');
                    if (pasted.length === boxes.length) {
                        e.preventDefault();
                        for (var i = 0; i < boxes.length; i++) {
                            boxes[i].value = pasted.charAt(i);
                        }
                        boxes[boxes.length - 1].focus();
                    }
                });
            });
        });
    </script>
</body>
</html>
