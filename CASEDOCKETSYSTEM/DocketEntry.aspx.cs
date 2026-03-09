using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ComplaintSystem.Models;
using System.Data.Entity;

namespace ComplaintSystem
{
    public partial class DocketEntry : System.Web.UI.Page
    {
        private int ComplaintId => Convert.ToInt32(Request.QueryString["complaintId"]);
        private int CaseFileId => Convert.ToInt32(Request.QueryString["caseFileId"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (ComplaintId == 0 || CaseFileId == 0)
                {
                    Response.Redirect("~/ChargeOfficerDashboard.aspx");
                    return;
                }

                LoadCaseInformation();
                InitializeInvestigationGrid();
                InitializeAccusedRepeater();
            }
        }

        private void LoadCaseInformation()
        {
            using (var context = new AppDbContext())
            {
                var caseFile = context.CaseFiles
                    .Include("Complaint")
                    .Include("ChargeOfficer")
                    .FirstOrDefault(cf => cf.Id == CaseFileId && cf.ComplaintId == ComplaintId);

                if (caseFile != null)
                {
                    lblComplaintId.Text = caseFile.ComplaintId.ToString();
                    lblCaseFileId.Text = caseFile.Id.ToString();
                    lblChargeOfficer.Text = $"{caseFile.ChargeOfficer?.FirstNames} {caseFile.ChargeOfficer?.Surname}".Trim();
                    lblCaseInfo.Text = $"Complaint: {caseFile.ComplaintId} - Case File: {caseFile.Id}";
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "error",
                        "alert('Case file not found.');", true);
                    Response.Redirect("~/ChargeOfficerDashboard.aspx");
                }
            }
        }

        private void InitializeInvestigationGrid()
        {
            var emptyEntries = new List<object> { new { }, new { } };
            gvInvestigation.DataSource = emptyEntries;
            gvInvestigation.DataBind();
        }

        private void InitializeAccusedRepeater()
        {
            var accusedList = new List<int> { 1 };
            rptAccused.DataSource = accusedList;
            rptAccused.DataBind();
        }

        protected void btnAddInvestigation_Click(object sender, EventArgs e)
        {
            int currentRows = gvInvestigation.Rows.Count;
            var newEntries = new List<object>();
            for (int i = 0; i <= currentRows; i++)
            {
                newEntries.Add(new { });
            }
            gvInvestigation.DataSource = newEntries;
            gvInvestigation.DataBind();
        }

        protected void btnAddAccused_Click(object sender, EventArgs e)
        {
            int currentCount = 0;
            var accusedList = new List<int>();

            foreach (RepeaterItem item in rptAccused.Items)
            {
                currentCount++;
                accusedList.Add(currentCount);
            }

            accusedList.Add(currentCount + 1);
            rptAccused.DataSource = accusedList;
            rptAccused.DataBind();
        }

