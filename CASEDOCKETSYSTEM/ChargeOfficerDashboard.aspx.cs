using System;
using System.Linq;
using System.Web.UI.WebControls;
using ComplaintSystem.Models;
using System.Data.Entity;

namespace ComplaintSystem
{
    public partial class ChargeOfficerDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!User.Identity.IsAuthenticated)
                {
                    Response.Redirect("~/Login.aspx");
                    return;
                }

                string[] userData = User.Identity.Name.Split('|');
                if (userData.Length != 2 || userData[1] != "ChargeOfficer")
                {
                    Response.Redirect("~/Login.aspx");
                    return;
                }

                try
                {
                    lblMessage.Text = "Loading dashboard...";
                    lblMessage.ForeColor = System.Drawing.Color.Orange;
                    lblMessage.Visible = true;
                    BindComplaints();
                    BindCaseFiles();
                    BindDockets();
                    lblMessage.Visible = false;
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error loading dashboard data: {ex.Message}";
                    if (ex.InnerException != null)
                        lblMessage.Text += $" Inner Exception: {ex.InnerException.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                }
            }
        }

        protected void ddlCrimeTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = $"Filtering complaints by: {ddlCrimeTypeFilter.SelectedValue}";
                lblMessage.ForeColor = System.Drawing.Color.Orange;
                lblMessage.Visible = true;
                BindComplaints();
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Error filtering complaints: {ex.Message}";
                if (ex.InnerException != null)
                    lblMessage.Text += $" Inner Exception: {ex.InnerException.Message}";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
        }

        protected void btnViewDockets_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = "Redirecting to Dockets.aspx...";
                lblMessage.ForeColor = System.Drawing.Color.Orange;
                lblMessage.Visible = true;
                Response.Redirect("~/Dockets.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Error redirecting to Dockets: {ex.Message}";
                if (ex.InnerException != null)
                    lblMessage.Text += $" Inner Exception: {ex.InnerException.Message}";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
        }

        private void BindComplaints()
        {
            using (var context = new AppDbContext())
            {
                try
                {
                    string crimeTypeFilter = ddlCrimeTypeFilter.SelectedValue;

                    var complaintsQuery = context.Complaints
                        .Include(c => c.Complainant)
                        .Where(c => c.Status == ComplaintStatus.Submitted || c.Status == ComplaintStatus.InProgress);

                    if (!string.IsNullOrEmpty(crimeTypeFilter))
                        complaintsQuery = complaintsQuery.Where(c => c.CrimeType == crimeTypeFilter);

                    var complaints = complaintsQuery
                        .Select(c => new
                        {
                            c.Id,
                            c.Description,
                            CrimeType = c.CrimeType ?? "Other",
                            AccusedNumber = c.AccusedNumber ?? "Not Specified",
                            c.Status,
                            c.CreatedDate,
                            ComplainantName = c.Complainant != null ? c.Complainant.Username ?? "Unknown" : "Unknown"
                        })
                        .ToList();

                    var validComplaints = complaints
                        .Where(c => c.Id > 0)
                        .OrderByDescending(c => c.CreatedDate.HasValue ? c.CreatedDate.Value : DateTime.MinValue)
                        .ToList();

                    if (complaints.Any(c => c.Id <= 0))
                    {
                        lblMessage.Text = "Warning: Some complaints have invalid IDs (≤ 0).";
                        lblMessage.ForeColor = System.Drawing.Color.Orange;
                        lblMessage.Visible = true;
                    }

                    rptComplaints.DataSource = validComplaints;
                    rptComplaints.DataBind();

                    pnlEmptyComplaints.Visible = !validComplaints.Any();
                    if (!validComplaints.Any())
                    {
                        lblMessage.Text = "No valid complaints found.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Visible = true;
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error binding complaints: {ex.Message}";
                    if (ex.InnerException != null)
                        lblMessage.Text += $" Inner Exception: {ex.InnerException.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                }
            }
        }

        private void BindCaseFiles()
        {
            using (var context = new AppDbContext())
            {
                try
                {
                    string identifier = User.Identity.Name.Split('|')[0];
                    var user = context.Users.FirstOrDefault(u =>
                        (u.Email == identifier || u.PhoneNumber == identifier) && u.Role == "ChargeOfficer");

                    if (user == null)
                    {
                        lblMessage.Text = $"Charge Officer not found for identifier: {identifier}";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Visible = true;
                        pnlEmptyCaseFiles.Visible = true;
                        return;
                    }

                    var caseFiles = context.CaseFiles
                        .Include(cf => cf.Complaint)
                        .Where(cf => cf.ChargeOfficerId == user.Id && cf.Id > 0 && cf.ComplaintId > 0)
                        .Select(cf => new
                        {
                            cf.Id,
                            cf.ComplaintId,
                            cf.Details,
                            cf.CrimeType,
                            cf.ComplaintStatus,
                            cf.CreatedDate,
                            ComplaintDescription = cf.Complaint != null ? cf.Complaint.Description ?? "No Description" : "No Complaint"
                        })
                        .ToList();

                    if (!caseFiles.Any())
                    {
                        lblMessage.Text = $"No case files found for ChargeOfficerId: {user.Id}";
                        lblMessage.ForeColor = System.Drawing.Color.Orange;
                        lblMessage.Visible = true;
                    }

                    var validCaseFiles = caseFiles
                        .OrderByDescending(cf => cf.CreatedDate.HasValue ? cf.CreatedDate.Value : DateTime.MinValue)
                        .ToList();

                    rptCaseFiles.DataSource = validCaseFiles;
                    rptCaseFiles.DataBind();

                    pnlEmptyCaseFiles.Visible = !validCaseFiles.Any();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error binding case files: {ex.Message}";
                    if (ex.InnerException != null)
                        lblMessage.Text += $" Inner Exception: {ex.InnerException.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                    pnlEmptyCaseFiles.Visible = true;
                }
            }
        }

        private void BindDockets()
        {
            using (var context = new AppDbContext())
            {
                try
                {
                    string identifier = User.Identity.Name.Split('|')[0];
                    var user = context.Users.FirstOrDefault(u =>
                        (u.Email == identifier || u.PhoneNumber == identifier) && u.Role == "ChargeOfficer");

                    if (user == null)
                    {
                        lblMessage.Text = $"Charge Officer not found for identifier: {identifier}";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Visible = true;
                        pnlEmptyDockets.Visible = true;
                        return;
                    }

                    var dockets = context.Dockets
                        .Include(d => d.CaseFile)
                        .Include(d => d.InvestigationEntries)
                        .Include(d => d.AccusedPersons)
                        .Include(d => d.EvidenceRecords)
                        .Where(d => context.CaseFiles
                            .Where(cf => cf.ChargeOfficerId == user.Id && cf.Id > 0 && cf.ComplaintId > 0)
                            .Select(cf => cf.Id)
                            .Contains(d.CaseFileId))
                        .Select(d => new
                        {
                            d.Id,
                            d.CaseFileId,
                            d.ComplaintId,
                            d.Details,
                            d.CreatedDate,
                            d.DeceasedSurname,
                            d.DeceasedChristianNames,
                            d.DeceasedIdentityNumber,
                            d.DeceasedDateOfDeath,
                            d.SAPS13RefNo,
                            d.SAPS43RefNo,
                            InvestigationEntryCount = d.InvestigationEntries != null ? d.InvestigationEntries.Count() : 0,
                            AccusedCount = d.AccusedPersons != null ? d.AccusedPersons.Count() : 0,
                            EvidenceRecordCount = d.EvidenceRecords != null ? d.EvidenceRecords.Count() : 0
                        })
                        .ToList();

                    if (!dockets.Any())
                    {
                        lblMessage.Text = $"No dockets found for ChargeOfficerId: {user.Id}";
                        lblMessage.ForeColor = System.Drawing.Color.Orange;
                        lblMessage.Visible = true;
                    }

                    var validDockets = dockets
                        .OrderByDescending(d => d.CreatedDate.HasValue ? d.CreatedDate.Value : DateTime.MinValue)
                        .ToList();

                    rptDockets.DataSource = validDockets;
                    rptDockets.DataBind();

                    pnlEmptyDockets.Visible = !validDockets.Any();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error binding dockets: {ex.Message}";
                    if (ex.InnerException != null)
                        lblMessage.Text += $" Inner Exception: {ex.InnerException.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                    pnlEmptyDockets.Visible = true;
                }
            }
        }

        protected void rptComplaints_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "CreateCaseFile")
            {
                try
                {
                    string commandArg = e.CommandArgument?.ToString();
                    if (string.IsNullOrEmpty(commandArg))
                    {
                        lblMessage.Text = "CommandArgument is null or empty in rptComplaints.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Visible = true;
                        return;
                    }

                    if (!int.TryParse(commandArg, out int complaintId) || complaintId <= 0)
                    {
                        lblMessage.Text = $"Invalid Complaint ID in CommandArgument: '{commandArg}'.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Visible = true;
                        return;
                    }

                    using (var context = new AppDbContext())
                    {
                        var complaint = context.Complaints.Find(complaintId);
                        if (complaint == null)
                        {
                            lblMessage.Text = $"Complaint with ID {complaintId} not found in database.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            lblMessage.Visible = true;
                            return;
                        }
                    }

                    string redirectUrl = $"~/CreateCaseFile.aspx?complaintId={complaintId}";
                    lblMessage.Text = $"Redirecting to: {redirectUrl}";
                    lblMessage.ForeColor = System.Drawing.Color.Orange;
                    lblMessage.Visible = true;
                    Response.Redirect(redirectUrl, false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error redirecting to CreateCaseFile: {ex.Message}";
                    if (ex.InnerException != null)
                        lblMessage.Text += $" Inner Exception: {ex.InnerException.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                }
            }
        }

        protected void rptCaseFiles_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "CreateDocket")
            {
                try
                {
                    string commandArg = e.CommandArgument?.ToString();
                    if (string.IsNullOrEmpty(commandArg))
                    {
                        lblMessage.Text = "CommandArgument is null or empty in rptCaseFiles.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Visible = true;
                        return;
                    }

                    if (!int.TryParse(commandArg, out int caseFileId) || caseFileId <= 0)
                    {
                        lblMessage.Text = $"Invalid Case File ID in CommandArgument: '{commandArg}'.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Visible = true;
                        return;
                    }

                    using (var context = new AppDbContext())
                    {
                        var caseFileRecord = context.CaseFiles
                            .Include(cfr => cfr.Complaint)
                            .FirstOrDefault(cfr => cfr.Id == caseFileId);
                        if (caseFileRecord == null)
                        {
                            lblMessage.Text = $"Case File with ID {caseFileId} not found in database.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            lblMessage.Visible = true;
                            return;
                        }

                        if (caseFileRecord.ComplaintId <= 0)
                        {
                            lblMessage.Text = $"Case File {caseFileId} has invalid ComplaintId: {caseFileRecord.ComplaintId}.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            lblMessage.Visible = true;
                            return;
                        }

                        string redirectUrl = $"~/DocketEntry.aspx?caseFileId={caseFileId}&complaintId={caseFileRecord.ComplaintId}";
                        lblMessage.Text = $"Redirecting to: {redirectUrl}";
                        lblMessage.ForeColor = System.Drawing.Color.Orange;
                        lblMessage.Visible = true;
                        Response.Redirect(redirectUrl, false);
                        Context.ApplicationInstance.CompleteRequest();
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error redirecting to DocketEntry: {ex.Message}";
                    if (ex.InnerException != null)
                        lblMessage.Text += $" Inner Exception: {ex.InnerException.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                }
            }
        }
    }
}