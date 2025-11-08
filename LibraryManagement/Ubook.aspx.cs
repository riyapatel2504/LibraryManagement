

using System;
using System.Web.UI;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace LibraryManagement
{
    public partial class Ubook : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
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

            if (!IsPostBack)
            {
                BindBooksData();
            }
        }

        private void BindBooksData()
        {
            // Your connection string

            

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT book_id, book_name, isbn_no, book_author, book_publishedyear, book_copies, book_price FROM Books";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    GridViewBooks.DataSource = dt;
                    GridViewBooks.DataBind();
                }
                else
                {
                    // Handle case when there are no books
                    // Displaying a message or something else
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

   

