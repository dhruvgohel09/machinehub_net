<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="false"
    CodeBehind="Dashboard.aspx.cs" Inherits="MachineHub.Dashboard" %>
    <asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
        <div class="page-header">
            <div>
                <h1>Welcome, Admin</h1>
                <p>Here's what's happening with your equipment today.</p>
            </div>
            <div class="header-actions"><a class="button outline" href="Equipment.aspx"><svg class="icon">
                        <use href="../Content/icons.svg#tools" />
                    </svg>Manage Equipment</a><a class="button primary" href="Equipment.aspx?add=1">+ ADD EQUIPMENT</a>
            </div>
        </div>
        <div class="stats stats-five">
            <article class="stat"><span class="stat-icon"><svg class="icon">
                        <use href="../Content/icons.svg#tools" />
                    </svg></span>
                <h2>TOTAL EQUIPMENT</h2><strong>
                    <%= EquipmentCount %>
                </strong>
            </article>
            <article class="stat"><span class="stat-icon green"><svg class="icon">
                        <use href="../Content/icons.svg#check-circle" />
                    </svg></span>
                <h2>AVAILABLE</h2><strong>
                    <%= AvailableCount %>
                </strong>
            </article>
            <article class="stat"><span class="stat-icon blue"><svg class="icon">
                        <use href="../Content/icons.svg#users" />
                    </svg></span>
                <h2>TOTAL CUSTOMERS</h2><strong>
                    <%= CustomerCount %>
                </strong>
            </article>
            <article class="stat"><span class="stat-icon orange"><svg class="icon">
                        <use href="../Content/icons.svg#receipt" />
                    </svg></span>
                <h2>ACTIVE BOOKINGS</h2><strong>
                    <%= BookingCount %>
                </strong>
            </article>
            <article class="stat dark"><span class="stat-icon orange-solid">Rs</span>
                <h2>TOTAL REVENUE</h2><strong>
                    <%= Money(Revenue) %>
                </strong>
            </article>
        </div>
        <section class="panel">
            <div class="panel-heading">
                <h2>Recent Booking Requests</h2><a class="text-link" href="Bookings.aspx">VIEW ALL</a>
            </div>
            <div class="table-scroll">
                <table class="data-table paginated" data-page-size="2">
                    <thead>
                        <tr>
                            <th>EQUIPMENT</th>
                            <th>CUSTOMER</th>
                            <th>DATES</th>
                            <th>AMOUNT</th>
                            <th>STATUS</th>
                            <th class="right">ACTIONS</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptBookings" runat="server" OnItemCommand="Booking_Command">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <div class="item-name"><span class="equipment-icon"><svg class="icon">
                                                    <use href="../Content/icons.svg#tools" />
                                                </svg></span><strong>
                                                <%#: Eval("Equipment") %>
                                            </strong></div>
                                    </td>
                                    <td>
                                        <%#: Eval("Customer") %>
                                    </td>
                                    <td>
                                        <%#: Eval("Dates") %>
                                    </td>
                                    <td class="amount">
                                        <%#: Eval("Amount") %>
                                    </td>
                                    <td><span class='badge <%# Badge(Eval("Status")) %>'>
                                            <%#: Eval("Status") %>
                                        </span></td>
                                    <td>
                                        <div class="row-actions">
                                            <asp:LinkButton runat="server" CommandName="Approve"
                                                CommandArgument='<%# Eval("Id") %>' Visible='<%# Eval("CanApprove") %>'
                                                CssClass="action approve" ToolTip="Approve booking">&#10003;
                                            </asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="Cancel"
                                                CommandArgument='<%# Eval("Id") %>' Visible='<%# Eval("CanCancel") %>'
                                                CssClass="action danger" ToolTip="Cancel booking"
                                                OnClientClick="return confirm('Cancel this booking?');">&times;
                                            </asp:LinkButton><a class="text-link"
                                                href='Bookings.aspx?id=<%# Eval("Id") %>'>VIEW</a>
                                        </div>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
            <div class="table-footer" data-pagination></div>
        </section>

        <section class="panel" style="margin-top: 24px;">
            <div class="panel-heading">
                <h2>Recent Customer Activity</h2><a class="text-link" href="Reports.aspx">FULL REPORT</a>
            </div>
            <div class="table-scroll">
                <table class="data-table paginated" data-page-size="5">
                    <thead>
                        <tr>
                            <th>ACTIVITY</th>
                            <th>USER</th>
                            <th>DETAILS</th>
                            <th>STATUS</th>
                            <th class="right">TIME</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptActivity" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><span class="badge"><%#: Eval("ActivityType") %></span></td>
                                    <td>
                                        <strong><%#: Eval("UserName") %></strong>
                                        <div style="font-size:12px;color:#64748B;"><%#: Eval("UserEmail") %></div>
                                    </td>
                                    <td><%#: Eval("Details") %></td>
                                    <td><span class='badge <%# Badge(Eval("Status")) %>'><%#: Eval("Status") %></span></td>
                                    <td class="right"><%#: Eval("TimeText") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
            <div class="table-footer" data-pagination></div>
        </section>
    </asp:Content>