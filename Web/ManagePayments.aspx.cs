using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BusinessModelCarRental;

public partial class ManagePayments : Page
{
    private string administrator;

    protected void Page_Load(object sender, EventArgs e)
    {
        administrator = Convert.ToString(Session["username"] ?? Session["Username"]);
        if (!RequireAdministrator())
            return;

        if (!IsPostBack)
        {
            if (!string.IsNullOrWhiteSpace(Request.QueryString["orderId"]))
                txtSearch.Text = Request.QueryString["orderId"];
            else if (!string.IsNullOrWhiteSpace(Request.QueryString["search"]))
                txtSearch.Text = Request.QueryString["search"];

            BindPayments();

            string txId = Request.QueryString["txId"];
            if (!string.IsNullOrWhiteSpace(txId))
                LoadTransactionDetail(txId);
        }
    }

    private bool RequireAdministrator()
    {
        if (string.IsNullOrWhiteSpace(administrator))
        {
            Response.Redirect("SignInVisitor.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), false);
            Context.ApplicationInstance.CompleteRequest();
            return false;
        }
        using (var client = new ServiceReference1.Service1Client("BasicHttpBinding_IService1"))
        {
            if (client.IsUserAdmin(administrator))
                return true;
        }
        Response.Redirect("HomeVisitor.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
        return false;
    }

    private void BindPayments()
    {
        DateTime? fromDate = null;
        DateTime? toDate = null;
        DateTime parsed;

        if (!string.IsNullOrWhiteSpace(txtFromDate.Text))
        {
            if (!DateTime.TryParseExact(txtFromDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                ShowAlert("תאריך ההתחלה אינו תקין.", false);
                return;
            }
            fromDate = parsed.Date;
        }

        if (!string.IsNullOrWhiteSpace(txtToDate.Text))
        {
            if (!DateTime.TryParseExact(txtToDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                ShowAlert("תאריך הסיום אינו תקין.", false);
                return;
            }
            toDate = parsed.Date;
        }

        if (fromDate.HasValue && toDate.HasValue && toDate.Value < fromDate.Value)
        {
            ShowAlert("תאריך הסיום חייב להיות מאוחר או שווה לתאריך ההתחלה.", false);
            return;
        }

        try
        {
            List<BusinessModelCarRental.Payment> allForKpi;
            List<BusinessModelCarRental.Payment> filtered;
            using (var service = new CarRentalServiceClient())
            {
                allForKpi = service.GetAllPayments(string.Empty, "All", null, null, administrator) ?? new List<BusinessModelCarRental.Payment>();
                filtered = service.GetAllPayments(txtSearch.Text.Trim(), ddlStatus.SelectedValue, fromDate, toDate, administrator) ?? new List<BusinessModelCarRental.Payment>();
            }

            decimal totalRevenue = allForKpi
                .Where(p => string.Equals(p.MyPaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                .Sum(p => p.MyAmount);
            litTotalRevenue.Text = totalRevenue.ToString("0.00", CultureInfo.InvariantCulture);
            litCompletedCount.Text = allForKpi.Count(p => string.Equals(p.MyPaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase)).ToString(CultureInfo.InvariantCulture);
            litFailedCount.Text = allForKpi.Count(p => string.Equals(p.MyPaymentStatus, "Failed", StringComparison.OrdinalIgnoreCase)).ToString(CultureInfo.InvariantCulture);
            litRefundedCount.Text = allForKpi.Count(p => string.Equals(p.MyPaymentStatus, "Refunded", StringComparison.OrdinalIgnoreCase)).ToString(CultureInfo.InvariantCulture);

            pnlEmpty.Visible = filtered.Count == 0;
            pnlTable.Visible = filtered.Count > 0;
            rptPayments.DataSource = filtered;
            rptPayments.DataBind();
        }
        catch (CommunicationException ex)
        {
            ShowAlert("טעינת התשלומים נכשלה: " + ex.Message, false);
        }
        catch (TimeoutException ex)
        {
            ShowAlert("טעינת התשלומים חרגה מזמן ההמתנה: " + ex.Message, false);
        }
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        pnlAlert.Visible = false;
        BindPayments();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        pnlAlert.Visible = false;
        txtSearch.Text = string.Empty;
        ddlStatus.SelectedValue = "All";
        txtFromDate.Text = string.Empty;
        txtToDate.Text = string.Empty;
        pnlTransactionDetail.Visible = false;
        ViewState.Remove("SelectedTxId");
        BindPayments();
    }

    protected void rptPayments_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            return;
        BusinessModelCarRental.Payment payment = (BusinessModelCarRental.Payment)e.Item.DataItem;
        LinkButton refundBtn = (LinkButton)e.Item.FindControl("btnQuickRefund");
        if (refundBtn != null)
            refundBtn.Visible = string.Equals(payment.MyPaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase);
    }

    protected void rptPayments_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string txId = Convert.ToString(e.CommandArgument);
        if (e.CommandName == "ViewDetail")
        {
            LoadTransactionDetail(txId);
        }
        else if (e.CommandName == "QuickRefund")
        {
            PerformRefund(txId, "החזר כספי בוצע מלוח הניהול");
        }
    }

    protected void btnRefundSelected_Click(object sender, EventArgs e)
    {
        string txId = Convert.ToString(ViewState["SelectedTxId"]);
        if (string.IsNullOrWhiteSpace(txId))
            return;
        PerformRefund(txId, txtRefundReason.Text.Trim());
    }

    protected void btnCloseDetail_Click(object sender, EventArgs e)
    {
        pnlTransactionDetail.Visible = false;
        ViewState.Remove("SelectedTxId");
    }

    private void LoadTransactionDetail(string txId)
    {
        try
        {
            BusinessModelCarRental.Payment payment;
            using (var service = new CarRentalServiceClient())
                payment = service.GetPaymentByTransactionId(txId, administrator);

            if (payment == null)
            {
                ShowAlert("העסקה המבוקשת לא נמצאה.", false);
                pnlTransactionDetail.Visible = false;
                return;
            }

            ViewState["SelectedTxId"] = payment.MyTransactionID;
            pnlTransactionDetail.Visible = true;
            litDetailTxId.Text = HttpUtility.HtmlEncode(payment.MyTransactionID);
            litDetailTxIdVal.Text = HttpUtility.HtmlEncode(payment.MyTransactionID);
            lnkDetailOrder.Text = payment.MyOrderID.ToString(CultureInfo.InvariantCulture);
            lnkDetailOrder.NavigateUrl = "ReservationDetails.aspx?orderId=" + payment.MyOrderID;

            lblDetailStatus.Text = CarRentalDisplay.PaymentStatus(payment.MyPaymentStatus);
            lblDetailStatus.CssClass = CarRentalDisplay.PaymentStatusBadgeClass(payment.MyPaymentStatus);

            litDetailAmount.Text = payment.MyAmount.ToString("0.00", CultureInfo.InvariantCulture);
            litDetailMethod.Text = CarRentalDisplay.PaymentMethod(payment.MyPaymentMethod);
            litDetailReference.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(payment.MyTransactionReference) ? "-" : payment.MyTransactionReference);
            litDetailDate.Text = payment.MyTransactionDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

            litDetailUsername.Text = HttpUtility.HtmlEncode(payment.MyUsername);
            litDetailFullName.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(payment.MyCustomerFullName) ? "-" : payment.MyCustomerFullName);
            litDetailEmail.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(payment.MyCustomerEmail) ? "-" : payment.MyCustomerEmail);
            litDetailCar.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(payment.MyCarName) ? "-" : payment.MyCarName);
            litDetailRentalDates.Text = (payment.MyRentalStartDate.HasValue && payment.MyRentalEndDate.HasValue)
                ? payment.MyRentalStartDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) + " – " + payment.MyRentalEndDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                : "-";
            litDetailRentalStatus.Text = CarRentalDisplay.RentalStatus(payment.MyRentalStatus);
            litDetailNote.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(payment.MyStatusNote) ? "-" : payment.MyStatusNote);

