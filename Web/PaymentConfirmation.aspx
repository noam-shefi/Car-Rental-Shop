<%@ Page Title="אישור תשלום" Language="C#" MasterPageFile="~/MasterPageVisitor.master" AutoEventWireup="true" CodeFile="PaymentConfirmation.aspx.cs" Inherits="PaymentConfirmation" %>

<asp:Content ID="ConfirmationContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <main class="container py-4" dir="rtl">
        <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger mb-4">
            <asp:Literal ID="litError" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlReceipt" runat="server" Visible="false" CssClass="card p-4 border-secondary mx-auto" Style="max-width: 820px;">
            <div class="d-flex justify-content-between align-items-start flex-wrap gap-3 pb-3 mb-4 border-bottom">
                <div>
                    <span id="statusBanner" runat="server" class="badge bg-success mb-2 px-3 py-2">התשלום אושר</span>
                    <h1 class="h3 mb-1"><asp:Literal ID="litHeading" runat="server" /></h1>
                    <p class="text-secondary mb-0">קבלה זו מתעדת עסקה שבוצעה במערכת השכרת הרכב.</p>
                </div>
                <div class="text-md-end">
                    <div class="small text-secondary">מזהה עסקה</div>
                    <div class="fw-bold font-monospace"><asp:Literal ID="litTransactionId" runat="server" /></div>
                </div>
            </div>

            <div class="row g-4 mb-4">
                <div class="col-md-6">
                    <h2 class="h5 mb-3">פרטי התשלום</h2>
                    <dl class="row mb-0">
                        <dt class="col-5">סטטוס תשלום</dt><dd class="col-7"><asp:Label ID="lblPaymentStatus" runat="server" /></dd>
                        <dt class="col-5">סכום ששולם</dt><dd class="col-7 fw-bold">₪<asp:Literal ID="litAmount" runat="server" /></dd>
                        <dt class="col-5">אמצעי תשלום</dt><dd class="col-7"><asp:Literal ID="litMethod" runat="server" /></dd>
                        <dt class="col-5">אסמכתא</dt><dd class="col-7"><code><asp:Literal ID="litReference" runat="server" /></code></dd>
                        <dt class="col-5">תאריך עסקה</dt><dd class="col-7"><asp:Literal ID="litTxDate" runat="server" /></dd>
                        <asp:PlaceHolder ID="phRefundInfo" runat="server" Visible="false">
                            <dt class="col-5">תאריך החזר</dt><dd class="col-7"><asp:Literal ID="litRefundDate" runat="server" /></dd>
                            <dt class="col-5">בוצע על ידי</dt><dd class="col-7"><asp:Literal ID="litRefundBy" runat="server" /></dd>
                        </asp:PlaceHolder>
                    </dl>
                </div>

                <div class="col-md-6">
                    <h2 class="h5 mb-3">פרטי ההזמנה</h2>
                    <dl class="row mb-0">
                        <dt class="col-5">מספר הזמנה</dt><dd class="col-7 fw-bold">#<asp:Literal ID="litOrderId" runat="server" /></dd>
                        <dt class="col-5">לקוח</dt><dd class="col-7"><asp:Literal ID="litCustomer" runat="server" /></dd>
                        <dt class="col-5">רכב</dt><dd class="col-7"><asp:Literal ID="litCarName" runat="server" /></dd>
                        <dt class="col-5">תקופת השכרה</dt><dd class="col-7"><asp:Literal ID="litDates" runat="server" /></dd>
                        <dt class="col-5">סטטוס הזמנה</dt><dd class="col-7"><asp:Label ID="lblRentalStatus" runat="server" /></dd>
                    </dl>
                </div>
            </div>

            <asp:Panel ID="pnlNote" runat="server" Visible="false" CssClass="alert alert-secondary mb-4">
                <strong>הערת מערכת:</strong> <asp:Literal ID="litStatusNote" runat="server" />
            </asp:Panel>

            <div class="d-flex gap-2 flex-wrap">
                <a href="MyOrders.aspx" class="btn btn-primary">להזמנות שלי</a>
                <asp:HyperLink ID="lnkDetails" runat="server" CssClass="btn btn-outline-secondary">פרטי הזמנה מלאים</asp:HyperLink>
                <a href="PaymentHistory.aspx" class="btn btn-outline-secondary">היסטוריית תשלומים</a>
                <button type="button" class="btn btn-outline-secondary" onclick="window.print();">הדפסת אישור</button>
                <a href="Cars.aspx" class="btn btn-outline-secondary ms-auto">חזרה לקטלוג הרכבים</a>
            </div>
        </asp:Panel>
    </main>
</asp:Content>
