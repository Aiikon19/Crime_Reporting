<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChargeOfficerDashboard.aspx.cs" Inherits="ComplaintSystem.ChargeOfficerDashboard" %>
<!DOCTYPE html>
<html>
<head>
    <title>Charge Officer Dashboard</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/Styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container py-5">
            <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-danger w-100 mb-3" Visible="false"></asp:Label>
            <div class="card mb-4">
                <div class="card-header">
                    <h2 class="mb-0">Charge Officer Dashboard</h2>
                </div>
                <div class="card-body">
                    <div class="d-flex align-items-center mb-4">
                        <span class="filter-label">Filter by Crime Type:</span>
                        <asp:DropDownList ID="ddlCrimeTypeFilter" runat="server" AutoPostBack="true" 
                                          OnSelectedIndexChanged="ddlCrimeTypeFilter_SelectedIndexChanged" CssClass="form-select w-auto">
                            <asp:ListItem Text="All Crime Types" Value=""></asp:ListItem>
                            <asp:ListItem Text="Murder" Value="Murder"></asp:ListItem>
                            <asp:ListItem Text="Rape" Value="Rape"></asp:ListItem>
                            <asp:ListItem Text="Assault" Value="Assault"></asp:ListItem>
                            <asp:ListItem Text="Burglary" Value="Burglary"></asp:ListItem>
                            <asp:ListItem Text="Arson" Value="Arson"></asp:ListItem>
                            <asp:ListItem Text="Theft" Value="Theft"></asp:ListItem>
                            <asp:ListItem Text="Other" Value="Other"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            </div>

            <div class="card mb-4">
                <div class="card-header">
                    <h3 class="section-header">Complaints - Awaiting Case Files</h3>
                </div>
                <div class="card-body">
                    <asp:Panel ID="pnlEmptyComplaints" runat="server" Visible="false" CssClass="empty-section">
                        No complaints found.
                    </asp:Panel>
                    <asp:Repeater ID="rptComplaints" runat="server" OnItemCommand="rptComplaints_ItemCommand">
                        <HeaderTemplate>
                            <div class="list-group">
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="list-group-item">
                                <h4 class="mb-2">Accused: <%# string.IsNullOrEmpty(Eval("AccusedNumber") as string) ? "Not Specified" : Eval("AccusedNumber") %></h4>
                                <p class="mb-1">
                                    <strong>ID:</strong> <%# Eval("Id") %> | 
                                    <strong>Complainant:</strong> <%# string.IsNullOrEmpty(Eval("ComplainantName") as string) ? "Unknown" : Eval("ComplainantName") %> | 
                                    <strong>Crime Type:</strong> <span class="crime-type"><%# Eval("CrimeType") %></span>
                                </p>
                                <p class="timestamp mb-2">Created: <%# Eval("CreatedDate") == null ? "Not Set" : ((DateTime)Eval("CreatedDate")).ToString("yyyy-MM-dd HH:mm:ss") %></p>
                                <asp:Button ID="btnCreateCaseFile" runat="server" Text="Create Case File" 
                                            CommandName="CreateCaseFile" CommandArgument='<%# Eval("Id") %>' 
                                            CssClass="btn btn-primary btn-sm action-button float-end" />
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            </div>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <div class="card mb-4">
                <div class="card-header">
                    <h3 class="section-header">Case Files - Ready for Docket Creation</h3>
                </div>
                <div class="card-body">
                    <asp:Panel ID="pnlEmptyCaseFiles" runat="server" Visible="false" CssClass="empty-section">
                        No case files found.
                    </asp:Panel>
                    <asp:Repeater ID="rptCaseFiles" runat="server" OnItemCommand="rptCaseFiles_ItemCommand">
                        <HeaderTemplate>
                            <div class="list-group">
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="list-group-item">
                                <h5 class="mb-1"><%# Eval("Details") %></h5>
                                <p class="mb-1"><strong>Crime Type:</strong> <span class="crime-type"><%# Eval("CrimeType") %></span></p>
                                <p class="mb-1"><strong>Incident Location:</strong> <%# string.IsNullOrEmpty(Eval("IncidentLocation") as string) ? "Not Specified" : Eval("IncidentLocation") %></p>
                                <p class="mb-1"><strong>Station:</strong> <%# string.IsNullOrEmpty(Eval("Station") as string) ? "Not Specified" : Eval("Station") %></p>
                                <p class="mb-1"><strong>Agencies Involved:</strong> <%# string.IsNullOrEmpty(Eval("AgenciesInvolved") as string) ? "None" : Eval("AgenciesInvolved") %></p>
                                <p class="mb-1"><strong>Obstacles:</strong> <%# string.IsNullOrEmpty(Eval("Obstacles") as string) ? "None" : Eval("Obstacles") %></p>
                                <p class="mb-1"><strong>Pending Actions:</strong> <%# string.IsNullOrEmpty(Eval("PendingActions") as string) ? "None" : Eval("PendingActions") %></p>
                                <p class="mb-1"><strong>Complaint Status:</strong> <%# Eval("ComplaintStatus") %></p>
                                <p class="mb-1"><strong>Witness Count:</strong> <%# Eval("WitnessCount") %></p>
                                <p class="mb-1 timestamp"><strong>Created:</strong> <%# Eval("CreatedDate") == null ? "Not Set" : ((DateTime)Eval("CreatedDate")).ToString("yyyy-MM-dd HH:mm:ss") %></p>
                                <asp:Button ID="btnCreateDocket" runat="server" Text="Create Docket" 
                                            CommandName="CreateDocket" CommandArgument='<%# Eval("Id") %>' 
                                            CssClass="btn btn-primary btn-sm action-button float-end" />
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            </div>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <div class="card mb-4">
                <div class="card-header">
                    <h3 class="section-header">Created Dockets</h3>
                </div>
                <div class="card-body">
                    <asp:Panel ID="pnlEmptyDockets" runat="server" Visible="false" CssClass="empty-section">
                        No dockets found.
                    </asp:Panel>
                    <asp:Repeater ID="rptDockets" runat="server">
                        <HeaderTemplate>
                            <div class="list-group">
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="list-group-item">
                                <p class="mb-1">
                                    <strong>Docket ID:</strong> <%# Eval("Id") %> | 
                                    <strong>Case File ID:</strong> <%# Eval("CaseFileId") %> | 
                                    <strong>Complaint ID:</strong> <%# Eval("ComplaintId") %>
                                </p>
                                <p class="mb-1"><strong>Details:</strong> <%# string.IsNullOrEmpty(Eval("Details") as string) ? "Not Specified" : Eval("Details") %></p>
                                <p class="mb-1"><strong>Deceased Surname:</strong> <%# string.IsNullOrEmpty(Eval("DeceasedSurname") as string) ? "Not Specified" : Eval("DeceasedSurname") %></p>
                                <p class="mb-1"><strong>Deceased Christian Names:</strong> <%# string.IsNullOrEmpty(Eval("DeceasedChristianNames") as string) ? "Not Specified" : Eval("DeceasedChristianNames") %></p>
                                <p class="mb-1"><strong>Deceased Identity Number:</strong> <%# string.IsNullOrEmpty(Eval("DeceasedIdentityNumber") as string) ? "Not Specified" : Eval("DeceasedIdentityNumber") %></p>
                                <p class="mb-1"><strong>Deceased Date of Death:</strong> <%# Eval("DeceasedDateOfDeath") == null ? "Not Set" : ((DateTime)Eval("DeceasedDateOfDeath")).ToString("yyyy-MM-dd") %></p>
                                <p class="mb-1"><strong>SAPS13 Ref No:</strong> <%# string.IsNullOrEmpty(Eval("SAPS13RefNo") as string) ? "Not Specified" : Eval("SAPS13RefNo") %></p>
                                <p class="mb-1"><strong>SAPS43 Ref No:</strong> <%# string.IsNullOrEmpty(Eval("SAPS43RefNo") as string) ? "Not Specified" : Eval("SAPS43RefNo") %></p>
                                <p class="mb-1"><strong>Investigation Entries:</strong> <%# Eval("InvestigationEntryCount") %></p>
                                <p class="mb-1"><strong>Accused Persons:</strong> <%# Eval("AccusedCount") %></p>
                                <p class="mb-1"><strong>Evidence Records:</strong> <%# Eval("EvidenceRecordCount") %></p>
                                <p class="timestamp mb-2"><strong>Created:</strong> <%# Eval("CreatedDate") == null ? "Not Set" : ((DateTime)Eval("CreatedDate")).ToString("yyyy-MM-dd HH:mm:ss") %></p>
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            </div>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <asp:Button ID="btnViewDockets" runat="server" Text="View All Dockets" 
                        OnClick="btnViewDockets_Click" CssClass="btn btn-secondary" />
        </div>
    </form>
</body>
</html>