<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ubook.aspx.cs" Inherits="LibraryManagement.Ubook" %>



<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta name="viewport" content="width=device-width" initial-scale="1" shrink-to-fit="no" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/bootstrap.bundle.min.js"></script>
    <script src="Scripts/bootstrap.min.js"></script>
    <title>User Dashboard</title>
    <link rel="icon" type="image/x-icon" href="images/image1.jpeg" />
    <meta charset="utf-8"/>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css"/>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>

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

         
        body {
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f9f9f9;
        }


        /* Page container */
        .container {
            width: 100%;
            margin: 40px auto;
            background: #fff;
            padding: 30px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            border-radius: 8px;
        }

        h1 {
            color: #333;
            text-align: center;
            font-size: 36px;
            margin-bottom: 30px;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        /* GridView Styling */
        .table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
            font-size: 15px;
        }

        .table th, .table td {
            padding: 12px;
            text-align: left;
            border: 1px solid #ddd;
        }

        .table th {
           background-color: darkslategray;
            color: white;
        }

        .table tr:nth-child(even) {
            background-color: #f9f9f9;
        }

        .table tr:hover {
            background-color: #ddd;
        }

        .table td {
            vertical-align: middle;
        }

        /* Button Styling */
        .btn {
            font-size: 16px;
            padding: 10px 20px;
            margin-top: 10px;
        }

        .btn-primary {
            background-color: #007bff;
            border-color: #007bff;
            color: white;
        }

        .btn-primary:hover {
            background-color: #0056b3;
            border-color: #004085;
        }

        .btn-logout {
            font-size: 18px;
            color: white;
            background-color: #dc3545;
            border-color: #dc3545;
        }

        .btn-logout:hover {
            background-color: #c82333;
            border-color: #bd2130;
        }
       
    </style>
</head>
<body>
    <form id="form" runat="server">
        <nav class="navbar navbar-expand-lg navbar-dark">
            <a class="navbar-brand" href="Home.aspx">Home</a>
            <a class="navbar-brand" href="UBook.aspx">Books</a>
            <a class="navbar-brand" href="UIssue.aspx">Issue/Return</a>
            <div class="ms-auto">
                <asp:Button ID="btnLogout" type="Button" runat="server" CssClass="btn btn-primary" Text="Logout" OnClick="btn_logout" Width="150" />
            </div>
        </nav>

        <div class="container">
            <h1>Book Details</h1>
            <asp:GridView ID="GridViewBooks" runat="server" AutoGenerateColumns="false" CssClass="table" >
                <Columns>
                    <asp:BoundField DataField="book_id" HeaderText="Book Id" ReadOnly="True" />
                    <asp:BoundField DataField="book_name" HeaderText="Name" />
                    <asp:BoundField DataField="isbn_no" HeaderText="ISBN" />
                    <asp:BoundField DataField="book_author" HeaderText="Author" />
                    <asp:BoundField DataField="book_publishedyear" HeaderText="Published Year" />
                    <asp:BoundField DataField="book_copies" HeaderText="Copies" />
                    <asp:BoundField DataField="book_price" HeaderText="Price" />

                    

                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>