            bool isRefunded = string.Equals(payment.MyPaymentStatus, "Refunded", StringComparison.OrdinalIgnoreCase);
            phDetailRefund.Visible = isRefunded;
            if (isRefunded)
            {
                litDetailRefundDate.Text = payment.MyRefundedDate.HasValue ? payment.MyRefundedDate.Value.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) : "-";
                litDetailRefundBy.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(payment.MyRefundedBy) ? "-" : payment.MyRefundedBy);
            }

            pnlRefundAction.Visible = string.Equals(payment.MyPaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase);
            txtRefundReason.Text = string.Empty;
        }
        catch (CommunicationException ex)
        {
            ShowAlert("טעינת פרטי העסקה נכשלה: " + ex.Message, false);
        }
    }

    private void PerformRefund(string txId, string reason)
    {
        try
        {
            PaymentResult result;
            using (var service = new CarRentalServiceClient())
                result = service.RefundPayment(txId, administrator, reason);

            if (result != null && result.MySuccess)
            {
                ShowAlert(result.MyMessage, true);
                BindPayments();
                if (pnlTransactionDetail.Visible && string.Equals(Convert.ToString(ViewState["SelectedTxId"]), txId, StringComparison.OrdinalIgnoreCase))
                    LoadTransactionDetail(txId);
            }
            else
            {
                ShowAlert(result != null && !string.IsNullOrWhiteSpace(result.MyMessage) ? result.MyMessage : "ביצוע ההחזר נכשל.", false);
            }
        }
        catch (CommunicationException ex)
        {
            ShowAlert("ביצוע ההחזר נכשל: " + ex.Message, false);
        }
    }

    private void ShowAlert(string message, bool isSuccess)
    {
        pnlAlert.Visible = true;
        pnlAlert.CssClass = isSuccess ? "alert alert-success mb-4" : "alert alert-danger mb-4";
        litAlert.Text = HttpUtility.HtmlEncode(message);
    }
}
