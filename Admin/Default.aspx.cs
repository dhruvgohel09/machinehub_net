using System;
using System.Web.UI;
namespace MachineHub
{
    public partial class DefaultPage : Page
    {
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); Response.Redirect(Request.IsAuthenticated ? "Dashboard.aspx" : "Login.aspx"); }
    }
}
