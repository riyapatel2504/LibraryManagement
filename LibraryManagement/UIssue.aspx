<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UIssue.aspx.cs" Inherits="LibraryManagement.UIssue" %>

<!DOCTYPE html>

<html lang="en">
<head>
    <meta name="viewport" content="width=device-width" initial-scale="1" shrink-to-fit="no" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/bootstrap.bundle.min.js"></script>
    <script src="Scripts/bootstrap.min.js"></script>
    <title>LibraryManagement</title>
    <link rel="icon" type="image/x-icon" href="images/image1.jpeg" />
     <meta name="viewport" content="width=device-width" initial-scale="1" shrink-to-fit="no" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/bootstrap.bundle.min.js"></script>
    <script src="Scripts/bootstrap.min.js"></script>
    <meta charset="utf-8"/>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css"/>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>

    <style>
        .navbar {
            width: 100%;
            padding: 20px 50px;
            background: darkslategray;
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

        .container {
            width: 100%;
            margin: 40px auto;
            background: #fff;
            padding: 30px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            border-radius: 8px;
        }

        h1 {
            text-align: center;
            color: #333;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        th, td {
            padding: 12px;
            text-align: left;
            border: 1px solid #ddd;
        }

        th {
            background-color:darkslategray;
            color: white;
        }

        tr:nth-child(even) {
            background-color: #f2f2f2;
        }

        tr:hover {
            background-color: #ddd;
        }

        .no-data {
            text-align: center;
            padding: 20px;
            color: #666;
            font-size: 18px;
        }
         .add-data {
            margin: 20px 0;
        }

        .btn {
            font-size: 18px;
        }
         
        .form-group {
        margin-bottom: 20px;

        }

        .form-control {
        width: 100%;
        height: 40px;
        padding: 8px 12px;
        font-size: 15px;
        color: #495057;
        background-color: #ffffff;
        border: 1px solid #ced4da;
        border-radius: 5px;
        transition: border-color 0.15s ease-in-out, box-shadow 0.15s ease-in-out;
        }

        .form-control:focus {
                border-color: #80bdff;
                outline: 0;
                box-shadow: 0 0 5px rgba(0, 123, 255, 0.25);
         }
        
        .view-data{
            margin-bottom: 20px;
        }
        .
        
        
    </style>
    </head>
   <body>

    <form id="form1" runat="server">

              <nav class="navbar navbar-expand-lg navbar-dark">
            <a class="navbar-brand" href="Home.aspx">Home</a>
            <a class="navbar-brand" href="Ubook.aspx">Books</a>
            <a class="navbar-brand" href="UIssue.aspx">Issue/Return</a>
         


          <div class="ms-auto" >
              <asp:Button ID="btnlogout" type="Button" runat="server" CssClass="btn btn-primary custom-btn-lg" text="Logout" OnClick="btn_logout" Width="150" style="font-size:25px" />
          </div>
      </nav>
        <div class="container">
            <h1  style="color:black; text-align:center; font-size:50px"> Issue/Return Book</h1>


            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Visible="false" Font-Size="X-Large" ></asp:Label>

             <div class="form-group">
                <label for="issueId">Issue ID:</label>
                <asp:TextBox ID="txtIssueId" runat="server" CssClass="form-control" ReadOnly="True" />
            </div>

                   <div class="form-group">
            <label for="userId">User ID:</label>
            <asp:DropDownList ID="ddlUserId" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlUserId_SelectedIndexChanged">
            </asp:DropDownList>
        </div>

        <div class="form-group">
            <label for="userName">User Name:</label>
            <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
        </div>

            <div class="form-group">
           <label for="bookName">Book Name:</label>
            <asp:DropDownList ID="ddlBookName" runat="server" CssClass="form-control">
        
           </asp:DropDownList>
          </div>

            <div class="form-group">
                <label for="issueDate">Issue Date:</label>
                <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control" TextMode="Date" />
            </div>

            <div class="form-group">
                <label for="txtReturnDate">Return Date (Optional):</label>
                <asp:TextBox ID="txtReturnDate" runat="server" CssClass="form-control" Placeholder="dd-mm-yyyy"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-primary custom-btn-lg" Width="100" style="font-size:25px" />
            </div>

             <asp:Label ID="Label" runat="server" CssClass="message" Visible="false"  style="font-size: 18px; font-weight: bold; padding-top: 10px; padding-right: 20px; padding-bottom: 15px; padding-left: 5px;" ></asp:Label>

    </div>
    </form>
</body>

</html>
