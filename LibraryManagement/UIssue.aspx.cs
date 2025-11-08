//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Configuration;
//using System.Web.UI.WebControls;

//namespace LibraryManagement
//{
//    public partial class UIssue : System.Web.UI.Page
//    {
//        private string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

//        protected void Page_Load(object sender, EventArgs e)
//        {

//            if (Session["id"] == null)
//            {
//                Response.Redirect("Login.aspx");
//            }
//            if (Session["UserRole"]?.ToString() != "User" && Request.Url.AbsolutePath.Contains("User"))
//            {
//                // Redirect unauthorized user to an error page
//                Response.Redirect("Login.aspx");
//            }
//            if (!IsPostBack)
//            {
//                PopulateUserDropdown();
//                PopulateBookDropdown();

//                GenerateIssueId();
//            }

//        }

//        private void GenerateIssueId()
//        {
//            // Logic to generate the next Issue ID (this is just an example)
//            // It assumes you have a column named IssueId in your database, modify as needed.
//            using (SqlConnection conn = new SqlConnection(connStr))
//            {
//                SqlCommand cmd = new SqlCommand("SELECT MAX(issue_id) FROM IssueReturn", conn);
//                conn.Open();
//                var result = cmd.ExecuteScalar();
//                int nextIssueId = (result == DBNull.Value) ? 1 : Convert.ToInt32(result) + 1;
//                txtIssueId.Text = nextIssueId.ToString();
//            }
//        }
//        private void PopulateUserDropdown()
//        {
//            using (SqlConnection conn = new SqlConnection(connStr))
//            {
//                conn.Open();
//                SqlCommand UserCmd = new SqlCommand("SELECT user_id, user_name FROM Userinfo", conn);
//                SqlDataAdapter adapter = new SqlDataAdapter(UserCmd);
//                DataTable dt = new DataTable();
//                adapter.Fill(dt);

//                ddlUserId.DataSource = dt;
//                ddlUserId.DataTextField = "user_id";
//                ddlUserId.DataValueField = "user_id";
//                ddlUserId.DataBind();
//                ddlUserId.Items.Insert(0, new ListItem("-- Select User --", ""));

//                ddlUserName.DataSource = dt;
//                ddlUserName.DataTextField = "user_name";
//                ddlUserName.DataValueField = "user_name";
//                ddlUserName.DataBind();
//                ddlUserName.Items.Insert(0, new ListItem("-- Select User --", ""));
//            }
//        }

//        private void PopulateBookDropdown()
//        {
//            using (SqlConnection conn = new SqlConnection(connStr))
//            {
//                conn.Open();
//                string query = "SELECT book_name FROM Books";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    SqlDataReader reader = cmd.ExecuteReader();
//                    ddlBookName.DataSource = reader;
//                    ddlBookName.DataTextField = "book_name";
//                    ddlBookName.DataBind();
//                }
//                ddlBookName.Items.Insert(0, new ListItem("-- Select Book --", ""));
//            }
//        }

//        protected void btnSubmit_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                string userId = ddlUserId.SelectedValue;
//                string userName = ddlUserName.SelectedValue;
//                string bookName = ddlBookName.SelectedValue;
//                DateTime issueDate = Convert.ToDateTime(txtIssueDate.Text);

//                if (!string.IsNullOrEmpty(txtReturnDate.Text))
//                {
//                    // If the return date is provided, handle the book return
//                    DateTime returnDate = Convert.ToDateTime(txtReturnDate.Text);
//                    ReturnBook(userId, userName, bookName, returnDate);
//                }
//                else
//                {
//                    // Handle the book issue
//                    IssueBook(userId, userName, bookName, issueDate);
//                }
//            }
//            catch (Exception ex)
//            {
//                lblMessage.Text = "Error: " + ex.Message;
//                lblMessage.ForeColor = System.Drawing.Color.Red;
//                lblMessage.Visible = true;
//            }
//        }

//        protected void IssueBook(string userId, string userName, string bookName, DateTime issueDate)
//        {
//            using (SqlConnection conn = new SqlConnection(connStr))
//            {
//                conn.Open();

//                // Calculate the return date dynamically (15 days from issue date)
//                DateTime returnDate = issueDate.AddDays(15);

