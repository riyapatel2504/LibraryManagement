using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;

namespace LibraryManagement
{
    public partial class User : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (Session["UserRole"]?.ToString() != "User" && Request.Url.AbsolutePath.Contains("User"))
            {
                // Redirect unauthorized user to an error page
                Response.Redirect("Login.aspx");
            }

        }
        //protected void btn_logout(object sender, EventArgs e)
        //{
        //    Session.RemoveAll();
        //    Response.Redirect("Home.aspx");
        //}

        protected void btn_logout(object sender, EventArgs e)
        {
            if (Session["id"] != null)
            {
                int audit_id = Convert.ToInt32(Session["audit_id"]);
                DateTime logout_time = DateTime.Now;

                // Update the logout time in the Audit table
                UpdateLogoutTime(audit_id, logout_time);
            }

            // Clear session and redirect to Home.aspx or Login.aspx
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Home.aspx");
        }
        private void UpdateLogoutTime(int audit_id, DateTime logout_time)
        {
            string qry = "UPDATE Audit SET logout_time = @logout_time WHERE audit_id = @audit_id";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(qry, conn))
                {
                    cmd.Parameters.AddWithValue("@logout_time", logout_time);
                    cmd.Parameters.AddWithValue("@audit_id", audit_id);

                    conn.Open();
                    cmd.ExecuteNonQuery(); // Execute the update query
                }
            }
        }
    }
}