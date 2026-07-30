<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Paymentmethodpage.aspx.cs" Inherits="IncomemanagementSystem.Paymentmethodpage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div class="container mt-3">
        <div class="card">
            <divc class="card-body">
                <div class="card-header">
                    <h4>Payment-Method Page</h4>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="form-group">
                            <div class="col-md-6">
                                <label>PaymentMethod</label>
                                <asp:TextBox runat="server" ID="txtmethod" CssClass="form-control" Required="Required" Width="190"></asp:TextBox>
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
                    <h4 class="card-title">Payment-method Records</h4>
                    <p class="card-description">
                        This shows the list of Payment Methods
                    </p>
                    <div class="table-responsive">
                        <table class="table table-bordered table-hover">
                            <tr>
                                <th class="text-center">S/no</th>
                                <th class="text-center">Payment-Type</th>
                                <th class="text-center">Action</th>
                            </tr>

                            <asp:ListView runat="server" ID="lblpaymentmethod" OnItemCommand="lblpaymentmethod_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td class="text-center">
                                            <%#Container.DataItemIndex+1 %>
                                        </td>
                                        <td class="text-center">
                                            <%#Eval("PaymentType") %>
                                        </td>
                                        <td class="text-center">
                                            <asp:LinkButton runat="server" ID="lnkdelete" CommandName="Del" OnClientClick="return confirm('are you sure you want to delete this record')" CommandArgument='<%#Eval("PaymentMethodID") %>'><span title="Delete" class="bi bi-trash"></span></asp:LinkButton>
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
