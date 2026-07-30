<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Userviewpage.aspx.cs" Inherits="IncomemanagementSystem.Userviewpage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.13.6/css/jquery.dataTables.min.css">

    <div class="container mt-4">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h4>User Configuration</h4>
            <a href="Userpage.aspx" class="btn btn-primary">Create New User</a>
        </div>
        <div class="content-wrapper">
            <div class="row">
                <div class="col-lg-12 grid-margin stretch-card">
                    <div class="card" id="idbiv" runat="server">
                        <div class="card-header">
                            <h4>Users List</h4>
                        </div>
                        <div class="card-body">
                            <div class="table-responsive">
                                <%-- Added id="userTable" and a proper thead/tbody structure --%>
                                <table id="userTable" class="table table-bordered table-hover">
                                    <thead>
                                        <tr>
                                            <th>S/N</th>
                                            <th>User Name</th>
                                            <th>Email</th>
                                            <th>Role</th>
                                            <th class="text-center">Action</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:ListView runat="server" ID="lblUserRecord" OnItemCommand="lblUserRecord_ItemCommand">
                                            <ItemTemplate>
                                                <tr>
                                                    <td>
                                                        <%#Container.DataItemIndex + 1 %>
                                                    </td>
                                                    <td>
                                                        <%#Eval("UserName") %>
                                                    </td>
                                                    <td>
                                                        <%#Eval("Email") %>
                                                    </td>
                                                    <td>
                                                        <%#Eval("Role") %>
                                                    </td>
                                                    <td class="text-center">
                                                        <asp:LinkButton runat="server" ID="lnkEdit" CommandName="Edt" CommandArgument='<%#Eval("UserID") %>'><span title="Edit" class="bi bi-pen"></span></asp:LinkButton>&nbsp;&nbsp;
                                                       
                                                        <asp:LinkButton runat="server" ID="lnkdelete" CommandName="Del" OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandArgument='<%#Eval("UserID") %>'><span title="Delete" class="bi bi-trash"></span></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:ListView>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script src="https://code.jquery.com/jquery-3.7.0.js"></script>
    <script src="https://cdn.datatables.net/1.13.6/js/jquery.dataTables.min.js"></script>

    <%-- This script will activate DataTables on your table --%>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#userTable').DataTable();
        });
    </script>
</asp:Content>
