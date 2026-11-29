using System;
using System.Globalization;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BusinessModelCarRental;

public partial class RentalCheckout : Page
{
    private string username;
    private int orderID;

    protected void Page_Load(object sender, EventArgs e)
    {
        username = Convert.ToString(Session["username"] ?? Session["Username"]);
        if (string.IsNullOrWhiteSpace(username))
        {
            Response.Redirect("SignInVisitor.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (!int.TryParse(Request.QueryString["orderId"], out orderID) || orderID <= 0)
        {
            ShowFatalError("מזהה ההזמנה אינו תקין או חסר.");
            return;
        }

        if (!IsPostBack)
        {
            PopulateExpiryYears();
            if (Request.QueryString["created"] == "1")
            {
                pnlCreatedNotice.Visible = true;
                litCreatedOrderId.Text = orderID.ToString(CultureInfo.InvariantCulture);
            }
            LoadCheckout();
        }
    }

    private void PopulateExpiryYears()
    {
        ddlExpiryYear.Items.Clear();
        ddlExpiryYear.Items.Add(new ListItem("שנה", string.Empty));
        int currentYear = DateTime.Today.Year;
        for (int year = currentYear; year <= currentYear + 10; year++)
            ddlExpiryYear.Items.Add(new ListItem(year.ToString(CultureInfo.InvariantCulture), year.ToString(CultureInfo.InvariantCulture)));
    }

    private void LoadCheckout()
    {
        pnlError.Visible = false;
        pnlBlocked.Visible = false;
        pnlCheckout.Visible = false;

        try
        {
            CheckoutContext context;
            using (var service = new CarRentalServiceClient())
                context = service.GetCheckoutContext(orderID, username, false);

            if (context == null || context.MyOrder == null || context.MyCar == null)
            {
                ShowFatalError("ההזמנה המבוקשת לא נמצאה או שאין לך הרשאה לצפות בה.");
                return;
            }

            BindSummary(context);

            if (!context.MyCanPay)
            {
                pnlBlocked.Visible = true;
                litBlockedReason.Text = HttpUtility.HtmlEncode(context.MyBlockedReason);
                lnkOrderDetailsBlocked.NavigateUrl = "ReservationDetails.aspx?orderId=" + orderID;
                if (context.MyIsPaid && context.MyLatestPayment != null)
                {
                    lnkViewReceipt.Visible = true;
                    lnkViewReceipt.NavigateUrl = "PaymentConfirmation.aspx?txId=" + HttpUtility.UrlEncode(context.MyLatestPayment.MyTransactionID) + "&orderId=" + orderID;
                }
                return;
            }

            pnlCheckout.Visible = true;
            if (string.IsNullOrWhiteSpace(txtHolderName.Text) && context.MyCustomer != null)
            {
                string fullName = ((context.MyCustomer.MyFirstName ?? string.Empty) + " " + (context.MyCustomer.MyLastName ?? string.Empty)).Trim();
                txtHolderName.Text = string.IsNullOrWhiteSpace(fullName) ? context.MyCustomer.MyUsername : fullName;
            }
        }
        catch (CommunicationException ex)
        {
            ShowFatalError("טעינת עמוד התשלום נכשלה: " + HttpUtility.HtmlEncode(ex.Message));
        }
        catch (TimeoutException ex)
        {
            ShowFatalError("החיבור לשירות חרג מזמן ההמתנה: " + HttpUtility.HtmlEncode(ex.Message));
        }
    }

    private void BindSummary(CheckoutContext context)
    {
        Order order = context.MyOrder;
        Car car = context.MyCar;

        imgCar.ImageUrl = GetImageUrl(car.MyPicture);
        litCarName.Text = HttpUtility.HtmlEncode((car.MyManufacturer + " " + car.MyModelName).Trim());
        litCarMeta.Text = HttpUtility.HtmlEncode((car.MyYear > 0 ? car.MyYear + " · " : string.Empty) + CarRentalDisplay.VehicleCategory(car.MyCarCategory));
        litBranch.Text = string.IsNullOrWhiteSpace(car.MyBranchName) ? "ללא שיוך לסניף" : HttpUtility.HtmlEncode(car.MyBranchName + " — " + car.MyBranchCity);

        litOrderId.Text = order.MyOrderID.ToString(CultureInfo.InvariantCulture);
        if (context.MyCustomer != null)
        {
            string fullName = ((context.MyCustomer.MyFirstName ?? string.Empty) + " " + (context.MyCustomer.MyLastName ?? string.Empty)).Trim();
            litCustomer.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(fullName) ? context.MyCustomer.MyUsername : fullName + " (" + context.MyCustomer.MyEmail + ")");
        }
        else
        {
            litCustomer.Text = HttpUtility.HtmlEncode(order.MyUsername);
        }

        litStartDate.Text = order.MyRentalStartDate.HasValue ? order.MyRentalStartDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : "-";
        litEndDate.Text = order.MyRentalEndDate.HasValue ? order.MyRentalEndDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : "-";
        litDays.Text = context.MyRentalDays.ToString(CultureInfo.InvariantCulture);
        litDaysCalc.Text = context.MyRentalDays.ToString(CultureInfo.InvariantCulture);

        lblRentalStatus.Text = CarRentalDisplay.RentalStatus(order.MyRentalStatus);
        lblRentalStatus.CssClass = CarRentalDisplay.RentalStatusBadgeClass(order.MyRentalStatus);

        lblPaymentStatus.Text = CarRentalDisplay.PaymentStatus(order.MyPaymentStatus);
        lblPaymentStatus.CssClass = CarRentalDisplay.PaymentStatusBadgeClass(order.MyPaymentStatus);

        litSubtotal.Text = context.MyExpectedAmount.ToString("0.00", CultureInfo.InvariantCulture);
        litTotalAmount.Text = context.MyExpectedAmount.ToString("0.00", CultureInfo.InvariantCulture);

        if (context.MyPaymentHistory != null && context.MyPaymentHistory.Length > 0)
        {
            pnlAttemptHistory.Visible = true;
            rptAttempts.DataSource = context.MyPaymentHistory;
            rptAttempts.DataBind();
        }
        else
        {
            pnlAttemptHistory.Visible = false;
        }
    }

    protected void btnPay_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        pnlError.Visible = false;
        string method = ddlPaymentMethod.SelectedValue;
        int? expMonth = null;
        int? expYear = null;

        if (method == "CreditCard" || method == "DebitCard")
        {
            int m, y;
            if (!int.TryParse(ddlExpiryMonth.SelectedValue, out m) || !int.TryParse(ddlExpiryYear.SelectedValue, out y))
            {
                ShowCheckoutError("יש לבחור חודש ושנת תפוגה תקינים עבור הכרטיס.");
                LoadCheckoutPreserveError();
                return;
            }
            expMonth = m;
            expYear = y;
        }

        var request = new PaymentRequest
        {
            MyOrderID = orderID,
            MyUsername = username,
            MyPaymentMethod = method,
            MyCardHolderName = txtHolderName.Text.Trim(),
            MyCardNumber = txtCardNumber.Text.Trim(),
            MyExpiryMonth = expMonth,
            MyExpiryYear = expYear,
            MySecurityCode = txtCvv.Text.Trim(),
            MyPaymentOutcome = ddlPaymentOutcome.SelectedValue
        };

        try
        {
            PaymentResult result;
            using (var service = new CarRentalServiceClient())
                result = service.ProcessPayment(request);

            // Clear transient card inputs from memory/UI
            txtCardNumber.Text = string.Empty;
            txtCvv.Text = string.Empty;

            if (result != null && result.MySuccess && result.MyPayment != null)
            {
                Response.Redirect("PaymentConfirmation.aspx?txId=" + HttpUtility.UrlEncode(result.MyPayment.MyTransactionID) + "&orderId=" + orderID, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string errorMessage = result != null && !string.IsNullOrWhiteSpace(result.MyMessage)
                ? result.MyMessage
                : "התשלום נכשל. אנא בדקו את הנתונים ונסו שוב.";

            if (result != null && result.MyPayment != null && !string.IsNullOrWhiteSpace(result.MyPayment.MyTransactionID))
                errorMessage += " (מזהה ניסיון: " + result.MyPayment.MyTransactionID + ")";

            LoadCheckout();
            ShowCheckoutError(errorMessage);
        }
        catch (CommunicationException ex)
        {
            LoadCheckout();
            ShowCheckoutError("שגיאה בתקשורת עם שירות התשלומים: " + HttpUtility.HtmlEncode(ex.Message));
        }
        catch (TimeoutException ex)
        {
            LoadCheckout();
            ShowCheckoutError("עיבוד התשלום חרג מזמן ההמתנה: " + HttpUtility.HtmlEncode(ex.Message));
        }
    }

    private void LoadCheckoutPreserveError()
    {
        string existingError = litError.Text;
        LoadCheckout();
        if (!string.IsNullOrEmpty(existingError))
        {
            litError.Text = existingError;
            pnlError.Visible = true;
        }
    }

    private void ShowCheckoutError(string message)
    {
        litError.Text = HttpUtility.HtmlEncode(message);
        pnlError.Visible = true;
    }

    private void ShowFatalError(string message)
    {
        pnlError.Visible = true;
        litError.Text = HttpUtility.HtmlEncode(message);
        pnlCheckout.Visible = false;
        pnlBlocked.Visible = false;
    }

    private string GetImageUrl(string picture)
    {
        if (string.IsNullOrWhiteSpace(picture))
            return ResolveUrl("~/img/no-image.svg");
        if (picture.StartsWith("data:image", StringComparison.OrdinalIgnoreCase) || picture.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || picture.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return picture;
        if (picture.StartsWith("~/", StringComparison.Ordinal))
            return ResolveUrl(picture);
        return "data:image/jpeg;base64," + picture;
    }
}
