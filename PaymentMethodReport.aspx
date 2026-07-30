<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PaymentMethodReport.aspx.cs" Inherits="IncomemanagementSystem.PaymentMethodReport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .card-header {
            color:blue;
        }
    </style>
    <div class="container mt-5">
        <div class="card" style="max-width: 800px; margin: auto;">
            <div class="card-header">
                <h4>Income Summary by Payment Method</h4>
            </div>
            <div class="card-body">
                <asp:ListView runat="server" ID="lvPaymentMethodSummary">
                    <LayoutTemplate>
                        <table class="table table-striped">
                            <thead>
                                <tr>
                                    <th>Payment Method</th>
                                    <th class="text-end">Total Income</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:PlaceHolder runat="server" ID="itemPlaceHolder"></asp:PlaceHolder>
                            </tbody>
                        </table>
                    </LayoutTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("MethodName") %></td>
                            <td class="text-end"><%# Eval("TotalAmount", "{0:N2}") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:ListView>
            </div>
        </div>
    </div>
</asp:Content>
