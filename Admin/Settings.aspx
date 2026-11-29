<%@ Page Title="Administrator Profile" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="false" CodeBehind="Settings.aspx.cs" Inherits="MachineHub.Settings" %>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="profile-content"><div class="page-header"><div><h1>Administrator Profile</h1><p>Manage your account settings and preferences.</p></div></div>
    <div class="profile-layout">
        <section class="panel profile-card"><div class="profile-banner"></div><div class="profile-avatar"><svg class="icon"><use href="../Content/icons.svg#user-circle" /></svg><asp:LinkButton ID="btnAvatarEdit" runat="server" OnClick="Edit_Click" CssClass="avatar-edit" ToolTip="Edit profile"><svg class="icon" style="width:18px;height:18px;color:white;"><use href="../Content/icons.svg#edit" /></svg></asp:LinkButton></div><h2><%: AdminUser.Name %></h2><span class="role-badge">Administrator</span><div class="profile-contact"><p><svg class="icon"><use href="../Content/icons.svg#mail" /></svg><%: AdminUser.Email %></p><p><svg class="icon"><use href="../Content/icons.svg#phone" /></svg><%: AdminUser.Phone %></p><p><svg class="icon"><use href="../Content/icons.svg#pin" /></svg><%: AdminUser.Location %></p></div></section>
        <div class="settings-grid">
            <asp:LinkButton ID="btnEdit" runat="server" OnClick="Edit_Click" CssClass="panel settings-tile"><span class="stat-icon"><svg class="icon"><use href="../Content/icons.svg#user" /></svg></span><span class="tile-arrow">&rarr;</span><h2>Edit Profile</h2><p>Update your personal details.</p></asp:LinkButton>
            <asp:LinkButton ID="btnPassword" runat="server" OnClick="Password_Click" CssClass="panel settings-tile"><span class="stat-icon"><svg class="icon"><use href="../Content/icons.svg#lock" /></svg></span><span class="tile-arrow">&rarr;</span><h2>Change Password</h2><p>Manage your security settings.</p></asp:LinkButton>
            <asp:LinkButton ID="btnHelp" runat="server" OnClick="Help_Click" CssClass="panel settings-tile"><span class="stat-icon"><svg class="icon"><use href="../Content/icons.svg#help" /></svg></span><span class="tile-arrow">&rarr;</span><h2>Help &amp; Support</h2><p>Access admin resources &amp; FAQs.</p></asp:LinkButton>
            <asp:LinkButton ID="btnLogout" runat="server" OnClick="Logout_Click" CssClass="panel settings-tile logout-tile"><span class="stat-icon"><svg class="icon"><use href="../Content/icons.svg#logout" /></svg></span><h2>Logout</h2><p>End your current session.</p></asp:LinkButton>
        </div>
    </div>

    <!-- Edit Profile Section -->
    <asp:Panel ID="pnlProfile" runat="server" Visible="false" CssClass="panel editor">
        <div class="panel-heading" style="padding:0 0 20px 0; border:none; min-height:auto;">
            <h2><svg class="icon" style="margin-right:8px;"><use href="../Content/icons.svg#user" /></svg>Edit Administrator Profile</h2>
        </div>
        <div class="form-grid">
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtName" Text="Full Name *" />
                <asp:TextBox ID="txtName" runat="server" MaxLength="200" placeholder="e.g. Dhruv Gohel" />
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email Address *" />
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="200" placeholder="e.g. admin@machinehub.com" />
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtPhone" Text="Phone Number *" />
                <asp:TextBox ID="txtPhone" runat="server" MaxLength="200" placeholder="e.g. +91 98765 43210" />
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtLocation" Text="Office / HQ Location *" />
                <asp:TextBox ID="txtLocation" runat="server" MaxLength="200" placeholder="e.g. HQ - Ahmedabad / Seattle" />
            </div>
        </div>
        <div class="header-actions" style="margin-top:20px;">
            <asp:Button ID="btnSaveProfile" runat="server" Text="Save Changes" CssClass="button primary" OnClick="SaveProfile_Click" />
            <asp:Button ID="btnCancelProfile" runat="server" Text="Cancel" CssClass="button outline" OnClick="Close_Click" CausesValidation="false" />
        </div>
    </asp:Panel>

    <!-- Change Password Section -->
    <asp:Panel ID="pnlPassword" runat="server" Visible="false" CssClass="panel editor">
        <div class="panel-heading" style="padding:0 0 20px 0; border:none; min-height:auto;">
            <h2><svg class="icon" style="margin-right:8px;"><use href="../Content/icons.svg#lock" /></svg>Change Account Password</h2>
        </div>
        <div class="form-grid">
            <div class="field" style="grid-column: 1 / -1; max-width: 480px;">
                <asp:Label runat="server" AssociatedControlID="txtCurrent" Text="Current Password *" />
                <asp:TextBox ID="txtCurrent" runat="server" TextMode="Password" autocomplete="current-password" placeholder="Enter current password" />
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtNew" Text="New Password *" />
                <asp:TextBox ID="txtNew" runat="server" TextMode="Password" autocomplete="new-password" placeholder="Min 8 characters" />
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtConfirm" Text="Confirm New Password *" />
                <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" autocomplete="new-password" placeholder="Re-type new password" />
            </div>
        </div>
        <p class="muted" style="margin-top:10px;">Password must be at least 8 characters long and match confirmation.</p>
        <div class="header-actions" style="margin-top:20px;">
            <asp:Button ID="btnSavePassword" runat="server" Text="Update Password" CssClass="button primary" OnClick="SavePassword_Click" />
            <asp:Button ID="btnCancelPassword" runat="server" Text="Cancel" CssClass="button outline" OnClick="Close_Click" CausesValidation="false" />
        </div>
    </asp:Panel>

    <!-- Help & Support Section -->
    <asp:Panel ID="pnlHelp" runat="server" Visible="false" CssClass="panel editor">
        <div class="panel-heading" style="padding:0 0 20px 0; border:none; min-height:auto; display:flex; justify-content:space-between; align-items:center;">
            <h2><svg class="icon" style="margin-right:8px;"><use href="../Content/icons.svg#help" /></svg>Help &amp; Support Guide</h2>
            <asp:Button ID="btnCloseHelpTop" runat="server" Text="&times; Close" CssClass="button outline" style="min-height:36px; padding:4px 14px;" OnClick="Close_Click" CausesValidation="false" />
        </div>
        
        <div style="display:grid; grid-template-columns: repeat(auto-fit, minmax(280px, 1fr)); gap:20px; margin-bottom:25px;">
            <div style="background:#fff; border:1px solid var(--line); border-radius:12px; padding:20px;">
                <h3 style="font-size:17px; margin:0 0 10px 0; color:var(--orange); display:flex; align-items:center; gap:8px;">
                    <svg class="icon" style="width:20px; height:20px;"><use href="../Content/icons.svg#tools" /></svg> Equipment &amp; Categories
                </h3>
                <p style="font-size:14px; color:var(--muted); line-height:1.6; margin:0;">
                    Add your equipment categories first, then add machine inventory with daily rental rates. Set machine status to "Available" or "Maintenance" as needed.
                </p>
            </div>
            
            <div style="background:#fff; border:1px solid var(--line); border-radius:12px; padding:20px;">
                <h3 style="font-size:17px; margin:0 0 10px 0; color:#1268da; display:flex; align-items:center; gap:8px;">
                    <svg class="icon" style="width:20px; height:20px;"><use href="../Content/icons.svg#calendar" /></svg> Booking Management
                </h3>
                <p style="font-size:14px; color:var(--muted); line-height:1.6; margin:0;">
                    Review pending customer requests. You can approve or cancel bookings. Approved bookings reserve the equipment automatically and prevent scheduling conflicts.
                </p>
            </div>

            <div style="background:#fff; border:1px solid var(--line); border-radius:12px; padding:20px;">
                <h3 style="font-size:17px; margin:0 0 10px 0; color:#238c30; display:flex; align-items:center; gap:8px;">
                    <svg class="icon" style="width:20px; height:20px;"><use href="../Content/icons.svg#receipt" /></svg> Payments &amp; Rental Records
                </h3>
                <p style="font-size:14px; color:var(--muted); line-height:1.6; margin:0;">
                    Track completed rentals and payments. Record payment receipts when received, and download CSV reports anytime from the Reports section.
                </p>
            </div>
        </div>

        <div style="background:#eff4ff; border-radius:12px; padding:18px 24px; margin-bottom:20px; border-left:4px solid var(--orange);">
            <strong style="color:var(--navy); font-size:15px; display:block; margin-bottom:4px;">Need Technical Support?</strong>
            <p style="margin:0; font-size:14px;">Contact the IT Helpdesk at <a href="mailto:support@machinehub.com" style="color:var(--orange); text-decoration:underline;">support@machinehub.com</a> or call Toll-Free <strong>1800-MACHINE-HUB</strong>.</p>
        </div>

        <div class="header-actions">
            <asp:Button ID="btnCloseHelp" runat="server" Text="Close Guide" CssClass="button outline" OnClick="Close_Click" CausesValidation="false" />
        </div>
    </asp:Panel>
    </div>
</asp:Content>
