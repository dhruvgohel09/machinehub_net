<%@ Page Title="My Bookings" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyBookings.aspx.cs" Inherits="machinehub.MyBookings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section class="mh-list-section">
        <div class="container">

            <!-- Header + Search -->
            <div class="mh-list-header">
                <div>
                    <h1>My Bookings</h1>
                    <p>Manage and track your heavy equipment rentals.</p>
                </div>
                <div class="mh-cat-search">
                    <input type="search" id="bookingSearch" placeholder="Search booking ID or equipment..." aria-label="Search bookings" oninput="filterBookings()" />
                </div>
            </div>

            <!-- ============ USER'S LIVE DB BOOKINGS ============ -->
            <asp:Panel ID="pnlDbBookings" runat="server" Visible="false">
                <div class="mh-bookings-grid" style="margin-bottom: 28px;">
                    <asp:Repeater ID="rptDbBookings" runat="server">
                        <ItemTemplate>
                            <div class="mh-booking-card">
                                <div class="mh-booking-card-top">
                                    <span class='mh-bkg-badge <%# Eval("BadgeClass") %>'><%# Eval("Status") %></span>
                                    <span class="mh-booking-id-sm">#<%# Eval("BookingId") %></span>
                                </div>
                                <div class="mh-booking-card-body">
                                    <div class="mh-booking-item">
                                        <img src='<%# Eval("ImageUrl") %>' alt='<%# Eval("EquipmentName") %>' />
                                        <div>
                                            <h4><%# Eval("EquipmentName") %></h4>
                                            <p><%# Eval("Location") %></p>
                                        </div>
                                    </div>
                                    <div class="mh-booking-row-sm">
                                        <div><small>DURATION</small><strong><%# Eval("Duration") %></strong></div>
                                        <div><small>TOTAL</small><strong>₹<%# Eval("TotalCost") %></strong></div>
                                    </div>
                                    <a href='<%# "BookingDetail.aspx?id=" + Eval("BookingId") %>' class="btn-outline-orange">VIEW DETAILS</a>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </asp:Panel>

            <!-- ============ FEATURED / SAMPLE BOOKINGS ============ -->
            <div class="mh-booking-active">
                <div class="mh-booking-active-top">
                    <span class="mh-status-active">Active</span>
                    <span class="mh-booking-id">ID: #BKG-8892A</span>
                </div>

                <div class="mh-booking-active-body">
                    <img src="Images/jcb.jpg" alt="JCB 3DX Backhoe Loader" />

                    <div class="mh-booking-active-info">
                        <h2>JCB 3DX EcoXcellence</h2>
                        <p class="mh-location">Site Alpha, Mumbai, IN</p>

                        <div class="mh-booking-row">
                            <div><small>DURATION</small><strong>12 Oct – 26 Oct 2026</strong></div>
                            <div><small>TOTAL COST</small><strong>₹45,000</strong></div>
                        </div>

                        <a href="BookingDetail.aspx" class="btn-orange-block">View Details</a>
                    </div>
                </div>
            </div>

            <div class="mh-bookings-grid">

                <!-- Pending -->
                <div class="mh-booking-card">
                    <div class="mh-booking-card-top">
                        <span class="mh-status-pending">Pending</span>
                        <span class="mh-booking-id-sm">#BKG-9011C</span>
                    </div>
                    <div class="mh-booking-card-body">
                        <div class="mh-booking-item">
                            <img src="Images/generator.jpg" alt="Cummins Generator" />
                            <div>
                                <h4>Cummins 500kVA DG Set</h4>
                                <p>Site Beta, Pune</p>
                            </div>
                        </div>
                        <div class="mh-booking-row-sm">
                            <div><small>DURATION</small><strong>01 Nov – 15 Nov 2026</strong></div>
                            <div><small>TOTAL</small><strong>₹35,000</strong></div>
                        </div>
                        <a href="BookingDetail.aspx?id=BKG-9011C" class="btn-outline-orange">REVIEW BOOKING</a>
                    </div>
                </div>

                <!-- Completed 1 -->
                <div class="mh-booking-card">
                    <div class="mh-booking-card-top">
                        <span class="mh-status-completed">Completed</span>
                        <span class="mh-booking-id-sm">#BKG-8421A</span>
                    </div>
                    <div class="mh-booking-card-body">
                        <div class="mh-booking-item">
                            <img src="Images/aerial.jpg" alt="Genie Boom Lift" />
                            <div>
                                <h4>Genie S-85 Boom Lift</h4>
                                <p>Logistics Hub, Chennai</p>
                            </div>
                        </div>
                        <div class="mh-booking-row-sm">
                            <div><small>DURATION</small><strong>05 Aug – 20 Aug 2026</strong></div>
                            <div><small>TOTAL</small><strong>₹55,000</strong></div>
                        </div>
                    </div>
                </div>

                <!-- Completed 2 -->
                <div class="mh-booking-card">
                    <div class="mh-booking-card-top">
                        <span class="mh-status-completed">Completed</span>
                        <span class="mh-booking-id-sm">#BKG-7721B</span>
                    </div>
                    <div class="mh-booking-card-body">
                        <div class="mh-booking-item">
                            <img src="Images/excavator.jpg" alt="Tata Hitachi Excavator" />
                            <div>
                                <h4>Tata Hitachi ZAXIS 210</h4>
                                <p>Industrial Area, Bangalore</p>
                            </div>
                        </div>
                        <div class="mh-booking-row-sm">
                            <div><small>DURATION</small><strong>10 Jul – 25 Jul 2026</strong></div>
                            <div><small>TOTAL</small><strong>₹62,000</strong></div>
                        </div>
                    </div>
                </div>

            </div>

        </div>
    </section>

    <script type="text/javascript">
        function filterBookings() {
            var q = (document.getElementById('bookingSearch').value || '').toLowerCase().trim();
            var cards = document.querySelectorAll('.mh-booking-active, .mh-booking-card');
            cards.forEach(function (card) {
                var text = (card.innerText || card.textContent || '').toLowerCase();
                card.style.display = (!q || text.indexOf(q) !== -1) ? '' : 'none';
            });
        }
    </script>

</asp:Content>