        protected void rptAccused_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            // Handle accused item data binding if needed
        }

        protected void btnSaveDocket_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var docket = new Docket
                    {
                        CaseFileId = CaseFileId,
                        ComplaintId = ComplaintId,
                        CreatedDate = DateTime.Now,
                        DeceasedSurname = txtDeceasedSurname.Text,
                        DeceasedChristianNames = txtDeceasedChristianNames.Text,
                        DeceasedTitle = txtDeceasedTitle.Text,
                        DeceasedIdentityNumber = txtDeceasedIdentityNumber.Text,
                        DeceasedDateOfBirth = TryParseDate(txtDeceasedDOB.Text),
                        DeceasedAge = txtDeceasedAge.Text,
                        DeceasedRace = ddlDeceasedRace.SelectedValue,
                        DeceasedGender = ddlDeceasedGender.SelectedValue,
                        DeceasedBuilding = txtDeceasedBuilding.Text,
                        DeceasedStreetName = txtDeceasedStreetName.Text,
                        DeceasedStreetNo = txtDeceasedStreetNo.Text,
                        DeceasedSuburb = txtDeceasedSuburb.Text,
                        DeceasedTown = txtDeceasedTown.Text,
                        DeceasedDateOfDeath = TryParseDate(txtDeceasedDateOfDeath.Text),
                        DeceasedPlaceOfDeath = txtDeceasedPlaceOfDeath.Text,
                        DeceasedMortuary = txtDeceasedMortuary.Text,
                        DeceasedMortuaryRefNo = txtDeceasedMortuaryRefNo.Text,
                        SAPS13RefNo = txtSAPS13RefNo.Text,
                        SAPS43RefNo = txtSAPS43RefNo.Text,
                        ExhibitDateToCourt = TryParseDate(txtExhibitDateToCourt.Text),
                        ExhibitRecord = txtExhibitRecord.Text
                    };

                    SaveInvestigationEntries(context, docket);
                    SaveAccusedPersons(context, docket);

                    context.Dockets.Add(docket);
                    context.SaveChanges();

                    UpdateComplaintStatus(context);

                    ScriptManager.RegisterStartupScript(this, GetType(), "success",
                        $"alert('Docket saved successfully! Docket ID: {docket.Id}');", true);
                    Response.Redirect("~/ChargeOfficerDashboard.aspx");
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Error saving docket: {ex.Message}');", true);
            }
        }

        private DateTime? TryParseDate(string dateString)
        {
            if (string.IsNullOrEmpty(dateString))
                return null;
            return DateTime.TryParse(dateString, out DateTime date) ? date : (DateTime?)null;
        }

        private void SaveInvestigationEntries(AppDbContext context, Docket docket)
        {
            foreach (GridViewRow row in gvInvestigation.Rows)
            {
                var txtDateTime = (TextBox)row.FindControl("txtInvDateTime");
                var txtDetails = (TextBox)row.FindControl("txtInvDetails");
                var txtPlotNo = (TextBox)row.FindControl("txtPlotIncidentNo");

                if (!string.IsNullOrEmpty(txtDetails?.Text))
                {
                    var entry = new InvestigationEntry
                    {
                        EntryDateTime = TryParseDate(txtDateTime?.Text) ?? DateTime.Now,
                        InvestigationDetails = txtDetails.Text,
                        PlotIncidentNo = txtPlotNo?.Text,
                        Docket = docket
                    };
                    context.InvestigationEntries.Add(entry);
                }
            }
        }

        private void SaveAccusedPersons(AppDbContext context, Docket docket)
        {
            int accusedNumber = 1;
            foreach (RepeaterItem item in rptAccused.Items)
            {
                var txtNames = (TextBox)item.FindControl("txtAccusedNames");
                var txtID = (TextBox)item.FindControl("txtAccusedID");
                var txtDOB = (TextBox)item.FindControl("txtAccusedDOB");
                var txtAge = (TextBox)item.FindControl("txtAccusedAge");
                var ddlRace = (DropDownList)item.FindControl("ddlAccusedRace");
                var ddlGender = (DropDownList)item.FindControl("ddlAccusedGender");

                if (!string.IsNullOrEmpty(txtNames?.Text))
                {
                    var accused = new Accused
                    {
                        AccusedNumber = accusedNumber,
                        ChristianNames = txtNames.Text,
                        IdentityNumber = txtID?.Text,
                        DateOfBirth = TryParseDate(txtDOB?.Text),
                        Age = txtAge?.Text,
                        Race = ddlRace?.SelectedValue,
                        Gender = ddlGender?.SelectedValue,
                        Docket = docket
                    };
                    context.Accused.Add(accused);
                    accusedNumber++;
                }
            }
        }

        private void UpdateComplaintStatus(AppDbContext context)
        {
            var complaint = context.Complaints.Find(ComplaintId);
            if (complaint != null)
            {
                complaint.Status = ComplaintStatus.CaseDocket;
                context.SaveChanges();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ChargeOfficerDashboard.aspx");
        }
    }
}