<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Incomesourcepage.aspx.cs" Inherits="IncomemanagementSystem.Incomesourcepage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-3">
        <div class="card">
            <divc class="card-body">
                <div class="card-header">
                    <h4>Income-Source Page</h4>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="form-group">
                            <div class="col-md-6">
                                <label>Category</label>
                                <asp:TextBox runat="server" ID="txtcategory" CssClass="form-control" Required="Required" Width="190"></asp:TextBox>
                            </div>

                            <div class="col-md-6">
                                <label>Description</label>
                                <asp:TextBox runat="server" ID="txtdescription" CssClass="form-control" Required="Required" Height="100" Width="250"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="row mt-3" style="margin-left: 1%">
                                <asp:Button runat="server" Text="submit" ID="btnsubmit" CssClass="btn btn-primary" Width="100" OnClick="btnsubmit_Click" />
                            </div>
                        </div>
                    </div>

                </div>
            </divc>
        </div>
    </div>



    <div class="row mt-4">
        <div class="col-lg-12">
            <div class="card">
                <div class="card-body" id="Iddiv" runat="server">
                    <h4 class="card-title">Income-Source Records</h4>
                    <p class="card-description">
                        This shows the list of Income Categories
                    </p>
                    <div class="table-responsive">
                        <table class="table table-bordered table-hover">
                            <tr>
                                <th class="text-center">S/no</th>
                                <th class="text-center">Category</th>
                                <th class="text-center">Description</th>
                                <th class="text-center">Action</th>
                            </tr>

                            <asp:ListView runat="server" ID="lblcategory" OnItemCommand="lblcategory_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td class="text-center">
                                            <%#Container.DataItemIndex+1 %>
                                        </td>
                                        <td class="text-center">
                                            <%#Eval("Category") %>
                                        </td>
                                        <td class="text-center">
                                            <%#Eval("Description") %>
                                        </td>
                                        <td class="text-center">
                                            <asp:LinkButton runat="server" ID="lnkdelete" CommandName="Del" OnClientClick="return confirm('are you sure you want to delete this record')" CommandArgument='<%#Eval("SourceID") %>'><span title="Delete" class="bi bi-trash"></span></asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:ListView>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
