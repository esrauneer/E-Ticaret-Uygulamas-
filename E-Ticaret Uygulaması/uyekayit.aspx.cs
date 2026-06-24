using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;

namespace E_Ticaret_Uygulaması
{
    public partial class uyekayit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            OleDbConnection con = new OleDbConnection("Provider=Microsoft.Ace.oledb.12.0;Data Source="+Server.MapPath("eticaret.accdb"));
            con.Open();
            OleDbCommand kaydet = new OleDbCommand("insert into giris(kullaniciadi,soyadi,email,sifre) values('"+TextBox1 .Text +"', '"+TextBox2.Text+"','"+TextBox3.Text +"','"+TextBox4.Text+"')", con);
            kaydet.ExecuteNonQuery();
            con.Close();
        }
    }
}