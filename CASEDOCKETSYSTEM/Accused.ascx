<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Accused.ascx.cs" 
    Inherits="ComplaintSystem.UserControls.AccusedFormControl" %>

<div class="accused-form" style="border: 1px solid #999; padding: 10px; margin: 5px 0;">
    <h4>Accused <%# AccusedNumber %></h4>
    <table class="docket-table">
        <tr>
            <td class="label-cell">Christian names • Voorname</td>
            <td><asp:TextBox ID="txtAccusedNames" runat="server" CssClass="input-field"></asp:TextBox></td>
            <td class="label-cell">Identity number • Identiteitsnommer</td>
            <td><asp:TextBox ID="txtAccusedID" runat="server" CssClass="input-field"></asp:TextBox></td>
        </tr>
        <tr>
            <td class="label-cell">Date of birth • Geboortedatum</td>
            <td><asp:TextBox ID="txtAccusedDOB" runat="server" TextMode="Date" CssClass="input-field"></asp:TextBox></td>
            <td class="label-cell">Age • Ouderdom</td>
            <td><asp:TextBox ID="txtAccusedAge" runat="server" CssClass="input-field"></asp:TextBox></td>
        </tr>
        <!-- Add all other accused fields from the PDF -->
    </table>
</div>