using System;
using System.Web.UI;
namespace MachineHub
{
    public partial class DefaultPage : Page
    {
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); bool isAdm = Request.IsAuthenticated && User.Identity.Name == "machinehub-admin"; Response.Redirect(ResolveUrl(isAdm ? "~/Admin/Dashboard.aspx" : "~/Admin/Login.aspx")); }
    }
}
