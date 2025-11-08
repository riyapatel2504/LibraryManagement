<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Adminlogin.aspx.cs" Inherits="LibraryManagement.Adminlogin" %>

<!DOCTYPE html>

<html lang="en">
<head runat="server">
    <meta name="viewport" content="width=device-width" initial-scale="1" shrink-to-fit="no" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/bootstrap.bundle.min.js">

    </script>
    <title>LibraryManagement</title>
    <link rel="icon" type="image/x-icon" href="images/image1.jpeg" />
    
        <style>
            .account-container {
              min-height: 100vh;
            }
            .account-box {
                padding: 20px;
                border: 1px solid #ccc;
                border-radius: 8px;
                width: 100%;
                max-width: 1000px;
                box-shadow: 0px 4px 6px rgba(0, 0, 0, 0.1);
            }
            .welcome-heading {
                color:#144582;
                font-size: 40px;
                text-align: center;
                margin-top: 20px;
            }

            .error-message {
              text-align: center;
              font-size: 25px;
              display: block;
              padding: 20px;
            }

            .login-container {
                display: flex;
                justify-content: center; /* Centers horizontally */
                align-items: center; /* Centers vertically */
                min-height: 100vh; /* Ensures the container takes the full height of the viewport */
                background-color: #f8f9fa;
            }

            .button-container {
                display: flex;
                justify-content: safe center; /* Center-align buttons horizontally */
                align-items: center; /* Center-align buttons vertically (if needed in a larger container) */
                margin-top: 30px; /* Add some spacing from other elements */
            }

            .custom-button {
                width: 150px; /* Adjust button width */
                height: 50px; /* Adjust button height */
                font-size: 18px; /* Adjust font size */
                margin: 10px; /* Add spacing between buttons */
            }
            .form-label{
                font-weight:bold;
            }
            
          

            </style>
</head>
     
<body style="background-image: url('images/i1.jpg'); background-size: cover; background-position: center; background-repeat: no-repeat;">


     <form id="form" runat="server">
        

        <div>
            <div class="account-container justify-content-center min-vh-100 align-items-center d-flex">
            <div class="account-box bg-light-subtle" style="width: 500px; height: 550px;">
                <h1 class="welcome-heading">Welcome To Library Management System</h1>
            <h2 class="text-center"> Admin Login</h2>
            
            <div asp-validation-summery="ModelOnly" class="text-danger"></div>
            <div class="mb-3 mt-3">
                <label asp-for="Username" class="form-label" >Username:</label>
                <asp:TextBox ID="txt_name" runat="server" CssClass="form-control" placeholder=" Enter Username"></asp:TextBox>
            </div> 
            <div class="mb-3">
                <label asp-for="Password" class="form-label">Password:</label>
                <asp:TextBox ID="txt_pass" type="password" runat="server" CssClass="form-control" placeholder=" Enter Password"></asp:TextBox>
            </div>  
               
                
          
                             <div class="button-container">
    <asp:Button ID="btnlogin" runat="server" CssClass="btn btn-primary custom-button" Text="Login" OnClick="Btn_login" />
    <asp:Button ID="btnback" runat="server" CssClass="btn btn-primary custom-button" Text="Back" OnClick="Btn_back" />
</div>

                 <div>     
    <asp:Label ID="lblErrorMessage" runat="server" ForeColor="Red" Font-Bold="True" Visible="false" 
     Text="Invalid Username or Password." 
     CssClass="error-message" />
</div> 

            </div>
            </div>
        </div>
        
        
     </form>
 
</body>
</html>
