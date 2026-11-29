<%@ Page Title="Equipment Gallery" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Gallery.aspx.cs" Inherits="machinehub.Gallery" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section class="mh-gal-section">
        <div class="container">

            <!-- Header matching reference Gallery screen -->
            <div class="mh-gal-header">
                <a href="EquipmentDetail.aspx?machine=<%= Server.UrlEncode(MachineId) %>" class="mh-gal-back-btn" title="Back to Equipment Details">
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round">
                        <polyline points="15 18 9 12 15 6"></polyline>
                    </svg>
                </a>
                <div class="mh-gal-title-wrap">
                    <h1>Gallery</h1>
                    <p><%= Brand %> <%= ModelName %> &bull; <span><%= MachineId %></span></p>
                </div>
                <div class="mh-gal-head-actions">
                    <% if (IsAvailable) { %>
                        <a href="SelectDate.aspx?machine=<%= Server.UrlEncode(MachineId) %>" class="mh-gal-next-btn">Next: Select Dates →</a>
                    <% } %>
                </div>
            </div>

            <!-- Uniform Photo Grid -->
            <div class="mh-gal-grid">
                <div class="mh-gal-card" onclick="openLightbox(0)">
                    <div class="mh-gal-img-box">
                        <img src="<%= MachineImage %>" alt="<%= Brand %> <%= ModelName %> - Main View" />
                    </div>
                    <div class="mh-gal-caption">Main Equipment View</div>
                </div>

                <div class="mh-gal-card" onclick="openLightbox(1)">
                    <div class="mh-gal-img-box">
                        <img src="<%= MachineImage %>" alt="<%= Brand %> <%= ModelName %> - Front Angle" />
                    </div>
                    <div class="mh-gal-caption">Front Angle</div>
                </div>

                <div class="mh-gal-card" onclick="openLightbox(2)">
                    <div class="mh-gal-img-box">
                        <img src="<%= MachineImage %>" alt="<%= Brand %> <%= ModelName %> - Side Profile" />
                    </div>
                    <div class="mh-gal-caption">Side Profile</div>
                </div>

                <div class="mh-gal-card" onclick="openLightbox(3)">
                    <div class="mh-gal-img-box">
                        <img src="<%= MachineImage %>" alt="<%= Brand %> <%= ModelName %> - Working Unit" />
                    </div>
                    <div class="mh-gal-caption">Hydraulic &amp; Power Unit</div>
                </div>

                <div class="mh-gal-card" onclick="openLightbox(4)">
                    <div class="mh-gal-img-box">
                        <img src="<%= MachineImage %>" alt="<%= Brand %> <%= ModelName %> - Site Operation" />
                    </div>
                    <div class="mh-gal-caption">On-Site Operation</div>
                </div>

                <div class="mh-gal-card" onclick="openLightbox(5)">
                    <div class="mh-gal-img-box">
                        <img src="<%= MachineImage %>" alt="<%= Brand %> <%= ModelName %> - Ready for Dispatch" />
                    </div>
                    <div class="mh-gal-caption">Ready for Dispatch (<%= MachineLocation %>)</div>
                </div>
            </div>

            <!-- Bottom Navigation Bar -->
            <div class="mh-gal-bottom-bar">
                <a href="EquipmentDetail.aspx?machine=<%= Server.UrlEncode(MachineId) %>" class="mh-eqd-btn-secondary" style="width: auto; margin-top: 0; padding: 12px 24px;">
                    ← Back to Equipment Details
                </a>
                <% if (IsAvailable) { %>
                    <a href="SelectDate.aspx?machine=<%= Server.UrlEncode(MachineId) %>" class="mh-eqd-btn-rent" style="width: auto; padding: 12px 32px;">
                        Next: Book Now &amp; Select Dates →
                    </a>
                <% } %>
            </div>

        </div>
    </section>

    <!-- Lightbox Modal -->
    <div id="galLightbox" class="mh-gal-lightbox" onclick="closeLightbox(event)">
        <button type="button" class="mh-gal-lb-close" onclick="closeLightboxBtn()">&times;</button>
        <div class="mh-gal-lb-inner" onclick="event.stopPropagation()">
            <img id="galLightboxImg" src="<%= MachineImage %>" alt="Equipment Preview" />
            <div id="galLightboxTitle" class="mh-gal-lb-title"><%= Brand %> <%= ModelName %></div>
        </div>
    </div>

    <script>
        var galLabels = [
            "Main Equipment View",
            "Front Angle",
            "Side Profile",
            "Hydraulic & Power Unit",
            "On-Site Operation",
            "Ready for Dispatch"
        ];
        var galSrc = "<%= MachineImage %>";

        function openLightbox(idx) {
            document.getElementById('galLightboxImg').src = galSrc;
            document.getElementById('galLightboxTitle').innerText = "<%= Brand %> <%= ModelName %> — " + galLabels[idx];
            document.getElementById('galLightbox').classList.add('open');
        }
        function closeLightboxBtn() {
            document.getElementById('galLightbox').classList.remove('open');
        }
        function closeLightbox(e) {
            if (e.target.id === 'galLightbox') closeLightboxBtn();
        }
    </script>

</asp:Content>
