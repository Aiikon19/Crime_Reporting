<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChargeOfficerDashboard.aspx.cs" Inherits="ComplaintSystem.ChargeOfficerDashboard" %>
<!DOCTYPE html>
<html>
<head>
    <title>Charge Officer Dashboard</title>
    <!-- Retain any existing CSS or script links -->
    <link rel="stylesheet" type="text/css" />
    

    <!-- Add other CSS or JS links as needed -->
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Welcome to Charge Officer Dashboard</h2>
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

            <div>
                Filter by Crime Type: 
                <asp:DropDownList ID="ddlCrimeTypeFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCrimeTypeFilter_SelectedIndexChanged">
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

            <div>
                <h3>Complaints - Awaiting Case Files</h3>
                <asp:Panel ID="pnlEmptyComplaints" runat="server" Visible="false">
                    No complaints found.
                </asp:Panel>
                <asp:Repeater ID="rptComplaints" runat="server" OnItemCommand="rptComplaints_ItemCommand">
                    <ItemTemplate>
                        <div>
                            <p>
                                Complaint ID: <%# Eval("Id") %> - 
                                Complainant: <%# Eval("ComplainantName") %> - 
                                Crime Type: <%# Eval("CrimeType") %>
                            </p>
                            <p>Created: <%# Eval("CreatedDate", "{0:yyyy-MM-dd HH:mm:ss}") %></p>
                            <asp:Button ID="btnCreateCaseFile" runat="server" Text="Create Case File" 
                                        CommandName="CreateCaseFile" CommandArgument='<%# Eval("Id") %>' />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div>
                <h3>Case Files - Ready for Docket Creation</h3>
                <asp:Panel ID="pnlEmptyCaseFiles" runat="server" Visible="false">
                    No case files found.
                </asp:Panel>
                <asp:Repeater ID="rptCaseFiles" runat="server" OnItemCommand="rptCaseFiles_ItemCommand">
                    <ItemTemplate>
                        <div>
                            <p>
                                Case File ID: <%# Eval("Id") %> - 
                                Complaint ID: <%# Eval("ComplaintId") %> - 
                                Crime Type: <%# Eval("CrimeType") %>
                            </p>
                            <p>Created: <%# Eval("CreatedDate", "{0:yyyy-MM-dd HH:mm:ss}") %></p>
                            <asp:Button ID="btnCreateDocket" runat="server" Text="Create Docket" 
                                        CommandName="CreateDocket" CommandArgument='<%# Eval("Id") %>' />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div>
                <h3>Created Dockets</h3>
                <asp:Panel ID="pnlEmptyDockets" runat="server" Visible="false">
                    No dockets found.
                </asp:Panel>
                <asp:Repeater ID="rptDockets" runat="server">
                    <ItemTemplate>
                        <div>
                            <p>
                                Docket ID: <%# Eval("Id") %> - 
                                Complaint ID: <%# Eval("ComplaintId") %> - 
                                Case File ID: <%# Eval("CaseFileId") %>
                            </p>
                            <p>Created: <%# Eval("CreatedDate", "{0:yyyy-MM-dd HH:mm:ss}") %></p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <asp:Button ID="btnViewDockets" runat="server" Text="View All Dockets" OnClick="btnViewDockets_Click" />
        </div>
    </form>
</body>
</html>