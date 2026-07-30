<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RecordIncomeTransactionPage.aspx.cs" Inherits="IncomemanagementSystem.RecordIncomeTransactionPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        body {
            font-family: 'Segoe UI', sans-serif;
        }

        .income-card {
            max-width: 700px; /* Wider card for more fields */
            margin: 50px auto;
            background: #fff;
            border-radius: 15px;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.1);
            padding: 30px 40px;
        }

        .income-card h4 {
            text-align: center;
            color: #10B981; /* A green-ish color for income */
            font-weight: 600;
            margin-bottom: 25px;
        }

        .form-group label {
            font-weight: 500;
            color: #374151;
        }

        .form-control, .form-select {
            border-radius: 8px;
            padding: 10px;
            height: calc(1.5em + .75rem + 8px); /* Adjust height for consistency */
        }

        .btn-success {
            background-color: #10B981;
            border: none;
            border-radius: 8px;
            width: 100%;
            padding: 12px;
            font-size: 16px;
        }

        .btn-success:hover {
            background-color: #059669;
        }

        .asterisk {
            color: red;
        }
    </style>

    <div class="income-card">
        <h4>Record Income Transaction</h4>

        <div class="row">
            <div class="col-md-6 form-group mb-3">
                <label>Income Source <span class="asterisk">*</span></label>
                <asp:DropDownList runat="server" ID="ddlSource" CssClass="form-control form-select"></asp:DropDownList>
            </div>

            <div class="col-md-6 form-group mb-3">
                <label>Payer <span class="asterisk">*</span></label>
                <asp:DropDownList runat="server" ID="ddlPayer" CssClass="form-control form-select"></asp:DropDownList>
            </div>

            <div class="col-md-6 form-group mb-3">
                <label>Amount <span class="asterisk">*</span></label>
                <asp:TextBox runat="server" ID="txtAmount" CssClass="form-control" TextMode="Number" placeholder="e.g., 50000.00"></asp:TextBox>
            </div>

            <div class="col-md-6 form-group mb-3">
                <label>Transaction Date <span class="asterisk">*</span></label>
                <asp:TextBox runat="server" ID="txtTransactionDate" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>

            <div class="col-md-6 form-group mb-3">
                <label>Payment Method <span class="asterisk">*</span></label>
                <asp:DropDownList runat="server" ID="ddlPaymentMethod" CssClass="form-control form-select"></asp:DropDownList>
            </div>

            <div class="col-md-6 form-group mb-3">
                <label>Recorded By <span class="asterisk">*</span></label>
                <asp:DropDownList runat="server" ID="ddlUser" CssClass="form-control form-select"></asp:DropDownList>
            </div>
            
            <div class="col-12 mt-3">
                <asp:Button runat="server" ID="btnSubmit" Text="Save Transaction" CssClass="btn btn-success" OnClick="btnSubmit_Click"/>
            </div>
        </div>
    </div>
</asp:Content>
