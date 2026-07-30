<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Payerpage.aspx.cs" Inherits="IncomemanagementSystem.Payerpage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <style>
        body {
            font-family: 'Segoe UI', sans-serif;
        }

        .register-card {
            max-width: 500px;
            margin: 80px auto;
            background: #fff;
            border-radius: 15px;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.1);
            padding: 30px 40px;
        }

        .register-card h4 {
            text-align: center;
            color: #2563EB;
            font-weight: 600;
            margin-bottom: 25px;
        }

        .form-group label {
            font-weight: 500;
            color: #374151;
        }

        .form-control {
            border-radius: 8px;
            padding: 10px;
        }

        .btn-primary {
            background-color: #2563EB;
            border: none;
            border-radius: 8px;
            width: 100%;
            padding: 12px;
            font-size: 16px;
        }

        .btn-primary:hover {
            background-color: #1E40AF;
        }

        .asterisk {
            color: red;
        }
    </style>

    <div class="register-card">
        <h4>Create customer detail</h4>

        <div class="row">
            <div class="col-md-6 form-group mb-3">
                <label> Full name<span class="asterisk">*</span></label>
                <asp:TextBox runat="server" ID="txtfullname" CssClass="form-control" placeholder="Enter full name"></asp:TextBox>
            </div>

            <div class="col-md-6 form-group mb-3">
                <label>Contact <span class="asterisk">*</span></label>
                <asp:TextBox runat="server" ID="txtcontatc" CssClass="form-control" placeholder="Enter Contact"></asp:TextBox>
            </div>

            <div class="col-12 form-group mb-3">
                <label> Email <span class="asterisk">*</span></label>
                <asp:TextBox runat="server" ID="txtemail" CssClass="form-control" TextMode="Email" placeholder="Enter  email"></asp:TextBox>
            </div>

            <div class="col-12">
                <asp:Button runat="server" ID="btnsubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnsubmit_Click"/>
            </div>
        </div>
    </div>
</asp:Content>
