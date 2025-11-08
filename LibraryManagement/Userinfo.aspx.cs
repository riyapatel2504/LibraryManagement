using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace LibraryManagement
{
    public partial class Userinfo : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        //public object GridViewUserinfo { get; private set; }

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
                BindUserinfoData();
            }
        }

        protected void btn_addUser(object sender, EventArgs e)
        {
            // Redirect to Addbook.aspx
            //Session.RemoveAll();
            Response.Redirect("AddUserinfo.aspx");
        }
        private void BindUserinfoData()
        {
            //string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Student\\source\\repos\\Riya\\sem 5 prj\\LibraryManagement\\LibraryManagement\\App_Data\\UserData1.mdf\";Integrated Security=True";

            // Connect to the database
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                try
                {
                    // SQL query to fetch student data
                    string query = "SELECT user_id,user_name, user_pass,first_name, last_name, user_email FROM Userinfo";

                    // Initialize command and adapter
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable UserinfoTable = new DataTable();

                            // Fill the data table
                            adapter.Fill(UserinfoTable);

                            // Bind the data to the GridView
                            GridViewUserinfo.DataSource = UserinfoTable;
                            GridViewUserinfo.DataBind();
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


        protected void GridViewUserinfo_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewUserinfo.EditIndex = e.NewEditIndex; // Set the current row in edit mode
            BindUserinfoData(); // Rebind the GridView to refresh data
        }

        protected void GridViewUserinfo_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewUserinfo.EditIndex = -1;
            BindUserinfoData();
        }


        protected void GridViewUserinfo_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            // Retrieve the book ID (primary key) of the record being updated
            //int id = Convert.ToInt32(GridViewBooks.DataKeys[e.RowIndex].Value);

            // Get the updated values from the GridView row
            GridViewRow row = GridViewUserinfo.Rows[e.RowIndex];
            string User_id = GridViewUserinfo.DataKeys[e.RowIndex].Value.ToString();
            string User_name = ((TextBox)row.Cells[1].Controls[0]).Text;
            string User_pass = ((TextBox)row.Cells[2].Controls[0]).Text;
            string First_name = ((TextBox)row.Cells[3].Controls[0]).Text;
            string Last_name = ((TextBox)row.Cells[4].Controls[0]).Text;
            string User_email = ((TextBox)row.Cells[5].Controls[0]).Text;
         

            // Update the record in the database
            // string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Student\\source\\repos\\Riya\\sem 5 prj\\LibraryManagement\\LibraryManagement\\App_Data\\UserData1.mdf\";Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connStr))
            {

                string query = "UPDATE Userinfo SET user_name=@UserName, user_pass=@UserPass, first_name=@FirstName, last_name=@LastName, user_email=@UserEmail WHERE user_id=@UserId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserName", User_name);
                    command.Parameters.AddWithValue("@UserPass", User_pass);
                    command.Parameters.AddWithValue("@FirstName", First_name);
                    command.Parameters.AddWithValue("@LastName", Last_name);
                    command.Parameters.AddWithValue("@UserEmail", User_email);
                    command.Parameters.AddWithValue("@UserId", User_id);

                    connection.Open();
                    command.ExecuteNonQuery();

                }
            }

            // Exit edit mode and rebind data
            GridViewUserinfo.EditIndex = -1;
            BindUserinfoData();
        }


        protected void GridViewUserinfo_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRecord")
            {
                string user_id = e.CommandArgument.ToString();

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM Userinfo WHERE user_id = @UserId";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", user_id);
                        try
                        {
                            cmd.ExecuteNonQuery();
                        }
                        catch (SqlException ex)
                        {
                            error_msg.Text = "Error: " + ex.Message; // Handle foreign key constraint errors
                            return;
                        }
                    }
                }
                BindUserinfoData(); // Refresh GridView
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