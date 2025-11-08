<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="User.aspx.cs" Inherits="LibraryManagement.User" %>

<!DOCTYPE html>

<html lang="en">
<head runat="server">
    <meta name="viewport" content="width=device-width" initial-scale="1" shrink-to-fit="no" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/bootstrap.bundle.min.js"></script>
    <script src="Scripts/bootstrap.min.js"></script>
    <title>LibraryManagement</title>
    <link rel="icon" type="image/x-icon" href="images/image1.jpeg" />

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
        
        
        .container {
            width: 90%;
            margin: 20px auto;
            background: #fff;
            padding: 20px;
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
    </style>
</head>
<body>
    <form id="form" runat="server">
        <nav class="navbar navbar-expand-lg navbar-dark">
            <a class="navbar-brand" href="Home.aspx">Home</a>
            <a class="navbar-brand" href="UBook.aspx">Book</a>
            <a class="navbar-brand" href="UIssue.aspx">Issue/Return</a>
          
            
            <div class="ms-auto" >
                <asp:Button ID="btnlogout" type="Button" runat="server" CssClass="btn btn-primary custom-btn-lg" text="Logout" OnClick="btn_logout" Width="150" style="font-size:25px" />
            </div>
        </nav>

          <div>
             <h1 style="color:black; text-align:Center; padding:50px;" >Welcome To User DashBoard</h1>
             
         </div>
    </form>

</body>
</html>

