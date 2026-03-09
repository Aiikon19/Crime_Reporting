using System;
using System.Linq;
using System.Web.Security;
using ComplaintSystem.Models;

namespace ComplaintSystem
{
    public partial class RegisterComplainant : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                lblMessage.Text = "Please fill in all required fields.";
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    // Check if email or phone already exists
                    var existingUser = context.Users.FirstOrDefault(u => u.Email == txtEmail.Text || u.PhoneNumber == txtPhoneNumber.Text);
                    if (existingUser != null)
                    {
                        lblMessage.Text = "A user with this email or phone number already exists.";
                        return;
                    }

                    // Create new user
                    var newUser = new User
                    {
                        Email = txtEmail.Text,
                        PhoneNumber = txtPhoneNumber.Text,
                        FirstNames = txtFirstNames.Text,
                        Surname = txtSurname.Text,
                        IDNumber = txtIDNumber.Text,
                        Role = "Complainant",
                        PasswordHash = FormsAuthentication.HashPasswordForStoringInConfigFile(txtPassword.Text, "SHA1"),
                    };

                    // Save to database
                    context.Users.Add(newUser);
                    context.SaveChanges();

                    lblMessage.CssClass = "success";
                    lblMessage.Text = "Registration successful! You can now login.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Error during registration: {ex.Message}";

                if (ex.InnerException != null)
                {
                    lblMessage.Text += " | Inner: " + ex.InnerException.Message;
                    if (ex.InnerException.InnerException != null)
                    {
                        lblMessage.Text += " | Inner Inner: " + ex.InnerException.InnerException.Message;
                    }
                }
            }
        }
    }
}
