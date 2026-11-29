<%@ Page Title="תשלום להזמנה" Language="C#" MasterPageFile="~/MasterPageVisitor.master" AutoEventWireup="true" CodeFile="RentalCheckout.aspx.cs" Inherits="RentalCheckout" %>

<asp:Content ID="CheckoutContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <main class="container py-4" dir="rtl">
        <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
            <div>
                <h1 class="mb-1">תשלום עבור הזמנת רכב</h1>
                <p class="text-secondary mb-0">תשלום מאובטח עבור הזמנת הרכב.</p>
            </div>
            <a href="MyOrders.aspx" class="btn btn-outline-secondary">חזרה להזמנות שלי</a>
        </div>

        <div class="alert alert-info d-flex align-items-center gap-2 mb-4" role="note">
            <i class="fas fa-shield-alt"></i>
            <span><strong>תשלום מאובטח:</strong> פרטי הכרטיס אינם נשמרים במאגר הנתונים.</span>
        </div>

        <asp:Panel ID="pnlCreatedNotice" runat="server" Visible="false" CssClass="alert alert-success mb-4">
            בקשת ההשכרה <strong>#<asp:Literal ID="litCreatedOrderId" runat="server" /></strong> נוצרה בהצלחה! השלימו את התשלום כדי להשלים את ההזמנה.
        </asp:Panel>

        <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger mb-4" role="alert">
            <asp:Literal ID="litError" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlBlocked" runat="server" Visible="false" CssClass="card p-4 mb-4 border-secondary">
            <h2 class="h5 mb-2">לא ניתן להמשיך לתשלום עבור הזמנה זו</h2>
            <p class="mb-3"><asp:Literal ID="litBlockedReason" runat="server" /></p>
            <div class="d-flex gap-2 flex-wrap">
                <asp:HyperLink ID="lnkViewReceipt" runat="server" Visible="false" CssClass="btn btn-success">צפייה באישור התשלום</asp:HyperLink>
                <asp:HyperLink ID="lnkOrderDetailsBlocked" runat="server" CssClass="btn btn-primary">צפייה בפרטי ההזמנה</asp:HyperLink>
                <a href="MyOrders.aspx" class="btn btn-outline-secondary">חזרה להזמנות שלי</a>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlCheckout" runat="server" Visible="false">
            <div class="row g-4">
                <div class="col-lg-7">
                    <div class="card p-4 border-secondary mb-4">
                        <h2 class="h4 mb-3">1. בחירת אמצעי תשלום</h2>

                        <div class="mb-3">
                            <label class="form-label fw-bold" for="<%= ddlPaymentMethod.ClientID %>">אמצעי תשלום</label>
                            <asp:DropDownList ID="ddlPaymentMethod" runat="server" CssClass="form-select" onchange="toggleCardFields()">
                                <asp:ListItem Text="כרטיס אשראי" Value="CreditCard" />
                                <asp:ListItem Text="כרטיס דביט" Value="DebitCard" />
                                <asp:ListItem Text="ארנק דיגיטלי" Value="DigitalWallet" />
                            </asp:DropDownList>
                        </div>

                        <div id="testCardPresets" class="p-3 rounded mb-3" style="background:#f8fafc;border:1px solid #d9e0e7;">
                            <div class="fw-bold small mb-2">בחירה מהירה של אמצעי תשלום:</div>
                            <div class="d-flex gap-2 flex-wrap">
                                <button type="button" class="btn btn-sm btn-success" onclick="fillTestCard('4000000000000001', 'Success')">כרטיס מאושר (•••• 0001)</button>
                                <button type="button" class="btn btn-sm btn-danger" onclick="fillTestCard('4000000000000002', 'Declined')">כרטיס נדחה (•••• 0002)</button>
                                <button type="button" class="btn btn-sm btn-outline-secondary" onclick="fillTestCard('4000000000000003', 'Error')">שגיאת סליקה (•••• 0003)</button>
                            </div>
                        </div>

                        <div class="mb-3">
                            <label class="form-label fw-bold" for="<%= txtHolderName.ClientID %>">שם בעל הכרטיס / החשבון</label>
                            <asp:TextBox ID="txtHolderName" runat="server" CssClass="form-control" MaxLength="100" placeholder="ישראל ישראלי" />
                            <asp:RequiredFieldValidator ID="rfvHolderName" runat="server" ControlToValidate="txtHolderName" Display="Dynamic" CssClass="text-danger small" ErrorMessage="יש להזין שם בעל אמצעי התשלום." ValidationGroup="Checkout" />
                        </div>

                        <div id="cardFieldsSection">
                            <div class="mb-3">
                                <label class="form-label fw-bold" for="<%= txtCardNumber.ClientID %>">מספר כרטיס (16 ספרות)</label>
                                <asp:TextBox ID="txtCardNumber" runat="server" CssClass="form-control" MaxLength="19" placeholder="4000 0000 0000 0001" autocomplete="off" />
                                <small class="text-secondary d-block mt-1">נשמרות 4 ספרות אחרונות בלבד לצורך אסמכתא.</small>
                            </div>

                            <div class="row g-3 mb-3">
                                <div class="col-sm-4">
                                    <label class="form-label fw-bold" for="<%= ddlExpiryMonth.ClientID %>">חודש תפוגה</label>
                                    <asp:DropDownList ID="ddlExpiryMonth" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="חודש" Value="" />
                                        <asp:ListItem Text="01" Value="1" />
                                        <asp:ListItem Text="02" Value="2" />
                                        <asp:ListItem Text="03" Value="3" />
                                        <asp:ListItem Text="04" Value="4" />
                                        <asp:ListItem Text="05" Value="5" />
                                        <asp:ListItem Text="06" Value="6" />
                                        <asp:ListItem Text="07" Value="7" />
                                        <asp:ListItem Text="08" Value="8" />
                                        <asp:ListItem Text="09" Value="9" />
                                        <asp:ListItem Text="10" Value="10" />
                                        <asp:ListItem Text="11" Value="11" />
                                        <asp:ListItem Text="12" Value="12" />
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-4">
                                    <label class="form-label fw-bold" for="<%= ddlExpiryYear.ClientID %>">שנת תפוגה</label>
                                    <asp:DropDownList ID="ddlExpiryYear" runat="server" CssClass="form-select" />
                                </div>
                                <div class="col-sm-4">
                                    <label class="form-label fw-bold" for="<%= txtCvv.ClientID %>">קוד אבטחה (CVV)</label>
                                    <asp:TextBox ID="txtCvv" runat="server" CssClass="form-control" MaxLength="4" placeholder="123" autocomplete="off" />
                                </div>
                            </div>
                        </div>

                        <div class="mb-4">
                            <label class="form-label fw-bold" for="<%= ddlPaymentOutcome.ClientID %>">תוצאת תשלום</label>
                            <asp:DropDownList ID="ddlPaymentOutcome" runat="server" CssClass="form-select">
                                <asp:ListItem Text="תשלום מוצלח (Completed)" Value="Success" />
                                <asp:ListItem Text="דחיית תשלום (Failed - Declined)" Value="Declined" />
                                <asp:ListItem Text="שגיאת עיבוד (Failed - Error)" Value="Error" />
                            </asp:DropDownList>
                        </div>

                        <asp:Button ID="btnPay" runat="server" Text="ביצוע תשלום" CssClass="btn btn-primary w-100 py-3 fs-5" ValidationGroup="Checkout" OnClick="btnPay_Click" />
                    </div>

                    <asp:Panel ID="pnlAttemptHistory" runat="server" Visible="false" class="card p-4 border-secondary">
                        <h3 class="h5 mb-3">ניסיונות תשלום קודמים להזמנה זו</h3>
                        <div class="table-responsive">
                            <table class="table table-sm mb-0">
                                <thead>
                                    <tr>
                                        <th>מזהה עסקה</th>
                                        <th>תאריך</th>
                                        <th>אמצעי</th>
                                        <th>סטטוס</th>
                                        <th>סכום</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptAttempts" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td><code><%#: Eval("MyTransactionID") %></code></td>
                                                <td><%# Eval("MyTransactionDate", "{0:dd/MM/yyyy HH:mm}") %></td>
                                                <td><%#: CarRentalDisplay.PaymentMethod(Eval("MyPaymentMethod")) %></td>
                                                <td><span class='<%# CarRentalDisplay.PaymentStatusBadgeClass(Eval("MyPaymentStatus")) %>'><%#: CarRentalDisplay.PaymentStatus(Eval("MyPaymentStatus")) %></span></td>
                                                <td>₪<%# Eval("MyAmount", "{0:0.00}") %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                        </div>
                    </asp:Panel>
                </div>

                <div class="col-lg-5">
                    <div class="card p-4 border-secondary">
                        <h2 class="h4 mb-3">2. סיכום הזמנה ותשלום</h2>

                        <div class="d-flex gap-3 align-items-center mb-3 pb-3 border-bottom">
                            <asp:Image ID="imgCar" runat="server" CssClass="rounded" Style="width:110px;height:76px;object-fit:contain;background:#f1f5f9;" AlternateText="תמונת רכב" />
                            <div>
                                <div class="fw-bold fs-5"><asp:Literal ID="litCarName" runat="server" /></div>
                                <div class="small text-secondary"><asp:Literal ID="litCarMeta" runat="server" /></div>
                                <div class="small text-secondary"><asp:Literal ID="litBranch" runat="server" /></div>
                            </div>
                        </div>

                        <dl class="row mb-3 pb-3 border-bottom">
                            <dt class="col-5">מספר הזמנה</dt><dd class="col-7 fw-bold">#<asp:Literal ID="litOrderId" runat="server" /></dd>
                            <dt class="col-5">לקוח</dt><dd class="col-7"><asp:Literal ID="litCustomer" runat="server" /></dd>
                            <dt class="col-5">איסוף</dt><dd class="col-7"><asp:Literal ID="litStartDate" runat="server" /></dd>
                            <dt class="col-5">החזרה</dt><dd class="col-7"><asp:Literal ID="litEndDate" runat="server" /></dd>
                            <dt class="col-5">משך השכרה</dt><dd class="col-7"><asp:Literal ID="litDays" runat="server" /> ימים</dd>
                            <dt class="col-5">סטטוס הזמנה</dt><dd class="col-7"><asp:Label ID="lblRentalStatus" runat="server" /></dd>
                            <dt class="col-5">סטטוס תשלום</dt><dd class="col-7"><asp:Label ID="lblPaymentStatus" runat="server" /></dd>
                        </dl>

                        <div class="d-flex justify-content-between mb-2">
                            <span>מחיר יומי × <asp:Literal ID="litDaysCalc" runat="server" /> ימים</span>
                            <span>₪<asp:Literal ID="litSubtotal" runat="server" /></span>
                        </div>
                        <div class="d-flex justify-content-between mb-2 text-secondary">
                            <span>עמלת סליקה</span>
                            <span>₪0.00</span>
                        </div>
                        <hr />
                        <div class="d-flex justify-content-between align-items-center fs-5 fw-bold">
                            <span>סה״כ לתשלום</span>
                            <span>₪<asp:Literal ID="litTotalAmount" runat="server" /></span>
                        </div>
                        <p class="small text-secondary mt-2 mb-0">הסכום מחושב ומאומת בשרת בלבד בהתאם לתעריף הרכב ומספר ימי ההשכרה.</p>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </main>

    <script>
        function toggleCardFields() {
            var ddl = document.getElementById('<%= ddlPaymentMethod.ClientID %>');
            var cardSection = document.getElementById('cardFieldsSection');
            var presets = document.getElementById('testCardPresets');
            if (!ddl || !cardSection) return;
            var isCard = ddl.value === 'CreditCard' || ddl.value === 'DebitCard';
            cardSection.style.display = isCard ? '' : 'none';
            if (presets) presets.style.display = isCard ? '' : 'none';
        }

        function fillTestCard(cardNumber, outcome) {
            var methodDdl = document.getElementById('<%= ddlPaymentMethod.ClientID %>');
            if (methodDdl && methodDdl.value === 'DigitalWallet') {
                methodDdl.value = 'CreditCard';
                toggleCardFields();
            }
            var holder = document.getElementById('<%= txtHolderName.ClientID %>');
            var card = document.getElementById('<%= txtCardNumber.ClientID %>');
            var month = document.getElementById('<%= ddlExpiryMonth.ClientID %>');
            var year = document.getElementById('<%= ddlExpiryYear.ClientID %>');
            var cvv = document.getElementById('<%= txtCvv.ClientID %>');
            var outcomeDdl = document.getElementById('<%= ddlPaymentOutcome.ClientID %>');

            if (holder && !holder.value.trim()) holder.value = 'ישראל ישראלי';
            if (card) card.value = cardNumber;
            if (month) month.value = '12';
            if (year && year.options.length > 1) year.selectedIndex = Math.min(2, year.options.length - 1);
            if (cvv) cvv.value = '123';
            if (outcomeDdl) outcomeDdl.value = outcome;
        }

        document.addEventListener('DOMContentLoaded', toggleCardFields);
    </script>
</asp:Content>
