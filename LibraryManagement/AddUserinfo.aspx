<%--<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddUserinfo.aspx.cs" Inherits="LibraryManagement.AddUserinfo" %>


<!DOCTYPE html>
<html lang="en">
<head runat="server">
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
        <nav class="navbar navbar-expand-lg navbar-dark">
              <a class="navbar-brand" href="home.aspx">home</a>
  <a class="navbar-brand" href="book.aspx">book</a>
  <a class="navbar-brand" href="userinfo.aspx">user</a>
  <a class="navbar-brand" href="issuereturn.aspx">issue/return</a>
        


            <div class="ms-auto" >
                <asp:button Id="btnlogout" type="button" runat="server" CssClass="btn btn-primary custom-btn-lg" text="logout" OnClick="btn_logout" width="150" style="font-size:25px" />
            </div>
        </nav>

         
        <div class="container mt-5">
             

            <h2 class="text-center">add new user</h2>
            <div class="form-group">
                <label for="txtuid">user id</label>
                <asp:textbox id="txtuid" runat="server" CssClass="form-control"></asp:textbox>
            </div>
            <div class="form-group">
                <label for="txtusername">user name</label>
                <asp:textbox id="txtusername" runat="server" CssClass="form-control"></asp:textbox>
            </div>
            <div class="form-group">
                <label for="txtuserpass">user password</label>
                <asp:textbox id="txtuserpass" runat="server" cssclass="form-control"></asp:textbox>
            </div>
            <div class="form-group">
                <label for="txtfirstname">first name</label>
                <asp:textbox id="txtfirstname" runat="server" CssClass="form-control"></asp:textbox>
            </div>
            <div class="form-group">
                <label for="txtlastname">last name</label>
                <asp:textbox id="txtlastname" runat="server" CssClass="form-control"></asp:textbox>
            </div>
            <div class="form-group">
                <label for="txtuseremail">user email</label>
                <asp:textbox id="txtuseremail" runat="server" CssClass="form-control"></asp:textbox>
            </div>
            
       
                <div>
                <asp:button id="btnsubmit" runat="server" CssClass="btn btn-success mt-3" text="add user" OnClick="btnsubmit_click" />
                </div>

     <div>
    <h2 style="color:black; text-align:center; font-size:50px" >book details</h2>
    
</div>
</div>
        </form>
    </body>





</html>

    --%>


<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddUserinfo.aspx.cs" Inherits="LibraryManagement.AddUserinfo" %>


<!DOCTYPE html>
<html lang="en">
<head runat="server">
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
        <nav class="navbar navbar-expand-lg navbar-dark">
              <a class="navbar-brand" href="Home.aspx">Home</a>
  <a class="navbar-brand" href="Book.aspx">Book</a>
  <a class="navbar-brand" href="Userinfo.aspx">User</a>
  <a class="navbar-brand" href="IssueReturn.aspx">Issue/Return</a>
        


            <div class="ms-auto" >
                <asp:Button ID="btnlogout" type="Button" runat="server" CssClass="btn btn-primary custom-btn-lg" text="Logout" OnClick="btn_logout" Width="150" style="font-size:25px" />
            </div>
        </nav>

         
        <div class="container mt-5">
             

            <h2 class="text-center">Add New User</h2>
            <div class="form-group">
                <label for="txtuid">User Id</label>
                <asp:TextBox ID="txtuid" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="txtusername">User Name</label>
                <asp:TextBox ID="txtusername" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblUsernameError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            <div class="form-group">
                <label for="txtuserpass">User Password</label>
                <asp:TextBox ID="txtuserpass" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblUserpassError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            <div class="form-group">
                <label for="txtfirstname">First Name</label>
                <asp:TextBox ID="txtfirstname" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblFirstnameError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            <div class="form-group">
                <label for="txtlastname">Last Name</label>
                <asp:TextBox ID="txtlastname" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblLastnameError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            <div class="form-group">
                <label for="txtuseremail">User Email</label>
                <asp:TextBox ID="txtuseremail" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:Label ID="lblEmailError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            
       
                <div>
                <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-success mt-3" Text="Add User" OnClick="btnSubmit_Click" />
                </div>
            

     <%--<div>
    <h2 style="color:black; text-align:center; font-size:50px" >Book Details</h2>
    
</div>--%>
</div>
        </form>
    </body>
    </html>

