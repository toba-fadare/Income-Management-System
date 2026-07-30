<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LoginPage.aspx.cs" Inherits="IncomemanagementSystem.LoginPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Income Management System - Login</title>

    <link rel="apple-touch-icon" href="https://i.imgur.com/QRAUqs9.png"/>
    <link rel="shortcut icon" href="https://i.imgur.com/QRAUqs9.png"/>

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/normalize.css@8.0.0/normalize.min.css"/>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@4.1.3/dist/css/bootstrap.min.css"/>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/font-awesome@4.7.0/css/font-awesome.min.css"/>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/gh/lykmapipo/themify-icons@0.1.2/css/themify-icons.css"/>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/pixeden-stroke-7-icon@1.2.3/pe-icon-7-stroke/dist/pe-icon-7-stroke.min.css"/>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/flag-icon-css/3.2.0/css/flag-icon.min.css"/>
    <link rel="stylesheet" href="/assets/css/cs-skin-elastic.css"/>
    <link rel="stylesheet" href="/assets/css/style.css"/>

    <link href='https://fonts.googleapis.com/css?family=Open+Sans:400,600,700,800' rel='stylesheet' type='text/css'/>

    <style>
        body {
            background: url('/assets/images/nastuh-abootalebi-yWwob8kwOCk-unsplash.jpg') no-repeat center center fixed;
            background-size: cover;
            font-family: 'Open Sans', sans-serif;
        }

        .login-content {
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
        }

        .login-form {
            background-color: rgba(255, 255, 255, 0.9);
            padding: 40px 35px;
            border-radius: 12px;
            box-shadow: 0 8px 25px rgba(0, 0, 0, 0.3);
            width: 100%;
            max-width: 400px;
        }

        .login-form h2 {
            text-align: center;
            font-weight: 700;
            margin-bottom: 25px;
            color: #333;
        }

        .form-control {
            border-radius: 8px;
        }

        .btn-success {
            width: 100%;
            border-radius: 8px;
            font-weight: 600;
        }

        .pe-7s-wallet {
            font-size: 24px;
        }

        label {
            font-weight: 600;
        }

        .text-danger {
            display: block;
            text-align: center;
            margin-bottom: 10px;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="sufee-login">
            <div class="container">
                <div class="login-content">
                    <div class="login-form">
                        <h2>Income Management System</h2>
                        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger"></asp:Label>

                        <div class="form-group">
                            <label>Email address</label>
                            <asp:TextBox runat="server" ID="txtemail" CssClass="form-control" />
                        </div>

                        <div class="form-group">
                            <label>Password</label>
                            <asp:TextBox runat="server" ID="txtpassword" TextMode="Password" CssClass="form-control" />
                        </div>

                        <div>
                            <asp:Button runat="server" ID="btnlogin" Text="Sign in" CssClass="btn btn-success btn-flat m-b-30 m-t-30" OnClick="btnlogin_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/jquery@2.2.4/dist/jquery.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/popper.js@1.14.4/dist/umd/popper.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.1.3/dist/js/bootstrap.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/jquery-match-height@0.7.2/dist/jquery.matchHeight.min.js"></script>
    <script src="/assets/js/main.js"></script>
</body>
</html>
