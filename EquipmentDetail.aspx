<%@ Page Title="Equipment Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EquipmentDetail.aspx.cs" Inherits="machinehub.EquipmentDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section class="mh-eqd-section">
        <div class="container">

            <!-- Top Back & Breadcrumb -->
            <div class="mh-eqd-topbar">
                <a href="Machines.aspx" class="mh-back-link" style="margin-bottom: 0;">
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                        <line x1="19" y1="12" x2="5" y2="12"></line>
                        <polyline points="12 19 5 12 12 5"></polyline>
                    </svg>
                    Back to Heavy Equipment
                </a>
                <span class="mh-eqd-breadcrumb">Equipment / <%= MachineCategory %> / <strong><%= MachineId %></strong></span>
            </div>

            <!-- Main 2-Column Compact Equipment Detail Layout -->
            <div class="mh-eqd-grid">

                <!-- ============ LEFT COLUMN: COMPACT IMAGE + GALLERY BTN + DETAILS + NEXT CTA ============ -->
                <div class="mh-eqd-left">

                    <div class="mh-eqd-main-card">

                        <!-- Compact Hero Strip: Small Equipment Photo + Title/Price Side-by-Side -->
                        <div class="mh-eqd-hero-row">
                            <div class="mh-eqd-img-wrap">
                                <span class='mh-eqd-status-badge <%= BadgeClass %>'><%= MachineStatus %></span>
                                <img src="<%= MachineImage %>" alt="<%= Brand %> <%= ModelName %>" />
                                <a href="Gallery.aspx?machine=<%= Server.UrlEncode(MachineId) %>" class="mh-eqd-gallery-pill" title="Open Photo Gallery">
                                    <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                                        <rect x="3" y="3" width="18" height="18" rx="2" ry="2"></rect>
                                        <circle cx="8.5" cy="8.5" r="1.5"></circle>
                                        <polyline points="21 15 16 10 5 21"></polyline>
                                    </svg>
                                    Gallery
                                </a>
                            </div>

                            <div class="mh-eqd-hero-info">
                                <div class="mh-eqd-brand-row">
                                    <span class="mh-eqd-brand"><%= Brand %></span>
                                    <span class="mh-eqd-cat-pill"><%= MachineCategory %></span>
                                    <span class="mh-eqd-id-badge-inline"><%= MachineId %></span>
                                </div>
                                <h1><%= ModelName %></h1>
                                <div class="mh-eqd-rating-row">
                                    <span class="mh-eqd-star">★ 4.8</span>
                                    <span class="mh-eqd-rev">(120 Reviews)</span>
                                    <span class="mh-eqd-dot">&bull;</span>
                                    <span><%= MachineLocation %> Depot</span>
                                </div>
                                <div class="mh-eqd-price-tag-inline">
                                    <strong><%= FormattedDailyRate %></strong>
                                    <span>/ day</span>
                                </div>
                            </div>
                        </div>

                        <div class="mh-eqd-body">
                            <!-- SPECIFICATIONS BOX -->
                            <div class="mh-eqd-specs-dashed">
                                <div class="mh-eqd-specs-label">SPECIFICATIONS</div>
                                <div class="mh-eqd-specs-mini-grid">
                                    <div class="mh-eqd-spec-item">
                                        <small>Make / Brand</small>
                                        <strong><%= Brand %></strong>
                                    </div>
                                    <div class="mh-eqd-spec-item">
                                        <small>Model</small>
                                        <strong><%= ModelName %></strong>
                                    </div>
                                    <div class="mh-eqd-spec-item">
                                        <small>Operating Weight</small>
                                        <strong><%= MachineWeight %></strong>
                                    </div>
                                    <div class="mh-eqd-spec-item">
                                        <small>Power / Engine</small>
                                        <strong><%= MachinePower %></strong>
                                    </div>
                                    <div class="mh-eqd-spec-item mh-eqd-spec-full">
                                        <small>Location</small>
                                        <strong>
                                            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="#EF4444" stroke-width="2.2" style="vertical-align:-2px; margin-right:4px;">
                                                <path d="M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z"></path>
                                                <circle cx="12" cy="10" r="3"></circle>
                                            </svg>
                                            <%= MachineLocation %>, India
                                        </strong>
                                    </div>
                                </div>
                            </div>

                            <!-- About Equipment -->
                            <div class="mh-eqd-about-block">
                                <h2>About Equipment</h2>
                                <p class="mh-eqd-desc"><%= EquipmentDescription %></p>
                            </div>

                            <!-- Bottom Action Area ("Next" button to Select Date) -->
                            <div class="mh-eqd-bottom-actions">
                                <% if (IsAvailable) { %>
                                    <a href="SelectDate.aspx?machine=<%= Server.UrlEncode(MachineId) %>" class="mh-eqd-btn-rent">
                                        Next: Select Dates →
                                    </a>
                                <% } else { %>
                                    <button type="button" class="mh-eqd-btn-disabled" disabled="disabled">
                                        Currently <%= MachineStatus %>
                                    </button>
                                <% } %>
                                <a href="Gallery.aspx?machine=<%= Server.UrlEncode(MachineId) %>" class="mh-eqd-btn-gallery-outline">
                                    View Gallery
                                </a>
                            </div>
                        </div>
                    </div>

                </div>

                <!-- ============ RIGHT COLUMN: STICKY QUICK SUMMARY CARD ============ -->
                <div class="mh-eqd-right">
                    <div class="mh-eqd-booking-card">
                        <div class="mh-eqd-rate-head">
                            <span class="mh-eqd-rate-label">RENTAL ESTIMATE</span>
                            <div class="mh-eqd-rate-price">
                                <%= FormattedDailyRate %><small>/day</small>
                            </div>
                            <span class="mh-eqd-gst-note">Excludes estimated delivery &amp; 18% GST</span>
                        </div>

                        <div class="mh-eqd-divider"></div>

                        <div class="mh-eqd-est-list">
                            <div class="mh-eqd-est-row">
                                <span>1 Day Rental</span>
                                <strong><%= Est1Day %></strong>
                            </div>
                            <div class="mh-eqd-est-row">
                                <span>3 Days Rental</span>
                                <strong><%= Est3Days %></strong>
                            </div>
                            <div class="mh-eqd-est-row">
                                <span>7 Days (1 Week)</span>
                                <strong><%= Est7Days %></strong>
                            </div>
                        </div>

                        <div class="mh-eqd-divider"></div>

                        <ul class="mh-eqd-checklist">
                            <li><span>●</span> Pre-dispatch 50-point inspection</li>
                            <li><span>●</span> Direct site delivery from <%= MachineLocation %></li>
                            <li><span>●</span> 24/7 breakdown &amp; support included</li>
                        </ul>

                        <% if (IsAvailable) { %>
                            <a href="SelectDate.aspx?machine=<%= Server.UrlEncode(MachineId) %>" class="mh-eqd-btn-rent">
                                Next: Select Dates →
                            </a>
                        <% } else { %>
                            <a href="Contact.aspx" class="mh-eqd-btn-secondary">
                                Request Availability / Waitlist
                            </a>
                        <% } %>

                        <a href="Machines.aspx" class="mh-eqd-btn-secondary">
                            ← Browse Other Equipment
                        </a>

                        <p class="mh-eqd-foot-note">Step 1 of 4 &bull; Choose dates on the next screen.</p>
                    </div>
                </div>

            </div>

        </div>
    </section>

</asp:Content>
