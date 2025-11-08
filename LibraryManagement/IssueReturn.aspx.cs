using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LibraryManagement
{
    public partial class IssueReturn : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                BindIssueReturnData();
            }
        }



        private void BindIssueReturnData()
        {
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                try
                {
                    // SQL query to fetch issue/return details
                    string query = "SELECT * FROM IssueReturn";

                    // Initialize command and adapter
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable IssueReturnTable = new DataTable();

                            // Fill the data table
                            adapter.Fill(IssueReturnTable);


                            // Bind the data to the GridView
                            GridIssueReturn.DataSource = IssueReturnTable;
                            GridIssueReturn.DataBind();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log and display the error
                    Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
                }
            }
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
    }
}
