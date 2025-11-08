using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace LibraryManagement
{
    public partial class Admin : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (Session["UserRole"]?.ToString() != "Admin" && Request.Url.AbsolutePath.Contains("Admin"))
            {
                // Redirect unauthorized user to an error page
                Response.Redirect("Adminlogin.aspx");
            }
        }
        protected void btn_issue(object sender,EventArgs e)
        {
            Response.Redirect("ViewIssueReturn.aspx");
        }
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

        protected void btn_audit(object sender, EventArgs e)
        {
            LoadAuditData();
            GridView3.Visible = true;
        }
        // Load payment data into GridView3
        private void LoadAuditData()
        {
            string query = "SELECT * FROM Audit"; // Adjust query based on your Payment table structure
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView3.DataSource = dt;
                    GridView3.DataBind();
                }
            }
        }

    }
}