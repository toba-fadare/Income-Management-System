<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CustomerReport.aspx.cs" Inherits="IncomemanagementSystem.CustomerReport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .card-header{
            color:blue;
        }
    </style>

    <div class="container mt-5">
        <div class="card" style="max-width: 800px; margin: auto;">
            <div class="card-header">
                <h4>Income Summary by Payer</h4>
            </div>
            <div class="card-body">
                <asp:ListView runat="server" ID="lvPayerSummary">
                    <LayoutTemplate>
                        <table class="table table-striped">
                            <thead>
                                <tr>
                                    <th>Customer Name</th>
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
                            <td><%# Eval("PayerName") %></td>
                            <td class="text-end"><%# Eval("TotalAmount", "{0:N2}") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:ListView>
            </div>
        </div>
    </div>
</asp:Content>