//                string query = @"
//                INSERT INTO [dbo].[IssueReturn] (user_id, user_name, book_name, issue_date, return_date, IsReturn)
//                VALUES (@userId, @userName, @bookName, @issueDate, @returnDate, 0)";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@userId", userId);
//                    cmd.Parameters.AddWithValue("@userName", userName);
//                    cmd.Parameters.AddWithValue("@bookName", bookName);
//                    cmd.Parameters.AddWithValue("@issueDate", issueDate);
//                    cmd.Parameters.AddWithValue("@returnDate", returnDate);

//                    int result = cmd.ExecuteNonQuery();

//                    if (result > 0)
//                    {
//                        lblMessage.Text = $"Book issued successfully. The return date is {returnDate.ToShortDateString()}.";
//                        lblMessage.ForeColor = System.Drawing.Color.Green;
//                        lblMessage.Visible = true;
//                        lblMessage.Font.Size = 16;
//                    }
//                    else
//                    {
//                        lblMessage.Text = "Error issuing the book.";
//                        lblMessage.ForeColor = System.Drawing.Color.Red;
//                        lblMessage.Visible = true;
//                        lblMessage.Font.Size = 16;

//                    }
//                }
//            }
//        }

//        protected void ReturnBook(string userId, string userName, string bookName, DateTime returnDate)
//        {
//            using (SqlConnection conn = new SqlConnection(connStr))
//            {
//                conn.Open();

//                string query = @"
//                UPDATE [dbo].[IssueReturn]
//                SET return_date = @returnDate, IsReturn = 1
//                WHERE user_id = @userId AND user_name = @userName AND book_name = @bookName AND IsReturn = 0";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@userId", userId);
//                    cmd.Parameters.AddWithValue("@userName", userName);
//                    cmd.Parameters.AddWithValue("@bookName", bookName);
//                    cmd.Parameters.AddWithValue("@returnDate", returnDate);

//                    int rowsAffected = cmd.ExecuteNonQuery();

//                    if (rowsAffected > 0)
//                    {
//                        lblMessage.Text = "Book returned successfully on {returnDate.ToShortDateString()}.";
//                        lblMessage.ForeColor = System.Drawing.Color.Green;
//                        lblMessage.Visible = true;
//                        lblMessage.Font.Size = 20;
//                        lblMessage.Style.Add("padding", "20px");
//                    }
//                    else
//                    {
//                        lblMessage.Text = "Error returning the book.";
//                        lblMessage.ForeColor = System.Drawing.Color.Red;
//                        lblMessage.Visible = true;
//                        lblMessage.Font.Size = 20;
//                        lblMessage.Style.Add("padding", "20px");
//                    }
//                }
//            }
//        }

//        protected void btn_logout(object sender, EventArgs e)
//        {
//            if (Session["id"] != null)
//            {
//                int audit_id = Convert.ToInt32(Session["audit_id"]);
//                DateTime logout_time = DateTime.Now;

//                // Update the logout time in the Audit table
//                UpdateLogoutTime(audit_id, logout_time);
//            }

//            // Clear session and redirect to Home.aspx or Login.aspx
//            Session.Clear();
//            Session.Abandon();
//            Response.Redirect("Home.aspx");
//        }
//        private void UpdateLogoutTime(int audit_id, DateTime logout_time)
//        {
//            string qry = "UPDATE Audit SET logout_time = @logout_time WHERE audit_id = @audit_id";

//            using (SqlConnection conn = new SqlConnection(connStr))
//            {
//                using (SqlCommand cmd = new SqlCommand(qry, conn))
//                {
//                    cmd.Parameters.AddWithValue("@logout_time", logout_time);
//                    cmd.Parameters.AddWithValue("@audit_id", audit_id);

