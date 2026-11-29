using System;
using System.Web;

public static class CarRentalDisplay
{
    public static string VehicleCategory(object value)
    {
        string vehicleCategory = Convert.ToString(value);
        switch (vehicleCategory.ToLowerInvariant())
        {
            case "sedan": return "סדאן";
            case "suv": return "ג׳יפ / SUV";
            case "sports": return "ספורט";
            case "family": return "משפחתי";
            default: return string.IsNullOrWhiteSpace(vehicleCategory) ? "לא צוין" : vehicleCategory;
        }
    }

    public static string RentalStatus(object value)
    {
        string status = Convert.ToString(value).Trim();
        switch (status.ToLowerInvariant())
        {
            case "pending": return "ממתינה לאישור";
            case "approved": return "אושרה";
            case "rejected": return "נדחתה";
            case "canceled": return "בוטלה";
            case "cancellation requested": return "בקשת ביטול";
            default: return string.IsNullOrWhiteSpace(status) ? "לא ידוע" : HttpUtility.HtmlEncode(status);
        }
    }

    public static string RentalStatusBadgeClass(object value)
    {
        string status = Convert.ToString(value).Trim().ToLowerInvariant();
        switch (status)
        {
            case "approved": return "badge bg-success";
            case "pending": return "badge bg-warning text-dark";
            case "cancellation requested": return "badge bg-info text-dark";
            case "rejected":
            case "canceled": return "badge bg-secondary";
            default: return "badge bg-secondary";
        }
    }

    public static string PaymentStatus(object value)
    {
        string status = Convert.ToString(value).Trim();
        switch (status.ToLowerInvariant())
        {
            case "completed": return "שולם";
            case "pending":
            case "": return "ממתין לתשלום";
            case "failed": return "תשלום נכשל";
            case "refunded": return "הוחזר";
            default: return HttpUtility.HtmlEncode(status);
        }
    }

    public static string PaymentStatusBadgeClass(object value)
    {
        string status = Convert.ToString(value).Trim().ToLowerInvariant();
        switch (status)
        {
            case "completed": return "badge bg-success";
            case "pending":
            case "": return "badge bg-warning text-dark";
            case "failed": return "badge bg-danger";
            case "refunded": return "badge bg-info text-dark";
            default: return "badge bg-secondary";
        }
    }

    public static string PaymentMethod(object value)
    {
        string method = Convert.ToString(value).Trim();
        switch (method.ToLowerInvariant())
        {
            case "creditcard": return "כרטיס אשראי";
            case "debitcard": return "כרטיס דביט";
            case "digitalwallet": return "ארנק דיגיטלי";
            default: return string.IsNullOrWhiteSpace(method) ? "לא צוין" : HttpUtility.HtmlEncode(method);
        }
    }
}
