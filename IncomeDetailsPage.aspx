<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="IncomeDetailsPage.aspx.cs" Inherits="IncomemanagementSystem.IncomeDetailsPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .details-card {
            max-width: 800px;
            margin: 50px auto;
            background: #fff;
            border-radius: 15px;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.1);
            padding: 30px 40px;
        }
        .details-header {
            text-align: center;
            color: #059669;
            font-weight: 600;
            margin-bottom: 30px;
            border-bottom: 1px solid #eee;
            padding-bottom: 20px;
        }
        .details-row {
            display: flex;
            padding: 12px 0;
            border-bottom: 1px solid #f0f0f0;
        }
        .details-label {
            font-weight: 600;
            color: #4B5563;
            width: 30%;
        }
        .details-value {
            color: #1F2937;
            width: 70%;
        }
    </style>
    
    <div class="details-card">
        <div id="detailsView" runat="server">
            <h4 class="details-header">Income Transaction Details</h4>
            
            <div class="details-row">
                <div class="details-label">Transaction ID:</div>
                <div class="details-value"><asp:Label ID="lblTransactionID" runat="server"></asp:Label></div>
            </div>
            
            <div class="details-row">
                <div class="details-label">Income Source:</div>
                <div class="details-value"><asp:Label ID="lblSourceName" runat="server"></asp:Label></div>
            </div>

            <div class="details-row">
                <div class="details-label">Amount:</div>
                <div class="details-value"><asp:Label ID="lblAmount" runat="server"></asp:Label></div>
            </div>

            <div class="details-row">
                <div class="details-label">Transaction Date:</div>
                <div class="details-value"><asp:Label ID="lblTransactionDate" runat="server"></asp:Label></div>
            </div>

            <div class="details-row">
                <div class="details-label">Payer:</div>
                <div class="details-value"><asp:Label ID="lblPayerName" runat="server"></asp:Label></div>
            </div>

            <div class="details-row">
                <div class="details-label">Payment Method:</div>
                <div class="details-value"><asp:Label ID="lblPaymentMethod" runat="server"></asp:Label></div>
            </div>

            <div class="details-row" style="border-bottom: none;">
                <div class="details-label">Transaction done By:</div>
                <div class="details-value"><asp:Label ID="lblRecordedBy" runat="server"></asp:Label></div>
            </div>
        </div>

        <div id="errorView" runat="server" visible="false" class="text-center">
            <h4>Record Not Found</h4>
            <p>The requested transaction could not be found.</p>
        </div>

        <div class="text-center mt-4">
            <a href="ViewIncomeTransaction.aspx" class="btn btn-secondary">Back to List</a>
        </div>
    </div>
</asp:Content>