//                    conn.Open();
//                    cmd.ExecuteNonQuery(); // Execute the update query
//                }
//            }
//        }
//    }
//}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace LibraryManagement
{
    public partial class UIssue : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                PopulateUserDropdown();
                PopulateBookDropdown();
                GenerateIssueId();
            }
        }

        private void GenerateIssueId()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT MAX(issue_id) FROM IssueReturn", conn);
                conn.Open();
                var result = cmd.ExecuteScalar();
                int nextIssueId = (result == DBNull.Value) ? 1 : Convert.ToInt32(result) + 1;
                txtIssueId.Text = nextIssueId.ToString();
            }
        }

        private void PopulateUserDropdown()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand UserCmd = new SqlCommand("SELECT user_id, user_name FROM Userinfo", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(UserCmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                ddlUserId.DataSource = dt;
                ddlUserId.DataTextField = "user_id";
                ddlUserId.DataValueField = "user_id";
                ddlUserId.DataBind();
                ddlUserId.Items.Insert(0, new ListItem("-- Select User --", ""));

                //ddlUserName.DataSource = dt;
                //ddlUserName.DataTextField = "user_name";
                //ddlUserName.DataValueField = "user_name";
                //ddlUserName.DataBind();
                //ddlUserName.Items.Insert(0, new ListItem("-- Select User --", ""));
            }
        }

        private void PopulateBookDropdown()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT book_name FROM Books";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    ddlBookName.DataSource = reader;
                    ddlBookName.DataTextField = "book_name";
                    ddlBookName.DataBind();
                }
                ddlBookName.Items.Insert(0, new ListItem("-- Select Book --", ""));
            }
        }

        // Event handler for when the user selects a UserId
        protected void ddlUserId_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedUserId = ddlUserId.SelectedValue;

            if (!string.IsNullOrEmpty(selectedUserId))
            {
                // Query the database to get the corresponding UserName for the selected UserId
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT user_name FROM Userinfo WHERE user_id = @UserId", conn);
                    cmd.Parameters.AddWithValue("@UserId", selectedUserId);
                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        txtUserName.Text = result.ToString(); // Set the UserName in the text box
                    }
                    else
                    {
                        txtUserName.Text = ""; // Clear the text box if no UserName is found
                    }
                }
            }
            else
            {
                txtUserName.Text = ""; // Clear the UserName if no UserId is selected
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                string userId = ddlUserId.SelectedValue;
                string userName = txtUserName.Text; // Get UserName from the text box
                string bookName = ddlBookName.SelectedValue;
                DateTime issueDate = Convert.ToDateTime(txtIssueDate.Text);

                if (!string.IsNullOrEmpty(txtReturnDate.Text))
                {
                    // If the return date is provided, handle the book return
                    DateTime returnDate = Convert.ToDateTime(txtReturnDate.Text);
                    ReturnBook(userId, userName, bookName, returnDate);
                }
                else
                {
                    // Handle the book issue
                    IssueBook(userId, userName, bookName, issueDate);
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
        }

        protected void IssueBook(string userId, string userName, string bookName, DateTime issueDate)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                DateTime returnDate = issueDate.AddDays(15);

                string query = @"
                INSERT INTO [dbo].[IssueReturn] (user_id, user_name, book_name, issue_date, return_date, IsReturn)
                VALUES (@userId, @userName, @bookName, @issueDate, @returnDate, 0)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@userName", userName);
                    cmd.Parameters.AddWithValue("@bookName", bookName);
                    cmd.Parameters.AddWithValue("@issueDate", issueDate);
                    cmd.Parameters.AddWithValue("@returnDate", returnDate);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        lblMessage.Text = $"Book issued successfully. The return date is {returnDate.ToShortDateString()}.";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Visible = true;
                    }
                    else
                    {
                        lblMessage.Text = "Error issuing the book.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Visible = true;
                    }
                }
            }
        }

        protected void ReturnBook(string userId, string userName, string bookName, DateTime returnDate)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = @"
                UPDATE [dbo].[IssueReturn]
                SET return_date = @returnDate, IsReturn = 1
                WHERE user_id = @userId AND user_name = @userName AND book_name = @bookName AND IsReturn = 0";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@userName", userName);
                    cmd.Parameters.AddWithValue("@bookName", bookName);
                    cmd.Parameters.AddWithValue("@returnDate", returnDate);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        lblMessage.Text = $"Book returned successfully on {returnDate.ToShortDateString()}.";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Visible = true;
                    }
                    else
                    {
                        lblMessage.Text = "Error returning the book.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Visible = true;
                    }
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




