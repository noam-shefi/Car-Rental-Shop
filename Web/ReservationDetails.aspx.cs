using System;
using System.Globalization;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using BusinessModelCarRental;

public partial class ReservationDetails : Page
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
            pnlError.Visible = true;
            litError.Text = "מזהה ההזמנה אינו תקין.";
            return;
        }

        if (!IsPostBack)
            BindDetails();
    }

    private void BindDetails()
    {
        pnlError.Visible = false;
        pnlDetails.Visible = false;

        try
        {
            bool isAdmin = false;
            using (var accountClient = new ServiceReference1.Service1Client("BasicHttpBinding_IService1"))
                isAdmin = accountClient.IsUserAdmin(username);

            CheckoutContext context;
            using (var service = new CarRentalServiceClient())
            {
                context = service.GetCheckoutContext(orderID, username, isAdmin);
                if (context == null || context.MyOrder == null || context.MyCar == null)
                {
                    pnlError.Visible = true;
                    litError.Text = "ההזמנה לא נמצאה או שאין לך הרשאה לצפות בה.";
                    return;
                }

                pnlDetails.Visible = true;
                Order order = context.MyOrder;
                Car car = context.MyCar;

                imgCar.ImageUrl = GetImageUrl(car.MyPicture);
                litCarName.Text = HttpUtility.HtmlEncode((car.MyManufacturer + " " + car.MyModelName).Trim());
                litCarMeta.Text = HttpUtility.HtmlEncode((car.MyYear > 0 ? car.MyYear + " · " : string.Empty) + CarRentalDisplay.VehicleCategory(car.MyCarCategory));
                litBranch.Text = string.IsNullOrWhiteSpace(car.MyBranchName) ? "ללא שיוך לסניף" : HttpUtility.HtmlEncode(car.MyBranchName + " — " + car.MyBranchCity);

                litOrderId.Text = order.MyOrderID.ToString(CultureInfo.InvariantCulture);
                litCustomer.Text = context.MyCustomer != null
                    ? HttpUtility.HtmlEncode(((context.MyCustomer.MyFirstName ?? string.Empty) + " " + (context.MyCustomer.MyLastName ?? string.Empty)).Trim() + " (" + context.MyCustomer.MyUsername + ")")
                    : HttpUtility.HtmlEncode(order.MyUsername);
                litOrderDate.Text = order.MyOrderDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                litDates.Text = (order.MyRentalStartDate.HasValue && order.MyRentalEndDate.HasValue)
                    ? order.MyRentalStartDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) + " – " + order.MyRentalEndDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                    : "-";
                litDays.Text = context.MyRentalDays.ToString(CultureInfo.InvariantCulture);
                litDailyRate.Text = car.MyPrice.ToString("0.00", CultureInfo.InvariantCulture);
                litTotalAmount.Text = context.MyExpectedAmount.ToString("0.00", CultureInfo.InvariantCulture);

                lblRentalStatus.Text = CarRentalDisplay.RentalStatus(order.MyRentalStatus);
                lblRentalStatus.CssClass = CarRentalDisplay.RentalStatusBadgeClass(order.MyRentalStatus);

                lblPaymentStatus.Text = CarRentalDisplay.PaymentStatus(order.MyPaymentStatus);
                lblPaymentStatus.CssClass = CarRentalDisplay.PaymentStatusBadgeClass(order.MyPaymentStatus);

                if (context.MyLatestPayment != null)
                {
                    phLatestTx.Visible = true;
                    litLatestTxId.Text = HttpUtility.HtmlEncode(context.MyLatestPayment.MyTransactionID);
                    litLatestTxDate.Text = context.MyLatestPayment.MyTransactionDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                }
                else
                {
                    phLatestTx.Visible = false;
                }

                bool isOwner = string.Equals(order.MyUsername, username, StringComparison.OrdinalIgnoreCase);
                lnkPayNow.Visible = isOwner && context.MyCanPay;
                lnkPayNow.NavigateUrl = "RentalCheckout.aspx?orderId=" + order.MyOrderID;
                lnkPayNow.Text = string.Equals(order.MyPaymentStatus, "Failed", StringComparison.OrdinalIgnoreCase)
                    ? "נסה לשלם שוב"
                    : "שלם עכשיו";

                bool hasReceipt = context.MyIsPaid || string.Equals(order.MyPaymentStatus, "Refunded", StringComparison.OrdinalIgnoreCase);
                lnkReceipt.Visible = hasReceipt;
                lnkReceipt.NavigateUrl = "PaymentConfirmation.aspx?orderId=" + order.MyOrderID;

                btnCancelRental.Visible = isOwner && (order.MyRentalStatus == "pending" || order.MyRentalStatus == "approved");
                lnkReview.Visible = isOwner && service.CanReviewRental(username, order.MyOrderID);
                lnkReview.NavigateUrl = "ReviewRental.aspx?orderId=" + order.MyOrderID;

                if (context.MyPaymentHistory != null && context.MyPaymentHistory.Length > 0)
                {
                    pnlNoPayments.Visible = false;
                    tblPaymentsWrap.Visible = true;
                    rptPayments.DataSource = context.MyPaymentHistory;
                    rptPayments.DataBind();
                }
                else
                {
                    pnlNoPayments.Visible = true;
                    tblPaymentsWrap.Visible = false;
                }
            }
        }
        catch (CommunicationException ex)
        {
            pnlError.Visible = true;
            litError.Text = "טעינת פרטי ההזמנה נכשלה: " + HttpUtility.HtmlEncode(ex.Message);
        }
        catch (TimeoutException ex)
        {
            pnlError.Visible = true;
            litError.Text = "טעינת פרטי ההזמנה חרגה מזמן ההמתנה: " + HttpUtility.HtmlEncode(ex.Message);
        }
    }

    protected void btnCancelRental_Click(object sender, EventArgs e)
    {
        try
        {
            bool changed;
            using (var service = new CarRentalServiceClient())
                changed = service.RequestRentalCancellation(orderID, username);

            if (changed)
            {
                pnlSuccess.Visible = true;
                litSuccess.Text = "בקשת הביטול עודכנה בהצלחה.";
            }
            else
            {
                pnlError.Visible = true;
                litError.Text = "לא ניתן לבטל את ההזמנה במצבה הנוכחי.";
            }
            BindDetails();
        }
        catch (CommunicationException ex)
        {
            pnlError.Visible = true;
            litError.Text = "עדכון הביטול נכשל: " + HttpUtility.HtmlEncode(ex.Message);
        }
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
