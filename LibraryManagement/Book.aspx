<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Book.aspx.cs" Inherits="LibraryManagement.Book" %>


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

         body{
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f9f9f9;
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
  <a class="navbar-brand" href="Book.aspx">Book</a>
  <a class="navbar-brand" href="Userinfo.aspx">User</a>
  <a class="navbar-brand" href="IssueReturn.aspx">Issue/Return</a>
         
            <div class="ms-auto" >
                <asp:Button ID="btnlogout" type="Button" runat="server" CssClass="btn btn-primary custom-btn-lg" text="Logout" OnClick="btn_logout" Width="150" style="font-size:25px" />
            </div>
        </nav>
         


        <div class="container" >
            <h1 style="color:black; text-align:center; font-size:50px">Book Details</h1>


              <div class="add-data">
                 <asp:Button ID="Button1" type="Button" runat="server" CssClass="btn btn-primary custom-btn-lg" text="Add Book" OnClick="btn_addbook" Width="150" style="font-size:25px" />
              </div>



           <asp:GridView ID="GridViewBooks" runat="server" AutoGenerateColumns="false" 
              CssClass="Book-table" 
              OnRowCommand="GridViewBooks_RowCommand"
              OnRowEditing="GridViewBooks_RowEditing" 
              OnRowCancelingEdit="GridViewBooks_RowCancelingEdit"
              OnRowUpdating="GridViewBooks_RowUpdating"
               DataKeyNames="book_id">                 
             <Columns>
                    <asp:BoundField DataField="book_id" HeaderText="Book Id" ReadOnly="True" />
                   
                    <asp:BoundField DataField="book_name" HeaderText="Name" />
                    <asp:BoundField DataField="isbn_no" HeaderText="ISBN" />
                    <asp:BoundField DataField="book_author" HeaderText="Author" />
                    <asp:BoundField DataField="book_publishedyear" HeaderText="Published Year" />
                    <asp:BoundField DataField="book_copies" HeaderText="Copies" />
                    <asp:BoundField DataField="book_price" HeaderText="Price" />
                    
                     <asp:CommandField ShowEditButton="True" EditText="Edit" UpdateText="Update" CancelText="Cancel"/>
                      <asp:TemplateField >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CssClass="text-danger"
                                            CommandName="DeleteRecord" CommandArgument='<%# Eval("book_id") %>'
                                            OnClientClick="return confirm('Are you sure you want to delete this record?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                  <%--   <asp:TemplateField HeaderText="Action">
               <ItemTemplate>
                   <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CssClass="text-danger"
                       CommandName="EditRecord" CommandArgument='<%# Eval("Id") %>'
                       OnClientClick="return confirm('Are you sure you want to Edit this record?');" />
               </ItemTemplate>
           </asp:TemplateField>--%>
               </Columns>


            </asp:GridView>
            <div><asp:Label ID="error_msg" runat="server" ForeColor="Red"></asp:Label></div>

           
        </div>
           
 </form>
          <%--<%--<div>
             <h2 style="color:black; text-align:center; font-size:50px" >Book Details</h2>
             
         </div>--%>

      

</body>
</html>

