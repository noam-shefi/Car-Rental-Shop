<%@ Page Title="ההזמנות שלי" Language="C#" MasterPageFile="~/MasterPageVisitor.master" AutoEventWireup="true" CodeFile="MyOrders.aspx.cs" Inherits="MyOrders" %>

<asp:Content ID="OrdersContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <main class="container py-4" dir="rtl">
        <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
            <h1 class="text-white mb-0">ההזמנות שלי</h1>
            <a href="PaymentHistory.aspx" class="btn btn-outline-secondary">היסטוריית תשלומים</a>
        </div>
        <asp:Label ID="lblMessage" runat="server" CssClass="d-block text-warning mb-3" />
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="alert alert-secondary">עדיין לא שלחת בקשות להשכרת רכב.</asp:Panel>
        <asp:Repeater ID="rptOrders" runat="server" OnItemCommand="rptOrders_ItemCommand" OnItemDataBound="rptOrders_ItemDataBound">
            <ItemTemplate>
                <article class="card bg-dark text-white border-secondary mb-3 p-3">
                    <div class="row align-items-center g-3">
                        <div class="col-md-7">
                            <div class="d-flex align-items-center gap-2 flex-wrap mb-1">
                                <h2 class="h5 mb-0">#<%# Eval("MyOrderID") %> — <%#: Eval("MyCarName") %></h2>
                                <span class='<%# CarRentalDisplay.RentalStatusBadgeClass(Eval("MyRentalStatus")) %>'><%# GetStatus(Eval("MyRentalStatus")) %></span>
                                <span class='<%# CarRentalDisplay.PaymentStatusBadgeClass(Eval("MyPaymentStatus")) %>'><%#: CarRentalDisplay.PaymentStatus(Eval("MyPaymentStatus")) %></span>
                            </div>
                            <div>תאריכים: <%# Eval("MyRentalStartDate", "{0:dd/MM/yyyy}") %> – <%# Eval("MyRentalEndDate", "{0:dd/MM/yyyy}") %></div>
                            <div>סה״כ: <strong>₪<%# Eval("MyTotalPrice", "{0:0.00}") %></strong></div>
                            <asp:Literal ID="litTxInfo" runat="server" Visible="false" />
                        </div>
                        <div class="col-md-5 d-flex gap-2 flex-wrap justify-content-md-end">
                            <asp:HyperLink ID="lnkPayNow" runat="server" CssClass="btn btn-primary" Visible="false">שלם עכשיו</asp:HyperLink>
                            <asp:HyperLink ID="lnkReceipt" runat="server" CssClass="btn btn-success" Visible="false">אישור תשלום</asp:HyperLink>
                            <asp:HyperLink ID="lnkDetails" runat="server" CssClass="btn btn-outline-secondary" NavigateUrl='<%# "ReservationDetails.aspx?orderId=" + Eval("MyOrderID") %>'>פרטי הזמנה</asp:HyperLink>
                            <asp:LinkButton ID="btnCancel" runat="server" CssClass="btn btn-outline-warning" CommandName="CancelRental" CommandArgument='<%# Eval("MyOrderID") %>'>ביטול / בקשת ביטול</asp:LinkButton>
                            <asp:HyperLink ID="lnkReview" runat="server" CssClass="btn btn-outline-info" Visible="false">כתיבת ביקורת</asp:HyperLink>
                        </div>
                    </div>
                </article>
            </ItemTemplate>
        </asp:Repeater>
    </main>
</asp:Content>
