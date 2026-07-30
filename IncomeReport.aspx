<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="IncomeReport.aspx.cs" Inherits="IncomemanagementSystem.IncomeReport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .report-card {
            max-width: 90%;
            margin: 40px auto;
            background: #fff;
            border-radius: 15px;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.1);
            padding: 30px 40px;
        }
        .filter-section {
            background-color: #f8f9fa;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 30px;
        }

        .text-center {
            color:#2563EB;
        }
    </style>

    <div class="report-card">
        <h4 class="text-center mb-4">Generate Income Report</h4>

        <div class="filter-section">
            <div class="row align-items-end">

                <div class="col-md-4 form-group">
                    <label>Start Date</label>
                    <asp:TextBox runat="server" ID="txtStartDate" CssClass="form-control" TextMode="Date"></asp:TextBox>
                </div>

                <div class="col-md-4 form-group">
                    <label>End Date</label>
                    <asp:TextBox runat="server" ID="txtEndDate" CssClass="form-control" TextMode="Date"></asp:TextBox>
                </div>

                <div class="col-md-4">
                    <asp:Button runat="server" ID="btnGenerateReport" Text="Generate Report" CssClass="btn btn-primary w-100" OnClick="btnGenerateReport_Click" />
                </div>

            </div>
        </div>

        <%-- Report Display Section --%>

        <div id="reportPanel" runat="server" visible="false">
            <div class="d-flex justify-content-end mb-3">
                <asp:Button runat="server" ID="btnExportExcel" Text="Export to Excel" CssClass="btn btn-outline-success me-2" OnClick="btnExportExcel_Click" />
                <asp:Button runat="server" ID="btnExportPdf" Text="Export to PDF" CssClass="btn btn-outline-danger" OnClick="btnExportPdf_Click" />
            </div>

            <div class="table-responsive">
                <asp:ListView runat="server" ID="lvIncomeReport">
                    <LayoutTemplate>
                        <table class="table table-bordered table-hover">
                            <thead>
                                <tr>
                                    <th>Source</th>
                                    <th>Payer</th>
                                    <th>Amount</th>
                                    <th>Date</th>
                                    <th>Method</th>
                                    <th>Transaction Made By</th>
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
                            <td><%# Eval("PayerName") %></td>
                            <td><%# Eval("Amount", "{0:N2}") %></td>
                            <td><%# Eval("TransactionDate", "{0:dd-MMM-yyyy}") %></td>
                            <td><%# Eval("MethodName") %></td>
                            <td><%# Eval("RecordedBy") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:ListView>
            </div>
        </div>

    </div>
</asp:Content>
