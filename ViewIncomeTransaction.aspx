<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewIncomeTransaction.aspx.cs" Inherits="IncomemanagementSystem.ViewIncomeTransaction" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.13.6/css/jquery.dataTables.min.css">
    <div class="container mt-4">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h3>Income Transactions</h3>
            <a href="RecordIncomeTransactionPage.aspx" class="btn btn-success">Record New Income</a>
        </div>
        <div class="content-wrapper">
            <div class="row">
                <div class="col-lg-12 grid-margin stretch-card">
                    <div class="card" id="idbiv" runat="server">
                        <div class="card-header">
                            <h4>Transaction History</h4>
                        </div>
                        <div class="card-body">
                            <div class="table-responsive">
                                <table id="incomeTable" class="table table-bordered table-hover" style="width:100%">
                                    <thead>
                                        <tr>
                                            <th>S/N</th>
                                            <th>Source</th>
                                            <th>Amount</th>
                                            <th class="text-center">Action</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:ListView runat="server" ID="lblIncomeRecord" OnItemCommand="lblIncomeRecord_ItemCommand">
                                            <ItemTemplate>
                                                <tr>
                                                    <td><%# Container.DataItemIndex + 1 %></td>
                                                    <td><%# Eval("SourceName") %></td>
                                                    <td><%# Eval("Amount", "{0:N2}") %></td>
                                                    <td class="text-center">
                                                        <asp:LinkButton runat="server" ID="lnkView" CommandName="Viw" CommandArgument='<%# Eval("TransactionID") %>'><span title="View Details" class="bi bi-eye"></span></asp:LinkButton>&nbsp;&nbsp;
                                                        <asp:LinkButton runat="server" ID="lnkEdit" CommandName="Edt" CommandArgument='<%# Eval("TransactionID") %>'><span title="Edit" class="bi bi-pen"></span></asp:LinkButton>&nbsp;&nbsp;
                                                        <asp:LinkButton runat="server" ID="lnkDelete" CommandName="Del" OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandArgument='<%# Eval("TransactionID") %>'><span title="Delete" class="bi bi-trash"></span></asp:LinkButton>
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
    <script type="text/javascript">
        $(document).ready(function () {
            $('#incomeTable').DataTable();
        });
    </script>
</asp:Content>
