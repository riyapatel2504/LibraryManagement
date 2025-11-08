
using System;
using System.Data.SqlClient;
using System.Configuration;

namespace LibraryManagement
{
    public partial class Addbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                GenerateBookId();
            }
        }

        private void GenerateBookId()
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
                string query = "SELECT ISNULL(MAX(book_id), 0) + 1 AS NewBookId FROM Books";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        int newBookId = (int)cmd.ExecuteScalar();
                        txtid.Text = newBookId.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                txtid.Text = "Error generating ID";
                //lblIdError.Text = $"Error generating Book ID: {ex.Message}";
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            ClearErrorMessages();

            if (!ValidateInputs())
            {
                return; // If validation fails, exit the method
            }

            try
            {
                int bookid = int.Parse(txtid.Text.Trim());
                string bookname = txtbookname.Text.Trim();
                string isbn = txtisbn.Text.Trim();
                string author = txtauthor.Text.Trim();
                int publishedYear = int.Parse(txtpublishedyear.Text.Trim());
                int copies = int.Parse(txtcopies.Text.Trim());
                decimal price = decimal.Parse(txtprice.Text.Trim());

                string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
                string query = "INSERT INTO Books (book_id, book_name, isbn_no, book_author, book_publishedyear, book_copies, book_price) " +
                               "VALUES (@bookid, @bookname, @isbn, @book_author, @publishedYear, @copies, @price)";

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@bookid", bookid);
                    cmd.Parameters.AddWithValue("@bookname", bookname);
                    cmd.Parameters.AddWithValue("@isbn", isbn);
                    cmd.Parameters.AddWithValue("@book_author", author);
                    cmd.Parameters.AddWithValue("@publishedYear", publishedYear);
                    cmd.Parameters.AddWithValue("@copies", copies);
                    cmd.Parameters.AddWithValue("@price", price);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    Response.Redirect("Book.aspx", false);
                }
            }
            catch (Exception ex)
            {
                lblPriceError.Text = $"Error adding the book: {ex.Message}";
            }
        }

        private void ClearErrorMessages()
        {
            //lblIdError.Text = "";
            lblBookNameError.Text = "";
            lblIsbnError.Text = "";
            lblAuthorError.Text = "";
            lblPublishedYearError.Text = "";
            lblCopiesError.Text = "";
            lblPriceError.Text = "";
        }

        private bool ValidateInputs()
        {
            bool isValid = true;

            //if (string.IsNullOrWhiteSpace(txtid.Text) || !int.TryParse(txtid.Text, out _))
            //{
            //    lblIdError.Text = "Book ID must be a valid integer.";
            //    isValid = false;
            //}

            if (string.IsNullOrWhiteSpace(txtbookname.Text))
            {
                lblBookNameError.Text = "Book Name is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtisbn.Text))
            {
                lblIsbnError.Text = "ISBN is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtauthor.Text))
            {
                lblAuthorError.Text = "Author is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtpublishedyear.Text) || !int.TryParse(txtpublishedyear.Text, out _))
            {
                lblPublishedYearError.Text = "Published Year must be a valid integer.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtcopies.Text) || !int.TryParse(txtcopies.Text, out _))
            {
                lblCopiesError.Text = "Copies must be a valid integer.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtprice.Text) || !decimal.TryParse(txtprice.Text, out _))
            {
                lblPriceError.Text = "Price must be a valid decimal number.";
                isValid = false;
            }

            return isValid;
        }

        protected void btn_logout(object sender, EventArgs e)
        {
            Session.RemoveAll();
            Response.Redirect("Adminlogin.aspx");
        }
    }
}

