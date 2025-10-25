using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication4.Emp_Management_System
{
    public partial class Page1 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=. \PRACTICE9;Initial Catalog=pavu;Integrated Security=True");

        private void ShowData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=. \PRACTICE9;Initial Catalog=pavu;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("select * from EMPLOYEE", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "EMPLOYEE");
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=. \PRACTICE9;Initial Catalog=pavu;Integrated Security=True");
            con.Open();
            string query = "insert into EMPLOYEE values('" + TextBox2.Text + "','" + TextBox3.Text + "','"+ DropDownList1.SelectedItem + "','"+ TextBox4.Text +"')";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();
            ShowData();

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=. \PRACTICE9;Initial Catalog=pavu;Integrated Security=True");
            con.Open();
            string query = "update EMPLOYEE set EMPName='" + TextBox2.Text + "',Phone='" + TextBox3.Text + "',Department='" + DropDownList1.SelectedItem + "',Salary='" + TextBox4.Text + "' where EMPID='" + TextBox1.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();
            ShowData();

        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=. \PRACTICE9;Initial Catalog=pavu;Integrated Security=True");
            con.Open();
            string query = "delete from EMPLOYEE where EMPName='" + TextBox2.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();
            ShowData();


        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            ShowData();
        }
    }
}

