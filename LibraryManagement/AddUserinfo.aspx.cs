using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Runtime.InteropServices.ComTypes;

namespace LibraryManagement
{
    public partial class AddUserinfo : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if the session has a valid user, otherwise redirect to login page
            if (Session["id"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            // Set the User ID on page load
            if (!IsPostBack)
            {
                LoadNextUserID();                
            }
        }

        

        private void LoadNextUserID()
        {


            using (SqlConnection connection = new SqlConnection(connStr))
            {
                connection.Open();
                string query = "SELECT ISNULL(MAX(user_id), 0) + 1 FROM Userinfo";
                SqlCommand command = new SqlCommand(query, connection);
                int nextID = Convert.ToInt32(command.ExecuteScalar());

                txtuid.Text = nextID.ToString();  // Display the next ID (optional)

            }
        }

        protected void btnaddUser_click(object sender, EventArgs e)
        {
            Session.RemoveAll();
            Response.Redirect("Userinfo.aspx");
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            // Trim the input values to remove any extra spaces
            string username = txtusername.Text.Trim();
            string userpass = txtuserpass.Text.Trim();
            string firstname = txtfirstname.Text.Trim();
            string lastname = txtlastname.Text.Trim();
            string email = txtuseremail.Text.Trim();

            bool isValid = true;

            if (string.IsNullOrWhiteSpace(username))
            {
                lblUsernameError.Text = "User Name is required.";
                isValid = false;
            }
            //// Validate each field to check if it is empty
            //if (string.IsNullOrEmpty(username))
            //{
            //    lblUsernameError.Text = "Username cannot be empty.";
            //    return;
            //}
            //else
            //{
            //    lblUsernameError.Text = ""; // Clear the error if the field is valid
            //}

            if (string.IsNullOrEmpty(userpass))
            {
                lblUserpassError.Text = "Password cannot be empty.";
                return;
            }
            else
            {
                lblUserpassError.Text = ""; // Clear the error if the field is valid
            }

            if (string.IsNullOrEmpty(firstname))
            {
                lblFirstnameError.Text = "First name cannot be empty.";
                return;
            }
            else
            {
                lblFirstnameError.Text = ""; // Clear the error if the field is valid
            }

            if (string.IsNullOrEmpty(lastname))
            {
                lblLastnameError.Text = "Last name cannot be empty.";
                return;
            }
            else
            {
                lblLastnameError.Text = ""; // Clear the error if the field is valid
            }

            if (string.IsNullOrEmpty(email))
            {
                lblEmailError.Text = "Email cannot be empty.";
                return;
            }
            else
            {
                lblEmailError.Text = ""; // Clear the error if the field is valid
            }

            // If all fields are valid, continue with the database insertion
            int uid = int.Parse(txtuid.Text.Trim()); // Get user ID (assuming it's prefilled)

            string query = "INSERT INTO Userinfo (user_id, user_name, user_pass, first_name, last_name, user_email) " +
                           "VALUES (@uid, @username, @userpass, @firstname, @lastname, @useremail)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", uid);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@userpass", userpass);
                        cmd.Parameters.AddWithValue("@firstname", firstname);
                        cmd.Parameters.AddWithValue("@lastname", lastname);
                        cmd.Parameters.AddWithValue("@useremail", email);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        // Success message and redirect
                        Response.Write("<script>alert('User added successfully!');</script>");
                        Response.Redirect("Userinfo.aspx");
                    }
                }
            }
            catch (Exception ex)
            {
                // Display any errors that occur during database operation
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }


        protected void btn_logout(object sender, EventArgs e)
        {
            Session.RemoveAll();
            Response.Redirect("Adminlogin.aspx");
        }
    }

}



