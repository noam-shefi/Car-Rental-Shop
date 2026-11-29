using System;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using BusinessModelCarRental;

public partial class PaymentConfirmation : Page
{
    private string username;

    protected void Page_Load(object sender, EventArgs e)
    {
        username = Convert.ToString(Session["username"] ?? Session["Username"]);
        if (string.IsNullOrWhiteSpace(username))
        {
            Response.Redirect("SignInVisitor.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (!IsPostBack)
            LoadReceipt();
    }

    private void LoadReceipt()
    {
        string txId = Request.QueryString["txId"];
        int orderID;
        int.TryParse(Request.QueryString["orderId"], out orderID);

        try
        {
            BusinessModelCarRental.Payment payment = null;
            using (var service = new CarRentalServiceClient())
            {
                if (!string.IsNullOrWhiteSpace(txId))
                {
                    payment = service.GetPaymentByTransactionId(txId, username);
                }
                else if (orderID > 0)
                {
                    var history = service.GetPaymentsForOrder(orderID, username);
                    if (history != null)
                    {
                        payment = history.FirstOrDefault(p => string.Equals(p.MyPaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                                  ?? history.FirstOrDefault(p => string.Equals(p.MyPaymentStatus, "Refunded", StringComparison.OrdinalIgnoreCase))
                                  ?? history.FirstOrDefault();
                    }
                }
            }

            if (payment == null)
            {
                pnlError.Visible = true;
                litError.Text = "אישור התשלום המבוקש לא נמצא או שאין לך הרשאה לצפות בו.";
                return;
            }

            pnlReceipt.Visible = true;
            litTransactionId.Text = HttpUtility.HtmlEncode(payment.MyTransactionID);
            litAmount.Text = payment.MyAmount.ToString("0.00", CultureInfo.InvariantCulture);
            litMethod.Text = CarRentalDisplay.PaymentMethod(payment.MyPaymentMethod);
            litReference.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(payment.MyTransactionReference) ? "-" : payment.MyTransactionReference);
            litTxDate.Text = payment.MyTransactionDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

            lblPaymentStatus.Text = CarRentalDisplay.PaymentStatus(payment.MyPaymentStatus);
            lblPaymentStatus.CssClass = CarRentalDisplay.PaymentStatusBadgeClass(payment.MyPaymentStatus);

            if (string.Equals(payment.MyPaymentStatus, "Refunded", StringComparison.OrdinalIgnoreCase))
            {
                statusBanner.Attributes["class"] = "badge bg-info text-dark mb-2 px-3 py-2";
                statusBanner.InnerText = "העסקה זוכתה (החזר כספי)";
                litHeading.Text = "אישור החזר כספי";
                phRefundInfo.Visible = true;
                litRefundDate.Text = payment.MyRefundedDate.HasValue ? payment.MyRefundedDate.Value.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) : "-";
                litRefundBy.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(payment.MyRefundedBy) ? "-" : payment.MyRefundedBy);
            }
            else if (string.Equals(payment.MyPaymentStatus, "Failed", StringComparison.OrdinalIgnoreCase))
            {
                statusBanner.Attributes["class"] = "badge bg-danger mb-2 px-3 py-2";
                statusBanner.InnerText = "ניסיון תשלום נכשל";
                litHeading.Text = "פרטי עסקה שנכשלה";
            }
            else
            {
                statusBanner.Attributes["class"] = "badge bg-success mb-2 px-3 py-2";
                statusBanner.InnerText = "התשלום הושלם בהצלחה";
                litHeading.Text = "תודה! התשלום התקבל בהצלחה";
            }

            litOrderId.Text = payment.MyOrderID.ToString(CultureInfo.InvariantCulture);
            litCustomer.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(payment.MyCustomerFullName) ? payment.MyUsername : payment.MyCustomerFullName);
            litCarName.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(payment.MyCarName) ? "-" : payment.MyCarName);
            litDates.Text = (payment.MyRentalStartDate.HasValue && payment.MyRentalEndDate.HasValue)
                ? payment.MyRentalStartDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) + " – " + payment.MyRentalEndDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                : "-";
            lblRentalStatus.Text = CarRentalDisplay.RentalStatus(payment.MyRentalStatus);
            lblRentalStatus.CssClass = CarRentalDisplay.RentalStatusBadgeClass(payment.MyRentalStatus);

            if (!string.IsNullOrWhiteSpace(payment.MyStatusNote))
            {
                pnlNote.Visible = true;
                litStatusNote.Text = HttpUtility.HtmlEncode(payment.MyStatusNote);
            }

            lnkDetails.NavigateUrl = "ReservationDetails.aspx?orderId=" + payment.MyOrderID;
        }
        catch (CommunicationException ex)
        {
            pnlError.Visible = true;
            litError.Text = "טעינת אישור התשלום נכשלה: " + HttpUtility.HtmlEncode(ex.Message);
        }
        catch (TimeoutException ex)
        {
            pnlError.Visible = true;
            litError.Text = "החיבור לשירות חרג מזמן ההמתנה: " + HttpUtility.HtmlEncode(ex.Message);
        }
    }
}
