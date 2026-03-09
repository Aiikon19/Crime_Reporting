<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ComplaintSystem.Login" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link href="Content/Site.css" rel="stylesheet" type="text/css" />
    <link href="Content/Styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-container horizontal-layout">
            <h2>Login</h2>

            <!-- Role Buttons -->
            <div class="role-buttons">
    <asp:Button ID="btnComplainant" runat="server" Text="Complainant"
        CommandArgument="Complainant" CausesValidation="false"
        CssClass="btn btn-info" OnClick="btnRole_Click" />

    <asp:Button ID="btnChargeOfficer" runat="server" Text="Admin"
        CommandArgument="ChargeOfficer" CausesValidation="false"
        CssClass="btn btn-primary" OnClick="btnRole_Click" />
</div>

</div>

            <!-- Officer ID (only Charge Officer) -->
            <div class="form-group officer-id" id="divOfficerID" runat="server" visible="false">
                <label for="txtOfficerID">Officer ID:</label>
                <asp:TextBox ID="txtOfficerID" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvOfficerID" runat="server" ControlToValidate="txtOfficerID" 
                    ErrorMessage="Officer ID required." CssClass="error" Display="Dynamic" />
            </div>

            <!-- Login Inputs -->
            <div class="form-group horizontal-fields">
                <div class="field">
                    <asp:Label ID="lblLoginIdentifier" runat="server" Text="Email:"></asp:Label>
                    <asp:TextBox ID="txtLoginIdentifier" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvLoginIdentifier" runat="server" ControlToValidate="txtLoginIdentifier" 
                        ErrorMessage="Required." CssClass="error" Display="Dynamic" />
                </div>
                <div class="field">
                    <label for="txtPassword">Password:</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" 
                        ErrorMessage="Required." CssClass="error" Display="Dynamic" />
                </div>
                <div class="form-group">
    <label for="rblLoginMethod">Login with:</label>
    <asp:RadioButtonList ID="rblLoginMethod" runat="server" RepeatDirection="Horizontal"
    AutoPostBack="true" OnSelectedIndexChanged="rblLoginMethod_SelectedIndexChanged">
    <asp:ListItem Value="Email" Selected="True">Email</asp:ListItem>
    <asp:ListItem Value="Phone">Phone Number</asp:ListItem>
</asp:RadioButtonList>
                    

<!-- Required field validator -->
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
    ControlToValidate="txtLoginIdentifier"
    ErrorMessage="Login identifier is required"
    Display="Dynamic"
    ForeColor="Red">
</asp:RequiredFieldValidator>

</div>

            </div>

            <!-- Login / Register Buttons -->
            <div class="form-group action-buttons">
                <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn-primary" OnClick="btnLogin_Click" />
                <asp:Button ID="btnRegister" runat="server" Text="Register as Complainant" CssClass="btn-secondary" 
                    OnClick="btnRegister_Click" Visible="false" />
            </div>

            <!-- Messages -->
            <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
        </div>
    </form>
</body>
</html>
