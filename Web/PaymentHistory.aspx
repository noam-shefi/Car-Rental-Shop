<%@ Page Title="היסטוריית תשלומים" Language="C#" MasterPageFile="~/MasterPageVisitor.master" AutoEventWireup="true" CodeFile="PaymentHistory.aspx.cs" Inherits="PaymentHistory" %>

<asp:Content ID="PaymentHistoryContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <main class="container py-4" dir="rtl">
        <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
            <div>
                <h1 class="mb-1">היסטוריית תשלומים</h1>
                <p class="text-secondary mb-0">מעקב אחר כל התשלומים והעסקאות שביצעתם.</p>
            </div>
            <a href="MyOrders.aspx" class="btn btn-outline-secondary">להזמנות שלי</a>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="d-block text-warning mb-3" />

        <div class="row g-3 mb-4">
            <div class="col-md-4">
                <div class="card p-3 border-secondary">
                    <div class="small text-secondary">סה״כ תשלומים שהושלמו</div>
                    <div class="fs-4 fw-bold">₪<asp:Literal ID="litTotalPaid" runat="server" Text="0.00" /></div>
                </div>
            </div>
            <div class="col-md-4">
                <div class="card p-3 border-secondary">
                    <div class="small text-secondary">עסקאות מאושרות</div>
                    <div class="fs-4 fw-bold"><asp:Literal ID="litCompletedCount" runat="server" Text="0" /></div>
                </div>
            </div>
            <div class="col-md-4">
                <div class="card p-3 border-secondary">
                    <div class="small text-secondary">עסקאות שנכשלו / הוחזרו</div>
                    <div class="fs-4 fw-bold"><asp:Literal ID="litOtherCount" runat="server" Text="0" /></div>
                </div>
            </div>
        </div>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="alert alert-secondary">
            עדיין לא בוצעו תשלומים בחשבונכם. תוכלו לשלם עבור הזמנות קיימות מעמוד ההזמנות שלי.
        </asp:Panel>

        <asp:Panel ID="pnlTable" runat="server" Visible="false" CssClass="card p-3 border-secondary">
            <div class="table-responsive">
                <table class="table align-middle mb-0">
                    <thead>
                        <tr>
                            <th>מזהה עסקה</th>
                            <th>הזמנה</th>
                            <th>רכב</th>
                            <th>אמצעי תשלום</th>
                            <th>סכום</th>
                            <th>סטטוס</th>
                            <th>תאריך</th>
                            <th>פעולות</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptPayments" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><code><%#: Eval("MyTransactionID") %></code></td>
                                    <td>#<a href='<%# "ReservationDetails.aspx?orderId=" + Eval("MyOrderID") %>'><%# Eval("MyOrderID") %></a></td>
                                    <td><%#: Eval("MyCarName") %></td>
                                    <td>
                                        <%#: CarRentalDisplay.PaymentMethod(Eval("MyPaymentMethod")) %>
                                        <div class="small text-secondary"><code><%#: Eval("MyTransactionReference") %></code></div>
                                    </td>
                                    <td class="fw-bold">₪<%# Eval("MyAmount", "{0:0.00}") %></td>
                                    <td><span class='<%# CarRentalDisplay.PaymentStatusBadgeClass(Eval("MyPaymentStatus")) %>'><%#: CarRentalDisplay.PaymentStatus(Eval("MyPaymentStatus")) %></span></td>
                                    <td><%# Eval("MyTransactionDate", "{0:dd/MM/yyyy HH:mm}") %></td>
                                    <td>
                                        <div class="d-flex gap-2 flex-wrap">
                                            <a class="btn btn-sm btn-outline-secondary" href='<%# "PaymentConfirmation.aspx?txId=" + HttpUtility.UrlEncode(Convert.ToString(Eval("MyTransactionID"))) %>'>פרטים / קבלה</a>
                                            <a class="btn btn-sm btn-primary" href='<%# "RentalCheckout.aspx?orderId=" + Eval("MyOrderID") %>' style='<%# Convert.ToString(Eval("MyPaymentStatus")) == "Failed" ? "" : "display:none;" %>'>נסה שוב</a>
                                        </div>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </asp:Panel>
    </main>
</asp:Content>
