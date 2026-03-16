<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Binding_DDL.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            width: 111px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <table cellpadding="4" cellspacing="4" class="auto-style1">
                <tr>
                    <td class="auto-style2">country</td>
                    <td>
                        <asp:DropDownList ID="CountryDropDownList" runat="server" AutoPostBack="True" OnSelectedIndexChanged="CountryDropDownList_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="CountryDropDownList" Display="Dynamic" ErrorMessage="Country is Requird" ForeColor="Red" SetFocusOnError="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">city</td>
                    <td>
                        <asp:DropDownList ID="CityDropDownList" runat="server">
                        </asp:DropDownList>
                        <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="CityDropDownList" Display="Dynamic" ErrorMessage="City is Requird" ForeColor="Red" SetFocusOnError="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td>
                        <asp:Button ID="SubmitButton" runat="server" OnClick="Button1_Click" Text="Submit" />
                    </td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
