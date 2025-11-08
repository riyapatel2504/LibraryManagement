using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Configuration;

namespace LibraryManagement
{
    public partial class Login : System.Web.UI.Page
    {
        private int audit_id;
        // private string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Riya Patel\\source\\repos\\sem 5 project\\LibraryManagement\\LibraryManagement\\App_Data\\User.mdf\";Integrated Security=True;";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)

            {
                Session["audit_id"] = null;
            }

        }
        protected void Btn_login(object sender, EventArgs e)
        {
            string username = txt_name.Text;
            DateTime login = DateTime.Now;
            

            audit_id = InsertLoginRecord(username, login);
            Session["audit_id"] = audit_id;

             string con = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        //SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Riya Patel\\source\\repos\\sem 5 prj\\LibraryManagement\\LibraryManagement\\App_Data\\UserData1.mdf\";Integrated Security=True");
        SqlDataAdapter sda = new SqlDataAdapter(" select user_name,user_pass from [User] where user_name='" + txt_name.Text + "' and user_pass='" + txt_pass.Text + "'", con);

            //using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                //string qry = @"select admin_name,admin_pass from Admin where admin_name=@username and admin_pass=@pass UNION select librarian_name,librarian_pass from Librarian where librarian_name=@username and librarian_pass=@pass UNION select user_name,user_pass from User where user_name=@username and user_pass=@pass";

                // SqlDataAdapter sda = new SqlDataAdapter(qry, conn);
                // sda.SelectCommand.Parameters.AddWithValue("@username",uname);
                // sda.SelectCommand.Parameters.AddWithValue("@pass",txt_pass.Text);

                //conn.Open();

                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    //if (usertype.SelectedIndex == 0)
                    //{
                    //    Session["id"] = txt_name.Text;
                      // Response.Redirect("User.aspx");
                    //}
                    //else if (usertype.SelectedIndex == 1)
                    //{
                    //    Session["id"] = txt_name.Text;
                    //    Response.Redirect("Admin.aspx");
                    //}
                    //else if (usertype.SelectedIndex == 2)
                    //{
                    //    Session["id"] = txt_name.Text;
                    //    Response.Redirect("Librarian.aspx");
                    //}
                    Session["id"] = txt_name.Text;
                    Session["IsLoggedIn"] = true;
                    Session["UserRole"] = "User";
                    Response.Redirect("User.aspx");

                }
                else
                {
                    //  Response.Write(@"<style>
                    //p{color:red ;text-align:center;font-size:20px;}
                    //  </style>
                    // <p>Invalid Username or Password.</p>");

                    lblErrorMessage.Visible = true;
                }
            }
        }

        private int InsertLoginRecord(string username, DateTime login)
        {
            string con = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        //string con = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Riya Patel\\source\\repos\\sem 5 prj\\LibraryManagement\\LibraryManagement\\App_Data\\UserData1.mdf\";Integrated Security=True";
        string qry = "insert into Audit(name,login_time) OUTPUT inserted.audit_id values(@username,@login)";

            using (SqlConnection conn = new SqlConnection(con))
            {
                using (SqlCommand cmd = new SqlCommand(qry, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@login", login);
                    

                    conn.Open();
                    int audit_id = (int)cmd.ExecuteScalar();
                    return audit_id;
                }
            }
        }

        protected void Btn_back(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }
    }
}

