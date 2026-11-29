using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using BusinessModelCarRental;

public partial class PaymentHistory : Page
{
    private string username;

    protected void Page_Load(object sender, EventArgs e)
    {
        username = Convert.ToString(Session["username"] ?? Session["Username"]);
        if (string.IsNullOrWhiteSpace(username))
        {
            Response.Redirect("SignInVisitor.aspx?ReturnUrl=" + HttpUtility.UrlEncode("PaymentHistory.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (!IsPostBack)
            BindPayments();
    }

    private void BindPayments()
    {
        try
        {
            List<BusinessModelCarRental.Payment> payments;
            using (var service = new CarRentalServiceClient())
                payments = service.GetPaymentsForUser(username) ?? new List<BusinessModelCarRental.Payment>();

            decimal totalPaid = payments
                .Where(p => string.Equals(p.MyPaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                .Sum(p => p.MyAmount);
            int completedCount = payments.Count(p => string.Equals(p.MyPaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase));
            int otherCount = payments.Count - completedCount;

            litTotalPaid.Text = totalPaid.ToString("0.00", CultureInfo.InvariantCulture);
            litCompletedCount.Text = completedCount.ToString(CultureInfo.InvariantCulture);
            litOtherCount.Text = otherCount.ToString(CultureInfo.InvariantCulture);

            pnlEmpty.Visible = payments.Count == 0;
            pnlTable.Visible = payments.Count > 0;
            rptPayments.DataSource = payments;
            rptPayments.DataBind();
        }
        catch (CommunicationException ex)
        {
            lblMessage.Text = "טעינת היסטוריית התשלומים נכשלה: " + HttpUtility.HtmlEncode(ex.Message);
        }
        catch (TimeoutException ex)
        {
            lblMessage.Text = "טעינת היסטוריית התשלומים חרגה מזמן ההמתנה: " + HttpUtility.HtmlEncode(ex.Message);
        }
    }
}
