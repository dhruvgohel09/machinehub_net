<%@ Page Title="Categories" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="machinehub.Categories" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section class="mh-list-section">
        <div class="container">

            <!-- Header + Search -->
            <div class="mh-list-header">
                <div>
                    <h1>Equipment Categories</h1>
                    <p>Browse our comprehensive catalog of heavy machinery. From precision earthmoving to high-reach aerial lifts, find the exact equipment your project demands.</p>
                </div>
                <div class="mh-cat-search">
                    <input type="text" placeholder="Search categories..." />
                </div>
            </div>

            <!-- ============ CATEGORIES GRID ============ -->
            <div class="mh-cat-grid-2">

                <!-- ===== FEATURED: JCB Equipment ===== -->
                <a href="Machines.aspx?cat=jcb" class="mh-cat-large">
                    <img src="Images/jcb.jpg"
                         alt="JCB Backhoe Loader" />
                    <div class="mh-cat-overlay-dark">
                        <span class="mh-cat-tag">FEATURED FLEET</span>
                        <h2>JCB Equipment</h2>
                        <p>Premium telehandlers, backhoes, and specialized JCB machinery for versatile site operations.</p>
                        <span class="mh-cat-count">42 Machines</span>
                    </div>
                </a>

                <!-- ===== Excavators ===== -->
                <a href="Machines.aspx?cat=excavators" class="mh-cat-card-md">
                    <img src="Images/excavator.jpg"
                         alt="Excavators" />
                    <div class="mh-cat-overlay-dark">
                        <h3>Excavators</h3>
                        <p>Mini to Large-Scale</p>
                        <span class="mh-cat-count-sm">128 Available</span>
                    </div>
                </a>

                <!-- ===== Earthmoving ===== -->
                <a href="Machines.aspx?cat=earthmoving" class="mh-cat-card-md">
                    <img src="Images/earthmoving.jpg"
                         alt="Earthmoving" />
                    <div class="mh-cat-overlay-dark">
                        <h3>Earthmoving</h3>
                        <p>Dozers &amp; Graders</p>
                        <span class="mh-cat-count-sm">85 Available</span>
                    </div>
                </a>

                <!-- ===== Aerial Lifts ===== -->
                <div class="mh-cat-card-lg">
                    <img src="Images/aerial.jpg"
                         alt="Aerial Lifts" />
                    <div class="mh-cat-overlay-dark">
                        <span class="mh-cat-tag-orange">HIGH DEMAND</span>
                        <h3>Aerial Lifts</h3>
                        <p>Scissor lifts, boom lifts, and vertical mast lifts for safe high-reach operations.</p>
                        <span class="mh-cat-count-sm">156 units</span>
                        <a href="Machines.aspx?cat=aerial" class="mh-cat-browse">Browse</a>
                    </div>
                </div>

                <!-- ===== Material Handling ===== -->
                <a href="Machines.aspx?cat=material" class="mh-cat-card-md">
                    <img src="Images/forklift.jpg"
                         alt="Material Handling" />
                    <div class="mh-cat-overlay-dark">
                        <h3>Material Handling</h3>
                        <p>Forklifts &amp; Jacks</p>
                        <span class="mh-cat-count-sm">210 Available</span>
                    </div>
                </a>

                <!-- ===== Cranes ===== -->
                <a href="Machines.aspx?cat=cranes" class="mh-cat-card-md">
                    <img src="Images/crane.jpg"
                         alt="Cranes" />
                    <div class="mh-cat-overlay-dark">
                        <h3>Cranes</h3>
                        <p>Tower &amp; Mobile</p>
                        <span class="mh-cat-count-sm">18 Available</span>
                    </div>
                </a>

                <!-- ===== Dump Trucks ===== -->
                <a href="Machines.aspx?cat=trucks" class="mh-cat-card-md">
                    <img src="Images/dumptruck.jpg"
                         alt="Dump Trucks" />
                    <div class="mh-cat-overlay-dark">
                        <h3>Dump Trucks</h3>

                        <p>Articulated &amp; Rigid</p>
                        <span class="mh-cat-count-sm">64 Available</span>
                    </div>
                </a>

            </div>

            <!-- ===== Compaction (Wide) ===== -->
            <a href="Machines.aspx?cat=compaction" class="mh-cat-wide">
                <img src="Images/roller.jpg"
                     alt="Compaction Equipment" />
                <div class="mh-cat-overlay-dark">
                    <h3>Compaction Equipment</h3>
                    <p>Rollers &amp; Tampers</p>
                    <span class="mh-cat-count-sm">48 Available</span>
                </div>
            </a>

        </div>
    </section>

</asp:Content>