<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="IncomemanagementSystem.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-lg-3 col-md-6">
            <div class="card">
                <div class="card-body">
                    <div class="stat-widget-five">
                        <div class="stat-icon dib flat-color-1">
                            <i class="pe-7s-cash"></i>
                        </div>
                        <div class="stat-content">
                            <div class="text-left dib">
                                <div class="stat-text">
                                    ₦<span class="count"><%= TotalIncome %></span>
                                </div>
                                <div class="stat-heading">Total Income</div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-lg-3 col-md-6">
            <div class="card">
                <div class="card-body">
                    <div class="stat-widget-five">
                        <div class="stat-icon dib flat-color-2">
                            <i class="pe-7s-news-paper"></i>
                        </div>
                        <div class="stat-content">
                            <div class="text-left dib">
                                <div class="stat-text"><span class="count"><%= TotalTransactions %></span></div>
                                <div class="stat-heading">Total Transactions</div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-lg-3 col-md-6">
            <div class="card">
                <div class="card-body">
                    <div class="stat-widget-five">
                        <div class="stat-icon dib flat-color-3">
                            <i class="pe-7s-box2"></i>
                        </div>
                        <div class="stat-content">
                            <div class="text-left dib">
                                <div class="stat-text"><span class="count"><%= TotalSources %></span></div>
                                <div class="stat-heading">Income Sources</div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-lg-3 col-md-6">
            <div class="card">
                <div class="card-body">
                    <div class="stat-widget-five">
                        <div class="stat-icon dib flat-color-4">
                            <i class="pe-7s-users"></i>
                        </div>
                        <div class="stat-content">
                            <div class="text-left dib">
                                <div class="stat-text"><span class="count"><%= TotalPayers %></span></div>
                                <div class="stat-heading">Total Payers</div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-lg-12">
            <div class="card">
                <div class="card-body">
                    <h4 class="box-title">Income by Source</h4>
                    <canvas id="barChart"></canvas>
                    <script src="/assets/js/init/chartjs-init.js"></script>
                </div>
            </div>
        </div>
    </div>
    <div class="clearfix"></div>

    <div class="row">
        <div class="col-xl-8">
            <div class="card">
                <div class="card-body">
                    <h4 class="box-title">Recent Income Transactions</h4>
                </div>
                <div class="card-body--">
                    <div class="table-stats order-table ov-h">
                        <asp:ListView ID="lvRecentIncome" runat="server">
                            <LayoutTemplate>
                                <table class="table">
                                    <thead>
                                        <tr>
                                            <th class="serial">#</th>
                                            <th>Payer</th>
                                            <th>Source</th>
                                            <th>Date</th>
                                            <th>Amount</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr id="itemPlaceholder" runat="server"></tr>
                                    </tbody>
                                </table>
                            </LayoutTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td class="serial"><%# Container.DataItemIndex + 1 %>.</td>
                                    <td><span class="name"><%# Eval("PayerName") %></span></td>
                                    <td><span class="product"><%# Eval("SourceName") %></span></td>
                                    <td><span class="date"><%# Eval("TransactionDate", "{0:dd-MMM-yyyy}") %></span></td>
                                    <td>₦<%# Eval("Amount", "{0:N2}") %></td>
                                </tr>
                            </ItemTemplate>
                            <EmptyDataTemplate>
                                <div class="p-3 text-center">No recent income found.</div>
                            </EmptyDataTemplate>
                        </asp:ListView>
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-header">
                    <h4>Top Payers (All Time)</h4>
                </div>
                <div class="card-body">
                    <asp:ListView ID="lvTopPayers" runat="server">
                        <LayoutTemplate>
                            <ul class="list-group list-group-flush">
                                <li id="itemPlaceholder" runat="server" class="list-group-item"></li>
                            </ul>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <li class="list-group-item d-flex justify-content-between align-items-center">
                                <%# Eval("PayerName") %>
                                <span class="badge badge-info badge-pill">₦<%# Eval("TotalAmount", "{0:N2}") %></span>
                            </li>
                        </ItemTemplate>
                        <EmptyDataTemplate>
                            <p class="text-center p-3">No income recorded yet.</p>
                        </EmptyDataTemplate>
                    </asp:ListView>
                </div>
            </div>
        </div>

        <div class="col-xl-4">
            <div class="card">
                <div class="card-header">
                    <h4>Top Income Sources</h4>
                </div>
                <div class="card-body">
                    <asp:ListView ID="lvTopSources" runat="server">
                        <LayoutTemplate>
                            <div id="itemPlaceholder" runat="server"></div>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <div class="progress-box">
                                <h4 class="por-title"><%# Eval("SourceName") %></h4>
                                <div class="por-txt">₦<%# Eval("TotalAmount", "{0:N2}") %></div>
                            </div>
                        </ItemTemplate>
                        <EmptyDataTemplate>
                            <p class="text-center">No income data available.</p>
                        </EmptyDataTemplate>
                    </asp:ListView>
                </div>
            </div>
        </div>
    </div>
    <script src="https://cdn.jsdelivr.net/npm/chart.js@2.7.3/dist/Chart.bundle.min.js"></script>
    <script>
        // Deserialize JSON data from code-behind
        var dataFromServer = <%= ChtDataJson %>;

        // Prepare chart labels and datasets
        const labels = dataFromServer.map(item => item.SourceName);
        const totalIncome = dataFromServer.map(item => item.TotalIncome);

        // Bar chart
        var ctx = document.getElementById("barChart");
        var myChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: "Total Income",
                        backgroundColor: "rgba(22, 160, 133, 0.7)", // Green color for income
                        borderColor: "rgba(22, 160, 133, 1)",
                        data: totalIncome
                    }
                ]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        position: 'top'
                    }
                },
                scales: {
                    yAxes: [{
                        ticks: {
                            beginAtZero: true,
                            callback: function (value, index, values) {
                                return '₦' + value.toLocaleString();
                            }
                        },
                        scaleLabel: {
                            display: true,
                            labelString: 'Amount (₦)'
                        }
                    }],
                    xAxes: [{
                        scaleLabel: {
                            display: true,
                            labelString: 'Income Sources'
                        }
                    }]
                }
            }
        });
    </script>
</asp:Content>
