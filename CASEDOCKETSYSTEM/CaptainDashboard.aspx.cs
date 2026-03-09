using System;
using System.Linq;
using System.Web.UI.WebControls;
using ComplaintSystem.Models;

namespace ComplaintSystem
{
    public partial class CaptainDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            string[] userData = User.Identity.Name.Split('|');
            if (userData.Length != 2 || userData[1] != "Captain")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                try
                {
                    BindCaseFiles();
                    BindDockets();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error loading data: {ex.Message}";
                }
            }
        }

        private void BindCaseFiles()
        {
            using (var context = new AppDbContext())
            {
                var caseFiles = context.CaseFiles.ToList();
                gvCaseFiles.DataSource = caseFiles;
                gvCaseFiles.DataBind();
            }
        }

        private void BindDockets()
        {
            using (var context = new AppDbContext())
            {
                var dockets = context.Dockets.ToList();
                gvDockets.DataSource = dockets;
                gvDockets.DataBind();
            }
        }

        protected void gvCaseFiles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Approve")
                {
                    int rowIndex = Convert.ToInt32(e.CommandArgument);
                    CheckBox chk = (CheckBox)gvCaseFiles.Rows[rowIndex].FindControl("chkDocketEligible");
                    int caseFileId = (int)gvCaseFiles.DataKeys[rowIndex].Value;

                    using (var context = new AppDbContext())
                    {
                        var caseFile = context.CaseFiles.Find(caseFileId);
                        if (caseFile != null)
                        {
                            caseFile.DocketEligible = chk.Checked;
                            context.SaveChanges();
                            lblMessage.Text = "Approval saved.";
                            BindCaseFiles();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Error approving case file: {ex.Message}";
            }
        }
    }
}