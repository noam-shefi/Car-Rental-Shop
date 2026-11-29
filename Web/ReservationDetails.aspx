<%@ Page Title="פרטי הזמנה ותשלום" Language="C#" MasterPageFile="~/MasterPageVisitor.master" AutoEventWireup="true" CodeFile="ReservationDetails.aspx.cs" Inherits="ReservationDetails" %>

<asp:Content ID="ReservationDetailsContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <main class="container py-4" dir="rtl">
        <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
            <h1 class="mb-0">פרטי הזמנה ותשלום</h1>
            <div class="d-flex gap-2">
                <a href="MyOrders.aspx" class="btn btn-outline-secondary">ההזמנות שלי</a>
                <a href="PaymentHistory.aspx" class="btn btn-outline-secondary">היסטוריית תשלומים</a>
            </div>
        </div>

        <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger mb-4">
            <asp:Literal ID="litError" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success mb-4">
            <asp:Literal ID="litSuccess" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlDetails" runat="server" Visible="false">
            <div class="row g-4 mb-4">
                <div class="col-lg-7">
                    <div class="card p-4 border-secondary h-100">
                        <div class="d-flex gap-3 align-items-center mb-4 pb-3 border-bottom">
                            <asp:Image ID="imgCar" runat="server" CssClass="rounded" Style="width:130px;height:88px;object-fit:contain;background:#f1f5f9;" AlternateText="תמונת רכב" />
                            <div>
                                <h2 class="h4 mb-1"><asp:Literal ID="litCarName" runat="server" /></h2>
                                <div class="small text-secondary"><asp:Literal ID="litCarMeta" runat="server" /></div>
                                <div class="small text-secondary"><asp:Literal ID="litBranch" runat="server" /></div>
                            </div>
                        </div>

                        <dl class="row mb-0">
                            <dt class="col-4">מספר הזמנה</dt><dd class="col-8 fw-bold">#<asp:Literal ID="litOrderId" runat="server" /></dd>
                            <dt class="col-4">לקוח</dt><dd class="col-8"><asp:Literal ID="litCustomer" runat="server" /></dd>
                            <dt class="col-4">תאריך יצירה</dt><dd class="col-8"><asp:Literal ID="litOrderDate" runat="server" /></dd>
                            <dt class="col-4">תאריכי השכרה</dt><dd class="col-8"><asp:Literal ID="litDates" runat="server" /> (<asp:Literal ID="litDays" runat="server" /> ימים)</dd>
                            <dt class="col-4">סטטוס הזמנה</dt><dd class="col-8"><asp:Label ID="lblRentalStatus" runat="server" /></dd>
                        </dl>
                    </div>
                </div>

                <div class="col-lg-5">
                    <div class="card p-4 border-secondary h-100 d-flex flex-column justify-content-between">
                        <div>
                            <h2 class="h4 mb-3">סיכום כספי ותשלום</h2>
                            <dl class="row mb-3">
                                <dt class="col-5">תעריף יומי</dt><dd class="col-7">₪<asp:Literal ID="litDailyRate" runat="server" /></dd>
                                <dt class="col-5">סה״כ להזמנה</dt><dd class="col-7 fw-bold fs-5">₪<asp:Literal ID="litTotalAmount" runat="server" /></dd>
                                <dt class="col-5">סטטוס תשלום</dt><dd class="col-7"><asp:Label ID="lblPaymentStatus" runat="server" /></dd>
                                <asp:PlaceHolder ID="phLatestTx" runat="server" Visible="false">
                                    <dt class="col-5">מזהה עסקה אחרונה</dt><dd class="col-7"><code><asp:Literal ID="litLatestTxId" runat="server" /></code></dd>
                                    <dt class="col-5">תאריך עסקה</dt><dd class="col-7"><asp:Literal ID="litLatestTxDate" runat="server" /></dd>
                                </asp:PlaceHolder>
                            </dl>
                        </div>

                        <div class="d-flex gap-2 flex-wrap pt-3 border-top">
                            <asp:HyperLink ID="lnkPayNow" runat="server" Visible="false" CssClass="btn btn-primary">שלם עכשיו</asp:HyperLink>
                            <asp:HyperLink ID="lnkReceipt" runat="server" Visible="false" CssClass="btn btn-success">צפייה בקבלה</asp:HyperLink>
                            <asp:LinkButton ID="btnCancelRental" runat="server" Visible="false" CssClass="btn btn-outline-warning" OnClick="btnCancelRental_Click">ביטול / בקשת ביטול</asp:LinkButton>
                            <asp:HyperLink ID="lnkReview" runat="server" Visible="false" CssClass="btn btn-outline-info">כתיבת ביקורת</asp:HyperLink>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card p-4 border-secondary">
                <h2 class="h5 mb-3">היסטוריית עסקאות להזמנה זו</h2>
                <asp:Panel ID="pnlNoPayments" runat="server" Visible="false" CssClass="text-secondary">עדיין לא בוצעו ניסיונות תשלום עבור הזמנה זו.</asp:Panel>
                <div class="table-responsive" id="tblPaymentsWrap" runat="server" visible="false">
                    <table class="table mb-0">
                        <thead>
                            <tr>
                                <th>מזהה עסקה</th>
                                <th>תאריך</th>
                                <th>אמצעי תשלום</th>
                                <th>אסמכתא</th>
                                <th>סכום</th>
                                <th>סטטוס</th>
                                <th>הערה</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptPayments" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><code><%#: Eval("MyTransactionID") %></code></td>
                                        <td><%# Eval("MyTransactionDate", "{0:dd/MM/yyyy HH:mm}") %></td>
                                        <td><%#: CarRentalDisplay.PaymentMethod(Eval("MyPaymentMethod")) %></td>
                                        <td><code><%#: Eval("MyTransactionReference") %></code></td>
                                        <td class="fw-bold">₪<%# Eval("MyAmount", "{0:0.00}") %></td>
                                        <td><span class='<%# CarRentalDisplay.PaymentStatusBadgeClass(Eval("MyPaymentStatus")) %>'><%#: CarRentalDisplay.PaymentStatus(Eval("MyPaymentStatus")) %></span></td>
                                        <td><%#: Eval("MyStatusNote") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </div>
        </asp:Panel>
    </main>
</asp:Content>
