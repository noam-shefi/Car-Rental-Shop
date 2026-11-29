<%@ Page Title="ניהול תשלומים" Language="C#" MasterPageFile="~/MasterPageVisitor.master" AutoEventWireup="true" CodeFile="ManagePayments.aspx.cs" Inherits="ManagePayments" %>

<asp:Content ID="ManagePaymentsContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <main class="container py-4" dir="rtl">
        <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
            <div>
                <h1 class="mb-1">ניהול תשלומים ועסקאות</h1>
                <p class="text-secondary mb-0">צפייה, חיפוש, סינון וביצוע החזרים כספיים עבור תשלומי השכרת רכב.</p>
            </div>
            <a href="ManageOrders.aspx" class="btn btn-outline-secondary">חזרה לניהול הזמנות</a>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert mb-4">
            <asp:Literal ID="litAlert" runat="server" />
        </asp:Panel>

        <div class="row g-3 mb-4">
            <div class="col-sm-6 col-lg-3">
                <div class="card p-3 border-secondary">
                    <div class="small text-secondary">הכנסות (Completed)</div>
                    <div class="fs-4 fw-bold">₪<asp:Literal ID="litTotalRevenue" runat="server" Text="0.00" /></div>
                </div>
            </div>
            <div class="col-sm-6 col-lg-3">
                <div class="card p-3 border-secondary">
                    <div class="small text-secondary">עסקאות שהושלמו</div>
                    <div class="fs-4 fw-bold"><asp:Literal ID="litCompletedCount" runat="server" Text="0" /></div>
                </div>
            </div>
            <div class="col-sm-6 col-lg-3">
                <div class="card p-3 border-secondary">
                    <div class="small text-secondary">עסקאות שנכשלו</div>
                    <div class="fs-4 fw-bold"><asp:Literal ID="litFailedCount" runat="server" Text="0" /></div>
                </div>
            </div>
            <div class="col-sm-6 col-lg-3">
                <div class="card p-3 border-secondary">
                    <div class="small text-secondary">עסקאות שזוכו (Refunded)</div>
                    <div class="fs-4 fw-bold"><asp:Literal ID="litRefundedCount" runat="server" Text="0" /></div>
                </div>
            </div>
        </div>

        <div class="card p-3 border-secondary mb-4">
            <div class="row g-2 align-items-end">
                <div class="col-lg-4">
                    <label class="form-label" for="<%= txtSearch.ClientID %>">חיפוש (מזהה עסקה / הזמנה / לקוח / אסמכתא)</label>
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="לדוגמה: TXN- או שם משתמש או מספר הזמנה" />
                </div>
                <div class="col-lg-2">
                    <label class="form-label" for="<%= ddlStatus.ClientID %>">סטטוס תשלום</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                        <asp:ListItem Text="הכל" Value="All" />
                        <asp:ListItem Text="הושלם (Completed)" Value="Completed" />
                        <asp:ListItem Text="ממתין (Pending)" Value="Pending" />
                        <asp:ListItem Text="נכשל (Failed)" Value="Failed" />
                        <asp:ListItem Text="הוחזר (Refunded)" Value="Refunded" />
                    </asp:DropDownList>
                </div>
                <div class="col-lg-2">
                    <label class="form-label" for="<%= txtFromDate.ClientID %>">מתאריך</label>
                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="col-lg-2">
                    <label class="form-label" for="<%= txtToDate.ClientID %>">עד תאריך</label>
                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="col-lg-2 d-flex gap-2">
                    <asp:Button ID="btnFilter" runat="server" Text="סינון" CssClass="btn btn-primary flex-grow-1" OnClick="btnFilter_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="איפוס" CssClass="btn btn-outline-secondary" OnClick="btnReset_Click" />
                </div>
            </div>
        </div>

        <asp:Panel ID="pnlTransactionDetail" runat="server" Visible="false" CssClass="card p-4 border-secondary mb-4">
            <div class="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-3 pb-2 border-bottom">
                <div>
                    <h2 class="h4 mb-1">פירוט עסקה: <code><asp:Literal ID="litDetailTxId" runat="server" /></code></h2>
                    <div class="small text-secondary">תצוגת מנהל מלאה (נתונים רגישים אינם נשמרים לעולם)</div>
                </div>
                <asp:Button ID="btnCloseDetail" runat="server" Text="סגירת פירוט" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnCloseDetail_Click" />
            </div>

            <div class="row g-4">
                <div class="col-md-6">
                    <dl class="row mb-0">
                        <dt class="col-5">מזהה עסקה</dt><dd class="col-7"><code><asp:Literal ID="litDetailTxIdVal" runat="server" /></code></dd>
                        <dt class="col-5">מזהה הזמנה</dt><dd class="col-7">#<asp:HyperLink ID="lnkDetailOrder" runat="server" /></dd>
                        <dt class="col-5">סטטוס תשלום</dt><dd class="col-7"><asp:Label ID="lblDetailStatus" runat="server" /></dd>
                        <dt class="col-5">סכום</dt><dd class="col-7 fw-bold">₪<asp:Literal ID="litDetailAmount" runat="server" /></dd>
                        <dt class="col-5">אמצעי תשלום</dt><dd class="col-7"><asp:Literal ID="litDetailMethod" runat="server" /></dd>
                        <dt class="col-5">אסמכתא</dt><dd class="col-7"><code><asp:Literal ID="litDetailReference" runat="server" /></code></dd>
                        <dt class="col-5">תאריך עסקה</dt><dd class="col-7"><asp:Literal ID="litDetailDate" runat="server" /></dd>
                    </dl>
                </div>
                <div class="col-md-6">
                    <dl class="row mb-0">
                        <dt class="col-5">שם משתמש</dt><dd class="col-7"><asp:Literal ID="litDetailUsername" runat="server" /></dd>
                        <dt class="col-5">שם הלקוח</dt><dd class="col-7"><asp:Literal ID="litDetailFullName" runat="server" /></dd>
                        <dt class="col-5">דוא״ל לקוח</dt><dd class="col-7"><asp:Literal ID="litDetailEmail" runat="server" /></dd>
                        <dt class="col-5">רכב</dt><dd class="col-7"><asp:Literal ID="litDetailCar" runat="server" /></dd>
                        <dt class="col-5">תאריכי השכרה</dt><dd class="col-7"><asp:Literal ID="litDetailRentalDates" runat="server" /></dd>
                        <dt class="col-5">סטטוס הזמנה</dt><dd class="col-7"><asp:Literal ID="litDetailRentalStatus" runat="server" /></dd>
                        <dt class="col-5">הערת מערכת</dt><dd class="col-7"><asp:Literal ID="litDetailNote" runat="server" /></dd>
                        <asp:PlaceHolder ID="phDetailRefund" runat="server" Visible="false">
                            <dt class="col-5">תאריך החזר</dt><dd class="col-7"><asp:Literal ID="litDetailRefundDate" runat="server" /></dd>
                            <dt class="col-5">זוכה על ידי</dt><dd class="col-7"><asp:Literal ID="litDetailRefundBy" runat="server" /></dd>
                        </asp:PlaceHolder>
                    </dl>
                </div>
            </div>

            <asp:Panel ID="pnlRefundAction" runat="server" Visible="false" CssClass="mt-4 pt-3 border-top">
                <h3 class="h6 mb-2">ביצוע החזר כספי</h3>
                <div class="row g-2 align-items-center">
                    <div class="col-md-8">
                        <asp:TextBox ID="txtRefundReason" runat="server" CssClass="form-control" MaxLength="200" placeholder="סיבת ההחזר (לדוגמה: ביטול הזמנה באישור מנהל)" />
                    </div>
                    <div class="col-md-4">
                        <asp:Button ID="btnRefundSelected" runat="server" Text="ביצוע החזר כספי" CssClass="btn btn-danger w-100" OnClick="btnRefundSelected_Click" OnClientClick="return confirm('האם לסמן עסקה זו כמוחזרת (Refunded)?');" />
                    </div>
                </div>
            </asp:Panel>
        </asp:Panel>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="alert alert-secondary">
            לא נמצאו עסקאות התואמות את תנאי החיפוש והסינון.
        </asp:Panel>

        <asp:Panel ID="pnlTable" runat="server" Visible="false" CssClass="card p-3 border-secondary">
            <div class="table-responsive">
                <table class="table align-middle mb-0">
                    <thead>
                        <tr>
                            <th>מזהה עסקה</th>
                            <th>הזמנה</th>
                            <th>לקוח</th>
                            <th>סכום</th>
                            <th>אמצעי תשלום</th>
                            <th>סטטוס</th>
                            <th>תאריך</th>
                            <th>פעולות</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptPayments" runat="server" OnItemCommand="rptPayments_ItemCommand" OnItemDataBound="rptPayments_ItemDataBound">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <code><%#: Eval("MyTransactionID") %></code>
                                        <div class="small text-secondary"><%#: Eval("MyCarName") %></div>
                                    </td>
                                    <td>#<a href='<%# "ReservationDetails.aspx?orderId=" + Eval("MyOrderID") %>'><%# Eval("MyOrderID") %></a></td>
                                    <td>
                                        <div class="fw-bold"><%#: Eval("MyCustomerFullName") %></div>
                                        <div class="small text-secondary"><%#: Eval("MyUsername") %> · <%#: Eval("MyCustomerEmail") %></div>
                                    </td>
                                    <td class="fw-bold">₪<%# Eval("MyAmount", "{0:0.00}") %></td>
                                    <td>
                                        <%#: CarRentalDisplay.PaymentMethod(Eval("MyPaymentMethod")) %>
                                        <div class="small text-secondary"><code><%#: Eval("MyTransactionReference") %></code></div>
                                    </td>
                                    <td><span class='<%# CarRentalDisplay.PaymentStatusBadgeClass(Eval("MyPaymentStatus")) %>'><%#: CarRentalDisplay.PaymentStatus(Eval("MyPaymentStatus")) %></span></td>
                                    <td><%# Eval("MyTransactionDate", "{0:dd/MM/yyyy HH:mm}") %></td>
                                    <td>
                                        <div class="d-flex gap-2 flex-wrap">
                                            <asp:LinkButton ID="btnDetails" runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="ViewDetail" CommandArgument='<%# Eval("MyTransactionID") %>'>פרטים</asp:LinkButton>
                                            <asp:LinkButton ID="btnQuickRefund" runat="server" CssClass="btn btn-sm btn-danger" CommandName="QuickRefund" CommandArgument='<%# Eval("MyTransactionID") %>' OnClientClick="return confirm('לסמן עסקה זו כמוחזרת (Refunded)?');">החזר כספי</asp:LinkButton>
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
