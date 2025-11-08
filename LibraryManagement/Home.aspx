    <%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="LibraryManagement.Home" %>

<!DOCTYPE html>

<html lang="en">
<head runat="server">
    <meta name="viewport" content="width=device-width" initial-scale="1" shrink-to-fit="no" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/bootstrap.bundle.min.js"></script>

    <style>
        *{
            margin:0;
            padding:0;
            box-sizing:border-box;
            font-family:'Times New Roman', Times, serif;
        }

        body{
            display:flex;
            justify-content:center;
            align-items:center;
            min-height:100vh;
            
        }
         
        header{
            position:fixed;
            top:0;
            left:0;
            width:100%;
            padding:20px 100px;
            background:darkslategray;
            display:flex;
            justify-content:space-between;
            align-items:center;
            z-index:99;
        }

        .logo{
             height:contain;
             font-size:30px;
             color:aliceblue;
             user-select:none;
             z-index:45;
             
        }
        .navigation {
            margin-left: auto; /* Push the navigation to the right side */
            display: flex;
            align-items: center;
        }
        .navigation a{
            position:relative;
            font-size:30px;
            color:aliceblue;
            text-decoration:none;
            font-weight:500;
            margin-left:40px;

        }

        .navigation a::after{
            content: '';
            position:absolute;
            left:0px;
            bottom:-6px;
            width:100%;
            height:3px;
            background:aliceblue ;
            border-radius:5px;
            transform-origin:right;
            transform:scaleX(0);
            transition:transform.5s;
        }

        .navigation a:hover::after{
            transform:scaleX(1);
            transform-origin:left;
        }
        .navigation .btn-login-popup{
            width:130px;
            height:50px;
            background:transparent;
            border:2px solid aliceblue;
            outline:none;
            border-radius:6px;
            cursor:pointer;
            font-size:30px;
            color:aliceblue;
            font-weight:500;
            margin-left:40px;

        }
        .navigation .btn-login-popup:hover{
            background:transparent;
            color:#1bb5ef;

        }
        .heading {
            
            text-align:revert;
        }
        .heading h1 {
            color:floralwhite; /* White text */
            font-size: 100px; /* Larger font size */
            margin: 0;
            font-family:'Lucida Sans', 'Lucida Sans Regular', 'Lucida Grande', 'Lucida Sans Unicode', Geneva, Verdana, sans-serif;
            font-weight:bold;
            
        }
      
    </style> 
    

</head>
<body style="background-image: url('images/i1.jpg'); background-size: cover; background-position: center; background-repeat: no-repeat;">

    <form id="form1" runat="server">
        <header>
           
         <nav class="navigation"> 
         <%--<a href="Home.aspx">Home</a>
         <a href="#">About</a>   
         <a href="#">Help</a>
         <a href="#">Contact</a>--%>
         
         <a href="login.aspx"> User Login</a>
         <a href="Adminlogin.aspx">Admin Login</a>
</nav>
            
        <!-- <button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#navbarSupportedContent" aria-controls="navbarSupportedContent" aria-expanded="false" aria-label="Toggle navigation">
         </button>-->      
 
       <!-- <div>
            <h2>Home</h2>
            <asp:Button ID="Button0" runat="server" CssClass="btn btn-primary" text="Login" OnClick="btn_loginpage" Width="100" />
       </div> -->
      </header>
        <div class="heading" >
         <h1> Library Management System </h1>
       </div>
  
    </form>
</body>
</html>
