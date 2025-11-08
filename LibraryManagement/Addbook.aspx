         

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Addbook.aspx.cs" Inherits="LibraryManagement.Addbook" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css" />
    <title>Add New Book</title>

    <style>
          .navbar{
          width:100%;
          padding:20px 50px;
          background:darkslategray;
          
         }

         .navbar-brand{
             font-size:30px;
             margin-right: 30px;
         }


    </style>
</head>
<body>
    <form id="form" runat="server">
        <!-- Navigation Bar -->
        <nav class="navbar navbar-expand-lg navbar-dark">
            <a class="navbar-brand" href="Home.aspx">Home</a>
            <a class="navbar-brand" href="Book.aspx">Book</a>
            <a class="navbar-brand" href="Userinfo.aspx">User</a>
            <a class="navbar-brand" href="IssueReturn.aspx">Issue/Return</a>
                <div class="ms-auto" >
                <asp:Button ID="btnlogout" type="Button" runat="server" CssClass="btn btn-primary custom-btn-lg" text="Logout" OnClick="btn_logout" Width="150" style="font-size:25px" />
            </div>
        </nav>

        <!-- Add Book Form -->
        <div class="container">
            <h2>Add New Book</h2>
            <div class="form-group">
                <label for="txtid">Book Id</label>
                <asp:TextBox ID="txtid" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="txtbookname">Book Name</label>
                <asp:TextBox ID="txtbookname" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblBookNameError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            <div class="form-group">
                <label for="txtisbn">ISBN</label>
                <asp:TextBox ID="txtisbn" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblIsbnError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            <div class="form-group">
                <label for="txtauthor">Author</label>
                <asp:TextBox ID="txtauthor" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblAuthorError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            <div class="form-group">
                <label for="txtpublishedyear">Publisher Year</label>
                <asp:TextBox ID="txtpublishedyear" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblPublishedYearError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            <div class="form-group">
                <label for="txtcopies">Copies</label>
                <asp:TextBox ID="txtcopies" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblCopiesError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            <div class="form-group">
                <label for="txtprice">Price</label>
                <asp:TextBox ID="txtprice" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblPriceError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            <div>
                <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-success" Text="Add Book" OnClick="btnSubmit_Click" />
            </div>
        </div>
    </form>
</body>
</html>

