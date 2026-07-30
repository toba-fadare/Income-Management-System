<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SourceSummary.aspx.cs" Inherits="IncomemanagementSystem.SourceSummary" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .card-header h4 {
            color:blue;
        }
    </style>
    <div class="container mt-5">
        <div class="card" style="max-width: 800px; margin: auto;">
            <div class="card-header">
                <h4>Income Summary by Source</h4>
            </div>
            <div class="card-body">
                <asp:ListView runat="server" ID="lvSourceSummary">
                    <LayoutTemplate>
                        <table class="table table-striped">
                            <thead>
                                <tr>
                                    <th> Income Category</th>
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
                            <td><%# Eval("SourceName") %></td>
                            <td class="text-end"><%# Eval("TotalAmount", "{0:N2}") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:ListView>
            </div>
        </div>
    </div>

</asp:Content>
