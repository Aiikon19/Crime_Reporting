using System;
using System.Linq;
using System.Web.Security;
using System.Web.UI;
using ComplaintSystem.Models;

namespace ComplaintSystem
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblLoginIdentifier.Text = "Email:";

                string roleQuery = Request.QueryString["role"];
                if (!string.IsNullOrEmpty(roleQuery) && roleQuery == "Captain")
                {
                    ViewState["SelectedRole"] = "Captain";
                    divOfficerID.Visible = true;
                    rfvOfficerID.Enabled = true;
                    btnRegister.Visible = false;

                    // Hide the other role buttons for Captain login
                    btnComplainant.Visible = false;
                    btnChargeOfficer.Visible = false;
                }
            }
        }

        protected void btnRole_Click(object sender, EventArgs e)
        {
            var button = (System.Web.UI.WebControls.Button)sender;
            string role = button.CommandArgument;

            // Reset both first
            divOfficerID.Visible = false;
            rfvOfficerID.Enabled = false;
            btnRegister.Visible = false;

            if (role == "ChargeOfficer")
            {
                divOfficerID.Visible = true;
                rfvOfficerID.Enabled = true;
            }
            else if (role == "Complainant")
            {
                btnRegister.Visible = true;
            }

            ViewState["SelectedRole"] = role;
        }

        protected void rblLoginMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblLoginIdentifier.Text = rblLoginMethod.SelectedValue == "Email"
                ? "Email:"
                : "Phone Number:";
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                lblMessage.Text = "Please fill in all required fields.";
                return;
            }

            string loginIdentifier = txtLoginIdentifier.Text.Trim();
            string password = txtPassword.Text.Trim();

            string role = ViewState["SelectedRole"]?.ToString() ?? "Complainant";
            string officerId = txtOfficerID.Text.Trim();

            try
            {
                using (var context = new AppDbContext())
                {
                    User user = null;

                    // Login by email or phone
                    if (rblLoginMethod.SelectedValue == "Email")
                        user = context.Users.FirstOrDefault(u => u.Email == loginIdentifier && u.Role == role);
                    else
                        user = context.Users.FirstOrDefault(u => u.PhoneNumber == loginIdentifier && u.Role == role);

                    if (user == null)
                    {
                        lblMessage.Text = "Invalid login credentials.";
                        return;
                    }

                    // Officer validation
                    if (role == "ChargeOfficer")
                    {
                        if (string.IsNullOrWhiteSpace(officerId))
                        {
                            lblMessage.Text = "Officer ID is required.";
                            return;
                        }
                        if (user.OfficerID != officerId)
                        {
                            lblMessage.Text = "Invalid Officer ID.";
                            return;
                        }
                    }

                    // Password validation
                    if (user.PasswordHash != FormsAuthentication.HashPasswordForStoringInConfigFile(password, "SHA1"))
                    {
                        lblMessage.Text = "Invalid password.";
                        return;
                    }

                    // 🔑 Always store EMAIL in the cookie for consistency
                    string userData = $"{user.Email}|{role}";
                    FormsAuthentication.SetAuthCookie(userData, false);

                    // Redirect per role
                    switch (role)
                    {
                        case "Complainant":
                            Response.Redirect("~/ComplainantDashboard.aspx");
                            break;
                        case "ChargeOfficer":
                            Response.Redirect("~/ChargeOfficerDashboard.aspx");
                            break;
                        case "Captain":
                            Response.Redirect("~/CaptainDashboard.aspx");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Error during login: {ex.Message}";
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/RegisterComplainant.aspx");
        }
    }
}
