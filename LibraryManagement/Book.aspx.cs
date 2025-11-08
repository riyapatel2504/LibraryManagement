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
    public partial class Book : System.Web.UI.Page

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
                BindBooksData();
            }


        }
        protected void btn_addbook(object sender, EventArgs e)
        {
            // Redirect to Addbook.aspx
            //Session.RemoveAll();
            Response.Redirect("Addbook.aspx");
        }
        private void BindBooksData()
        {
           // string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Student\\source\\repos\\Riya\\sem 5 prj\\LibraryManagement\\LibraryManagement\\App_Data\\UserData1.mdf\";Integrated Security=True";

            // Connect to the database
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                try
                {
                    // SQL query to fetch student data
                    string query = "SELECT book_id,book_name, isbn_no, book_author, book_publishedyear, book_copies, book_price FROM Books";

                    // Initialize command and adapter
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable BooksTable = new DataTable();

                            // Fill the data table
                            adapter.Fill(BooksTable);

                            // Bind the data to the GridView
                            GridViewBooks.DataSource = BooksTable;
                            GridViewBooks.DataBind();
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





        protected void GridViewBooks_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewBooks.EditIndex = e.NewEditIndex; // Set the current row in edit mode
            BindBooksData(); // Rebind the GridView to refresh data
        }

        protected void GridViewBooks_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewBooks.EditIndex = -1;
            BindBooksData();
        }


        protected void GridViewBooks_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            // Retrieve the book ID (primary key) of the record being updated
            //int id = Convert.ToInt32(GridViewBooks.DataKeys[e.RowIndex].Value);

            // Get the updated values from the GridView row
            GridViewRow row = GridViewBooks.Rows[e.RowIndex];
            string id = GridViewBooks.DataKeys[e.RowIndex].Value.ToString();
            string bookname = ((TextBox)row.Cells[1].Controls[0]).Text;
            string isbn = ((TextBox)row.Cells[2].Controls[0]).Text;
            string author = ((TextBox)row.Cells[3].Controls[0]).Text;
            string publishedyear = ((TextBox)row.Cells[4].Controls[0]).Text;
            string copies = ((TextBox)row.Cells[5].Controls[0]).Text;
            string price = ((TextBox)row.Cells[6].Controls[0]).Text;

            // Update the record in the database
           // string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Student\\source\\repos\\Riya\\sem 5 prj\\LibraryManagement\\LibraryManagement\\App_Data\\UserData1.mdf\";Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connStr))
            {

                string query = "UPDATE Books SET book_name=@Name, isbn_no=@ISBN, book_author=@Author, book_publishedyear=@PublishedYear, book_copies=@Copies, book_price=@Price WHERE book_id=@Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", bookname);
                    command.Parameters.AddWithValue("@ISBN", isbn);
                    command.Parameters.AddWithValue("@Author", author);
                    command.Parameters.AddWithValue("@PublishedYear", publishedyear);
                    command.Parameters.AddWithValue("@Copies", copies);
                    command.Parameters.AddWithValue("@Price", price);
                    command.Parameters.AddWithValue("@Id", id);

                    connection.Open();
                    command.ExecuteNonQuery();

                }
            }

            // Exit edit mode and rebind data
            GridViewBooks.EditIndex = -1;
            BindBooksData();
        }


        protected void GridViewBooks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRecord")
            {
                string book_id= e.CommandArgument.ToString();

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM Books WHERE book_id = @Id";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id",book_id);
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
                BindBooksData(); // Refresh GridView
            }
        }

        //protected void btn_logout(object sender, EventArgs e)
        //{
        //    Session.RemoveAll();
        //    Response.Redirect("Adminlogin.aspx");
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
