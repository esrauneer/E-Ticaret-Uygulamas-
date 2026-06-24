<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="uyekayit.aspx.cs" Inherits="E_Ticaret_Uygulaması.uyekayit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<table style="width: 100%;">
        <tr>
            <td colspan="3">ÜYE KAYIT BİLGİLERİ </td>
            
        </tr>
        <tr>
            <td>Kullanıcı Adı:</td>
            <td>
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox> </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>Soyadı:</td>
            <td>
                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox> </td>
            <td>&nbsp;</td>
        </tr>
    <tr>
    <td>Email:</td>
    <td>
        <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox> </td>
    <td>&nbsp;</td>
</tr>
    <tr>
    <td>Şifre:</td>
    <td>
        <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox> </td>
    <td>&nbsp;</td>
</tr>
    <tr>
    <td>Şifre Doğrula:</td>
    <td>
        <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox> </td>
    <td>&nbsp;</td>
</tr>
    <tr>
    <td>&nbsp;</td>
    <td><asp:Button ID="Button1" runat="server" Text="Kaydet" OnClick="Button1_Click" /></td>
    <td>&nbsp;</td>
</tr>
    <tr>
    <td>&nbsp;</td>
    <td>&nbsp;</td>
    <td>&nbsp;</td>
</tr>
    </table>



</asp:Content>

