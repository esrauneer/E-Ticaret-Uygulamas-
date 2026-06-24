using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace E_Ticaret_Uygulaması
{
    public partial class uyegiris : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            OleDbConnection con = new OleDbConnection("Provider=Microsoft.Ace.oledb.12.0;Data Source=" + Server.MapPath("eticaret.accdb"));
            con.Open();
            OleDbDataAdapter giris = new OleDbDataAdapter("select*from giris where kullaniciadi ='" + TextBox1.Text + "'and sifre= '" + TextBox2.Text + "'", con);
            DataTable dt = new DataTable();
            giris.Fill(dt);
            DataRow satir = dt.Rows[0];
            if(satir !=null)
            {
                Response.Write("giris başarılı");
                Response.Redirect("default.aspx");
            }
            con.Close();
        }
    }
}