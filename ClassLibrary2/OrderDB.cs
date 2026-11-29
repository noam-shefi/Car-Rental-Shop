using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text.RegularExpressions;
using BusinessModelCarRental;

namespace ViewModelCarRental
{
    public class OrderDB
    {
        private static readonly object bookingLock = new object();

        public OrderDB() { }
        public DBfunction db = new DBfunction();

        // isExistOrder
        public bool isExistOrder(int OrderID)
        {
            string sql = "SELECT * FROM [Order] WHERE [OrderID] = ?";
            OleDbCommand cmd = new OleDbCommand(sql);
            cmd.Parameters.AddWithValue("?", OrderID);

            DataSet ds = db.SelectcommandInjection(cmd);
            return ds.Tables[0].Rows.Count > 0;
        }

        // AddOrder
        public void AddOrder(string Username, DateTime OrderDate, decimal TotalPrice, string CountryRegion, string City, string StreetAddress, string Floor, string ZipCode, string AdditionalInstructions)
        {
            string Address = $"{CountryRegion}, {City}, {StreetAddress}, {Floor}, {ZipCode}";

            string sql = "INSERT INTO [Order] ([Username], [OrderDate], [TotalPrice], [Address], [AdditionalInstructions], [Delivered]) " +
                         "VALUES (?, ?, ?, ?, ?, ?)";
            OleDbCommand cmd = new OleDbCommand(sql);
            cmd.Parameters.AddWithValue("?", Username);
            cmd.Parameters.AddWithValue("?", OrderDate);
            cmd.Parameters.AddWithValue("?", TotalPrice);
            cmd.Parameters.AddWithValue("?", Address);
            cmd.Parameters.AddWithValue("?", AdditionalInstructions);
            cmd.Parameters.AddWithValue("?", false);

            db.DoCommandInjection(cmd);
        }

        // DeleteOrder
        public void DeleteOrder(int OrderID)
        {
            string sql = "DELETE FROM [Order] WHERE [OrderID] = ?";
            OleDbCommand cmd = new OleDbCommand(sql);
            cmd.Parameters.AddWithValue("?", OrderID);

            db.DoCommandInjection(cmd);
        }

        // UpdateOrder
        public void UpdateOrder(string Username, DateTime OrderDate, decimal TotalPrice, string Address, string AdditionalInstructions, bool Delivered, int OrderID)
        {
            string sql = "UPDATE [Order] SET [Username]=?, [OrderDate]=?, [TotalPrice]=?, [Address]=?, [AdditionalInstructions]=?, [Delivered]=? WHERE [OrderID]=?";
            OleDbCommand cmd = new OleDbCommand(sql);
            cmd.Parameters.AddWithValue("?", Username);
            cmd.Parameters.AddWithValue("?", OrderDate);
            cmd.Parameters.AddWithValue("?", TotalPrice);
            cmd.Parameters.AddWithValue("?", Address);
            cmd.Parameters.AddWithValue("?", AdditionalInstructions);
            cmd.Parameters.AddWithValue("?", Delivered);
            cmd.Parameters.AddWithValue("?", OrderID);

            db.DoCommandInjection(cmd);
        }

        // showAllOrders
        public List<Order> showAllOrders()
        {
            string sql = "SELECT * FROM [Order]";
            OleDbCommand cmd = new OleDbCommand(sql);

            DataSet ds = db.SelectcommandInjection(cmd);
            List<Order> list = new List<Order>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                list.Add(new Order
                {
                    MyOrderID = Convert.ToInt32(row["OrderID"]),
                    MyUsername = row["Username"].ToString(),
                    MyOrderDate = Convert.ToDateTime(row["OrderDate"]),
                    MyTotalPrice = Convert.ToDecimal(row["TotalPrice"]),
                    MyAddress = row["Address"].ToString(),
                    MyAdditionalInstructions = row["AdditionalInstructions"].ToString(),
                    MyDelivered = Convert.ToBoolean(row["Delivered"])
                });
            }

            return list;
        }

        // showOrder
        public Order showOrder(int OrderID)
        {
            string sql = "SELECT * FROM [Order] WHERE [OrderID] = ?";
            OleDbCommand cmd = new OleDbCommand(sql);
            cmd.Parameters.AddWithValue("?", OrderID);

            DataSet ds = db.SelectcommandInjection(cmd);

            if (ds.Tables[0].Rows.Count == 0)
                return null;

            DataRow row = ds.Tables[0].Rows[0];
            return new Order
            {
                MyOrderID = Convert.ToInt32(row["OrderID"]),
                MyUsername = row["Username"].ToString(),
                MyOrderDate = Convert.ToDateTime(row["OrderDate"]),
                MyTotalPrice = Convert.ToDecimal(row["TotalPrice"]),
                MyAddress = row["Address"].ToString(),
                MyAdditionalInstructions = row["AdditionalInstructions"].ToString(),
                MyDelivered = Convert.ToBoolean(row["Delivered"])
            };
        }

        // UpdateOrderStatus
        public void UpdateOrderStatus(int OrderID, bool Delivered)
        {
            string sql = "UPDATE [Order] SET [Delivered]=? WHERE [OrderID]=?";
            OleDbCommand cmd = new OleDbCommand(sql);
            cmd.Parameters.AddWithValue("?", Delivered);
            cmd.Parameters.AddWithValue("?", OrderID);

            db.DoCommandInjection(cmd);
        }

        // showPendingOrders
        public List<Order> showPendingOrders()
        {
            string sql = "SELECT * FROM [Order] WHERE [Delivered] = false";
            OleDbCommand cmd = new OleDbCommand(sql);

            DataSet ds = db.SelectcommandInjection(cmd);
            List<Order> list = new List<Order>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                list.Add(new Order
                {
                    MyOrderID = Convert.ToInt32(row["OrderID"]),
                    MyUsername = row["Username"].ToString(),
                    MyOrderDate = Convert.ToDateTime(row["OrderDate"]),
                    MyTotalPrice = Convert.ToDecimal(row["TotalPrice"]),
                    MyAddress = row["Address"].ToString(),
                    MyAdditionalInstructions = row["AdditionalInstructions"].ToString(),
                    MyDelivered = false
                });
            }
            return list;
        }

        // showOrdersByUsername
        public List<Order> showOrdersByUsername(string Username)
        {
            string sql = "SELECT * FROM [Order] WHERE [Username] = ? ORDER BY [OrderDate] DESC";
            OleDbCommand cmd = new OleDbCommand(sql);
            cmd.Parameters.AddWithValue("?", Username);

            DataSet ds = db.SelectcommandInjection(cmd);
            List<Order> list = new List<Order>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                list.Add(new Order
                {
                    MyOrderID = Convert.ToInt32(row["OrderID"]),
                    MyUsername = row["Username"].ToString(),
                    MyOrderDate = Convert.ToDateTime(row["OrderDate"]),
                    MyTotalPrice = Convert.ToDecimal(row["TotalPrice"]),
                    MyAddress = row["Address"].ToString(),
                    MyAdditionalInstructions = row["AdditionalInstructions"].ToString(),
                    MyDelivered = Convert.ToBoolean(row["Delivered"])
                });
            }
            return list;
        }

        public bool IsRentalAvailable(int carID, DateTime startDate, DateTime endDate, int requiredStock)
        {
            if (startDate.Date < DateTime.Today || endDate.Date <= startDate.Date || requiredStock <= 0)
                return false;

            OleDbCommand command = new OleDbCommand("SELECT [RentalStartDate],[RentalEndDate] FROM [Order] WHERE [IsRental]=true AND [CarID]=? AND [RentalStartDate]<=? AND [RentalEndDate]>=? AND [RentalStatus] NOT IN ('canceled','rejected')");
            command.Parameters.AddWithValue("?", carID);
            command.Parameters.Add("?", OleDbType.Date).Value = endDate.Date;
            command.Parameters.Add("?", OleDbType.Date).Value = startDate.Date;
            DataSet ds = db.SelectcommandInjection(command);

            for (DateTime date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {
                int reserved = 0;
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    if (Convert.ToDateTime(row["RentalStartDate"]) <= date && Convert.ToDateTime(row["RentalEndDate"]) >= date && ++reserved >= requiredStock)
                        return false;
                }
            }
            return true;
        }

        public List<DateTime> GetUnavailableRentalDates(int carID, DateTime firstDate, DateTime lastDate, int fleetQuantity)
        {
            DateTime first = firstDate.Date;
            DateTime last = lastDate.Date;
            if (last < first)
                throw new ArgumentException("The date range is invalid.");

            List<DateTime> unavailable = new List<DateTime>();
            if (fleetQuantity <= 0)
            {
                for (DateTime date = first; date <= last; date = date.AddDays(1))
                    unavailable.Add(date);
                return unavailable;
            }

            OleDbCommand command = new OleDbCommand("SELECT [RentalStartDate],[RentalEndDate] FROM [Order] WHERE [IsRental]=true AND [CarID]=? AND [RentalStartDate]<=? AND [RentalEndDate]>=? AND [RentalStatus] NOT IN ('canceled','rejected')");
            command.Parameters.AddWithValue("?", carID);
            command.Parameters.Add("?", OleDbType.Date).Value = last;
            command.Parameters.Add("?", OleDbType.Date).Value = first;
            DataSet ds = db.SelectcommandInjection(command);
            Dictionary<DateTime, int> reservationsByDate = new Dictionary<DateTime, int>();
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                DateTime start = Convert.ToDateTime(row["RentalStartDate"]).Date;
                DateTime end = Convert.ToDateTime(row["RentalEndDate"]).Date;
                if (start < first) start = first;
                if (end > last) end = last;
                for (DateTime date = start; date <= end; date = date.AddDays(1))
                {
                    if (!reservationsByDate.ContainsKey(date)) reservationsByDate[date] = 0;
                    reservationsByDate[date]++;
                }
            }

            for (DateTime date = first; date <= last; date = date.AddDays(1))
            {
                int reserved;
                if (reservationsByDate.TryGetValue(date, out reserved) && reserved >= fleetQuantity)
                    unavailable.Add(date);
            }
            return unavailable;
        }

        public int CreateRentalOrder(string username, int carID, DateTime startDate, DateTime endDate)
        {
            lock (bookingLock)
            {
                Car car = new CarDB { db = this.db }.GetCar(carID);
                if (car == null || !IsRentalAvailable(carID, startDate, endDate, car.MyFleetQuantity))
                    throw new InvalidOperationException("The selected car is not available for those dates.");

                decimal total = car.MyPrice * Convert.ToInt32((endDate.Date - startDate.Date).TotalDays);
                OleDbCommand command = new OleDbCommand("INSERT INTO [Order] ([Username],[OrderDate],[TotalPrice],[Address],[AdditionalInstructions],[Delivered],[IsRental],[CarID],[RentalStartDate],[RentalEndDate],[RentalStatus],[CancellationRequested],[PaymentStatus]) VALUES (?,?,?,'','',false,true,?,?,?,'pending',false,'Pending')");
                command.Parameters.AddWithValue("?", username);
                command.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;
                command.Parameters.AddWithValue("?", total);
                command.Parameters.AddWithValue("?", carID);
                command.Parameters.Add("?", OleDbType.Date).Value = startDate.Date;
                command.Parameters.Add("?", OleDbType.Date).Value = endDate.Date;
                return db.InsertAndGetIdentity(command);
            }
        }

        public List<Order> GetRentalOrders(string username)
        {
            string sql = "SELECT * FROM [Order] WHERE [IsRental]=true";
            OleDbCommand command = new OleDbCommand(sql);
            if (!string.IsNullOrEmpty(username))
            {
                sql += " AND [Username]=?";
                command = new OleDbCommand(sql);
                command.Parameters.AddWithValue("?", username);
            }
            sql += " ORDER BY [OrderDate] DESC";
            command.CommandText = sql;
            DataSet ds = db.SelectcommandInjection(command);
            List<Order> orders = new List<Order>();
            foreach (DataRow row in ds.Tables[0].Rows)
                orders.Add(MapRentalOrder(row));
            return orders;
        }

        public Order GetRentalOrder(int orderID)
        {
            OleDbCommand command = new OleDbCommand("SELECT * FROM [Order] WHERE [OrderID]=? AND [IsRental]=true");
            command.Parameters.AddWithValue("?", orderID);
            DataSet ds = db.SelectcommandInjection(command);
            return ds.Tables[0].Rows.Count == 0 ? null : MapRentalOrder(ds.Tables[0].Rows[0]);
        }

        public bool RequestRentalCancellation(int orderID, string username)
        {
            Order order = GetRentalOrder(orderID);
            if (order == null || !string.Equals(order.MyUsername, username, StringComparison.OrdinalIgnoreCase))
                return false;

            if (string.Equals(order.MyRentalStatus, "pending", StringComparison.OrdinalIgnoreCase) && DateTime.Now <= order.MyOrderDate.AddMinutes(10))
                return SetRentalStatus(orderID, "canceled", false, username);

            if (string.Equals(order.MyRentalStatus, "pending", StringComparison.OrdinalIgnoreCase) || string.Equals(order.MyRentalStatus, "approved", StringComparison.OrdinalIgnoreCase))
                return SetRentalStatus(orderID, "cancellation requested", true, username);
            return false;
        }

        public bool SetRentalStatus(int orderID, string status, bool cancellationRequested, string requiredUsername)
        {
            Order order = GetRentalOrder(orderID);
            if (order == null || (!string.IsNullOrEmpty(requiredUsername) && !string.Equals(order.MyUsername, requiredUsername, StringComparison.OrdinalIgnoreCase)))
                return false;

            bool allowed =
                (order.MyRentalStatus == "pending" && (status == "approved" || status == "rejected" || status == "canceled" || status == "cancellation requested")) ||
                (order.MyRentalStatus == "approved" && (status == "canceled" || status == "cancellation requested")) ||
                (order.MyRentalStatus == "cancellation requested" && (status == "approved" || status == "canceled"));
            if (!allowed)
                return false;

            OleDbCommand command = new OleDbCommand("UPDATE [Order] SET [RentalStatus]=?, [CancellationRequested]=? WHERE [OrderID]=? AND [IsRental]=true");
            command.Parameters.AddWithValue("?", status);
            command.Parameters.AddWithValue("?", cancellationRequested);
            command.Parameters.AddWithValue("?", orderID);
            db.DoCommandInjection(command);
            return true;
        }

        private Order MapRentalOrder(DataRow row)
        {
            int orderID = Convert.ToInt32(row["OrderID"]);
            int carID = Convert.ToInt32(row["CarID"]);
            Car car = new CarDB { db = this.db }.GetCar(carID);
            string paymentStatus = row.Table.Columns.Contains("PaymentStatus") && !row.IsNull("PaymentStatus")
                ? Convert.ToString(row["PaymentStatus"])
                : string.Empty;
            if (string.IsNullOrWhiteSpace(paymentStatus))
                paymentStatus = "Pending";

            Payment latestPayment = new PaymentDB { db = this.db }.GetLatestPaymentForOrderInternal(orderID);
            if (latestPayment != null && string.Equals(latestPayment.MyPaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                paymentStatus = "Completed";
            else if (latestPayment != null && string.Equals(latestPayment.MyPaymentStatus, "Refunded", StringComparison.OrdinalIgnoreCase))
                paymentStatus = "Refunded";

            return new Order
            {
                MyOrderID = orderID,
                MyUsername = row["Username"].ToString(),
                MyOrderDate = Convert.ToDateTime(row["OrderDate"]),
                MyTotalPrice = Convert.ToDecimal(row["TotalPrice"]),
                MyIsRental = true,
                MyCarID = carID,
                MyCarName = car == null ? "" : (car.MyManufacturer + " " + car.MyModelName),
                MyRentalStartDate = row.IsNull("RentalStartDate") ? (DateTime?)null : Convert.ToDateTime(row["RentalStartDate"]),
                MyRentalEndDate = row.IsNull("RentalEndDate") ? (DateTime?)null : Convert.ToDateTime(row["RentalEndDate"]),
                MyRentalStatus = row["RentalStatus"].ToString(),
                MyCancellationRequested = !row.IsNull("CancellationRequested") && Convert.ToBoolean(row["CancellationRequested"]),
                MyPaymentStatus = paymentStatus,
                MyLastTransactionID = latestPayment == null ? string.Empty : latestPayment.MyTransactionID,
                MyLastPaymentDate = latestPayment == null ? (DateTime?)null : latestPayment.MyTransactionDate
            };
        }
    }

    public class PaymentDB
    {
        private static readonly object paymentLock = new object();

        public DBfunction db = new DBfunction();

        public CheckoutContext GetCheckoutContext(int orderID, string requestingUsername, bool allowAdmin)
        {
            if (orderID <= 0 || string.IsNullOrWhiteSpace(requestingUsername))
                return null;

            OrderDB orderDB = new OrderDB { db = this.db };
            Order order = orderDB.GetRentalOrder(orderID);
            if (order == null || !order.MyIsRental || !order.MyCarID.HasValue || !order.MyRentalStartDate.HasValue || !order.MyRentalEndDate.HasValue)
                return null;

            bool isAdmin = allowAdmin && new UserDB { db = this.db }.IsUserAdmin(requestingUsername);
            if (!isAdmin && !string.Equals(order.MyUsername, requestingUsername, StringComparison.OrdinalIgnoreCase))
                return null;

            Car car = new CarDB { db = this.db }.GetCar(order.MyCarID.Value);
            User customer = new UserDB { db = this.db }.showUser(order.MyUsername);
            if (car == null)
                return null;

            int days = Convert.ToInt32((order.MyRentalEndDate.Value.Date - order.MyRentalStartDate.Value.Date).TotalDays);
            if (days < 1)
                days = 1;

            decimal expectedAmount = car.MyPrice * days;
            List<Payment> history = GetPaymentsForOrderInternal(orderID);
            Payment latest = history.FirstOrDefault();
            bool isPaid = history.Any(p => string.Equals(p.MyPaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase));
            bool isRefunded = string.Equals(order.MyPaymentStatus, "Refunded", StringComparison.OrdinalIgnoreCase) ||
                              history.Any(p => string.Equals(p.MyPaymentStatus, "Refunded", StringComparison.OrdinalIgnoreCase));

            bool canPay = true;
            string blockedReason = string.Empty;

            if (isPaid)
            {
                canPay = false;
                blockedReason = "הזמנה זו כבר שולמה במלואה. לא ניתן לבצע תשלום כפול.";
            }
            else if (isRefunded)
            {
                canPay = false;
                blockedReason = "להזמנה זו בוצע החזר כספי ולכן אינה זמינה לתשלום נוסף.";
            }
            else if (!string.Equals(order.MyRentalStatus, "pending", StringComparison.OrdinalIgnoreCase) &&
                     !string.Equals(order.MyRentalStatus, "approved", StringComparison.OrdinalIgnoreCase))
            {
                canPay = false;
                blockedReason = "לא ניתן לשלם עבור הזמנה שבוטלה, נדחתה או ממתינה לביטול.";
            }

            return new CheckoutContext
            {
                MyOrder = order,
                MyCar = car,
                MyCustomer = SanitizeCustomer(customer),
                MyRentalDays = days,
                MyExpectedAmount = expectedAmount,
                MyIsPaid = isPaid,
                MyCanPay = canPay,
                MyBlockedReason = blockedReason,
                MyLatestPayment = latest,
                MyPaymentHistory = history.ToArray()
            };
        }

        public PaymentResult ProcessPayment(PaymentRequest request)
        {
            if (request == null || request.MyOrderID <= 0 || string.IsNullOrWhiteSpace(request.MyUsername))
                return FailResult("בקשת התשלום אינה תקינה.");

            string normalizedMethod = NormalizePaymentMethod(request.MyPaymentMethod);
            if (string.IsNullOrEmpty(normalizedMethod))
                return FailResult("יש לבחור אמצעי תשלום תקין.");

            string holderName = request.MyCardHolderName == null ? string.Empty : request.MyCardHolderName.Trim();
            if (holderName.Length < 2 || holderName.Length > 100)
                return FailResult("יש להזין שם בעל אמצעי התשלום (2 תווים לפחות).");

            string safeReference;
            string cardDigits = string.Empty;
            if (normalizedMethod == "CreditCard" || normalizedMethod == "DebitCard")
            {
                cardDigits = Regex.Replace(request.MyCardNumber ?? string.Empty, @"[\s\-]+", string.Empty);
                if (!Regex.IsMatch(cardDigits, @"^\d{16}$"))
                    return FailResult("מספר הכרטיס חייב להכיל 16 ספרות.");

                if (!request.MyExpiryMonth.HasValue || request.MyExpiryMonth.Value < 1 || request.MyExpiryMonth.Value > 12 ||
                    !request.MyExpiryYear.HasValue || request.MyExpiryYear.Value < DateTime.Today.Year || request.MyExpiryYear.Value > DateTime.Today.Year + 20)
                    return FailResult("תאריך התפוגה של הכרטיס אינו תקין.");

                if (request.MyExpiryYear.Value == DateTime.Today.Year && request.MyExpiryMonth.Value < DateTime.Today.Month)
                    return FailResult("הכרטיס שצוין פג תוקף.");

                string cvv = (request.MySecurityCode ?? string.Empty).Trim();
                if (!Regex.IsMatch(cvv, @"^\d{3,4}$"))
                    return FailResult("קוד האבטחה (CVV) חייב להכיל 3 או 4 ספרות.");

                string last4 = cardDigits.Substring(cardDigits.Length - 4);
                safeReference = (normalizedMethod == "DebitCard" ? "DEBIT-****" : "CARD-****") + last4;
            }
            else
            {
                safeReference = "WALLET-PAY";
            }

            lock (paymentLock)
            {
                OrderDB orderDB = new OrderDB { db = this.db };
                Order order = orderDB.GetRentalOrder(request.MyOrderID);
                if (order == null || !order.MyIsRental || !order.MyCarID.HasValue || !order.MyRentalStartDate.HasValue || !order.MyRentalEndDate.HasValue)
                    return FailResult("ההזמנה המבוקשת לא נמצאה.");

                if (!string.Equals(order.MyUsername, request.MyUsername, StringComparison.OrdinalIgnoreCase))
                    return FailResult("אין לך הרשאה לבצע תשלום עבור הזמנה זו.");

                if (!string.Equals(order.MyRentalStatus, "pending", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(order.MyRentalStatus, "approved", StringComparison.OrdinalIgnoreCase))
                    return FailResult("לא ניתן לבצע תשלום עבור הזמנה שבוטלה, נדחתה או ממתינה לביטול.");

                if (HasCompletedPayment(order.MyOrderID))
                    return FailResult("הזמנה זו כבר שולמה. לא ניתן לשלם פעמיים עבור אותה הזמנה.");

                if (string.Equals(order.MyPaymentStatus, "Refunded", StringComparison.OrdinalIgnoreCase))
                    return FailResult("הזמנה זו זוכתה בהחזר כספי ואינה ניתנת לתשלום חוזר.");

                Car car = new CarDB { db = this.db }.GetCar(order.MyCarID.Value);
                if (car == null)
                    return FailResult("פרטי הרכב המשויכים להזמנה לא נמצאו.");

                int days = Convert.ToInt32((order.MyRentalEndDate.Value.Date - order.MyRentalStartDate.Value.Date).TotalDays);
                if (days < 1)
                    return FailResult("טווח התאריכים של ההזמנה אינו תקין.");

                // Authoritative server-side price calculation; never trust any client-supplied amount.
                decimal serverAmount = car.MyPrice * days;
                if (serverAmount <= 0)
                    return FailResult("סכום התשלום שחושב בשרת אינו תקין.");

                string paymentOutcome = (request.MyPaymentOutcome ?? string.Empty).Trim();
                bool shouldFail = false;
                string failureReason = string.Empty;

                if (cardDigits == "4000000000000002" || string.Equals(paymentOutcome, "Declined", StringComparison.OrdinalIgnoreCase))
                {
                    shouldFail = true;
                    failureReason = "העסקה נדחתה: הכרטיס נדחה (חוסר כיסוי).";
                }
                else if (cardDigits == "4000000000000003" || string.Equals(paymentOutcome, "Error", StringComparison.OrdinalIgnoreCase))
                {
                    shouldFail = true;
                    failureReason = "העסקה נכשלה: שגיאת אישור מול שער הסליקה.";
                }

                string transactionId = "TXN-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
                DateTime txDate = DateTime.Now;
                string finalStatus = shouldFail ? "Failed" : "Completed";
                string statusNote = shouldFail ? failureReason : "Payment completed successfully";

                OleDbCommand insertCmd = new OleDbCommand(
                    "INSERT INTO [Payments] ([TransactionID],[OrderID],[Username],[Amount],[PaymentMethod],[PaymentStatus],[TransactionDate],[TransactionReference],[StatusNote],[CompletedOrderID]) " +
                    "VALUES (?,?,?,?,?,?,?,?,?,?)");
                insertCmd.Parameters.AddWithValue("?", transactionId);
                insertCmd.Parameters.AddWithValue("?", order.MyOrderID);
                insertCmd.Parameters.AddWithValue("?", order.MyUsername);
                insertCmd.Parameters.Add("?", OleDbType.Currency).Value = serverAmount;
                insertCmd.Parameters.AddWithValue("?", normalizedMethod);
                insertCmd.Parameters.AddWithValue("?", finalStatus);
                insertCmd.Parameters.Add("?", OleDbType.Date).Value = txDate;
                insertCmd.Parameters.AddWithValue("?", safeReference);
                insertCmd.Parameters.AddWithValue("?", statusNote);
                OleDbParameter completedOrderParam = insertCmd.Parameters.Add("?", OleDbType.Integer);
                completedOrderParam.Value = shouldFail ? (object)DBNull.Value : order.MyOrderID;

                db.InsertAndGetIdentity(insertCmd);

                if (shouldFail)
                {
                    OleDbCommand updateOrderCmd = new OleDbCommand("UPDATE [Order] SET [PaymentStatus]='Failed' WHERE [OrderID]=? AND ([PaymentStatus] IS NULL OR [PaymentStatus]<>'Completed')");
                    updateOrderCmd.Parameters.AddWithValue("?", order.MyOrderID);
                    db.DoCommandInjection(updateOrderCmd);

                    return new PaymentResult
                    {
                        MySuccess = false,
                        MyMessage = failureReason,
                        MyPayment = GetPaymentByTransactionIdInternal(transactionId)
                    };
                }

                OleDbCommand markPaidCmd = new OleDbCommand("UPDATE [Order] SET [PaymentStatus]='Completed', [TotalPrice]=? WHERE [OrderID]=?");
                markPaidCmd.Parameters.Add("?", OleDbType.Currency).Value = serverAmount;
                markPaidCmd.Parameters.AddWithValue("?", order.MyOrderID);
                db.DoCommandInjection(markPaidCmd);

                return new PaymentResult
                {
                    MySuccess = true,
                    MyMessage = "התשלום אושר והושלם בהצלחה.",
                    MyPayment = GetPaymentByTransactionIdInternal(transactionId)
                };
            }
        }

        public List<Payment> GetPaymentsForUser(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return new List<Payment>();

            OleDbCommand cmd = new OleDbCommand("SELECT * FROM [Payments] WHERE [Username]=? ORDER BY [TransactionDate] DESC, [PaymentID] DESC");
            cmd.Parameters.AddWithValue("?", username);
            DataSet ds = db.SelectcommandInjection(cmd);
            return EnrichPayments(ds.Tables[0]);
        }

        public List<Payment> GetPaymentsForOrder(int orderID, string requestingUsername)
        {
            if (orderID <= 0 || string.IsNullOrWhiteSpace(requestingUsername))
                return new List<Payment>();

            bool isAdmin = new UserDB { db = this.db }.IsUserAdmin(requestingUsername);
            Order order = new OrderDB { db = this.db }.GetRentalOrder(orderID);
            if (order == null)
                return new List<Payment>();

            if (!isAdmin && !string.Equals(order.MyUsername, requestingUsername, StringComparison.OrdinalIgnoreCase))
                return new List<Payment>();

            return GetPaymentsForOrderInternal(orderID);
        }

        public Payment GetPaymentByTransactionId(string transactionID, string requestingUsername)
        {
            if (string.IsNullOrWhiteSpace(transactionID) || string.IsNullOrWhiteSpace(requestingUsername))
                return null;

            Payment payment = GetPaymentByTransactionIdInternal(transactionID.Trim());
            if (payment == null)
                return null;

            bool isAdmin = new UserDB { db = this.db }.IsUserAdmin(requestingUsername);
            if (!isAdmin && !string.Equals(payment.MyUsername, requestingUsername, StringComparison.OrdinalIgnoreCase))
                return null;

            return payment;
        }

        public List<Payment> GetAllPayments(string searchTerm, string statusFilter, DateTime? fromDate, DateTime? toDate, string adminUsername)
        {
            if (string.IsNullOrWhiteSpace(adminUsername) || !new UserDB { db = this.db }.IsUserAdmin(adminUsername))
                throw new UnauthorizedAccessException("נדרשות הרשאות מנהל לצפייה בכל התשלומים.");

            List<string> clauses = new List<string>();
            OleDbCommand cmd = new OleDbCommand();

            if (!string.IsNullOrWhiteSpace(statusFilter) && !string.Equals(statusFilter, "All", StringComparison.OrdinalIgnoreCase))
            {
                clauses.Add("[PaymentStatus]=?");
                cmd.Parameters.AddWithValue("?", statusFilter.Trim());
            }

            if (fromDate.HasValue)
            {
                clauses.Add("[TransactionDate]>=?");
                cmd.Parameters.Add("?", OleDbType.Date).Value = fromDate.Value.Date;
            }

            if (toDate.HasValue)
            {
                clauses.Add("[TransactionDate]<?");
                cmd.Parameters.Add("?", OleDbType.Date).Value = toDate.Value.Date.AddDays(1);
            }

            string sql = "SELECT * FROM [Payments]";
            if (clauses.Count > 0)
                sql += " WHERE " + string.Join(" AND ", clauses);
            sql += " ORDER BY [TransactionDate] DESC, [PaymentID] DESC";
            cmd.CommandText = sql;

            DataSet ds = db.SelectcommandInjection(cmd);
            List<Payment> list = EnrichPayments(ds.Tables[0]);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim().ToLowerInvariant();
                list = list.Where(p =>
                    (p.MyTransactionID ?? string.Empty).ToLowerInvariant().Contains(term) ||
                    p.MyOrderID.ToString().Contains(term) ||
                    (p.MyUsername ?? string.Empty).ToLowerInvariant().Contains(term) ||
                    (p.MyCustomerFullName ?? string.Empty).ToLowerInvariant().Contains(term) ||
                    (p.MyCustomerEmail ?? string.Empty).ToLowerInvariant().Contains(term) ||
                    (p.MyTransactionReference ?? string.Empty).ToLowerInvariant().Contains(term) ||
                    (p.MyCarName ?? string.Empty).ToLowerInvariant().Contains(term)).ToList();
            }

            return list;
        }

        public PaymentResult RefundPayment(string transactionID, string adminUsername, string reason)
        {
            if (string.IsNullOrWhiteSpace(adminUsername) || !new UserDB { db = this.db }.IsUserAdmin(adminUsername))
                return FailResult("רק מנהל מורשה יכול לבצע החזר כספי.");

            if (string.IsNullOrWhiteSpace(transactionID))
                return FailResult("מזהה עסקה חסר.");

            lock (paymentLock)
            {
                Payment existing = GetPaymentByTransactionIdInternal(transactionID.Trim());
                if (existing == null)
                    return FailResult("העסקה המבוקשת לא נמצאה.");

                if (!string.Equals(existing.MyPaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                    return FailResult("ניתן לבצע החזר כספי רק לעסקאות שהושלמו בהצלחה.");

                DateTime refundedDate = DateTime.Now;
                string note = string.IsNullOrWhiteSpace(reason) ? "החזר כספי אושר על ידי מנהל" : reason.Trim();
                if (note.Length > 255)
                    note = note.Substring(0, 255);

                OleDbCommand updatePay = new OleDbCommand(
                    "UPDATE [Payments] SET [PaymentStatus]='Refunded', [CompletedOrderID]=NULL, [RefundedDate]=?, [RefundedBy]=?, [StatusNote]=? " +
                    "WHERE [TransactionID]=? AND [PaymentStatus]='Completed'");
                updatePay.Parameters.Add("?", OleDbType.Date).Value = refundedDate;
                updatePay.Parameters.AddWithValue("?", adminUsername);
                updatePay.Parameters.AddWithValue("?", note);
                updatePay.Parameters.AddWithValue("?", existing.MyTransactionID);
                db.DoCommandInjection(updatePay);

                OleDbCommand updateOrder = new OleDbCommand("UPDATE [Order] SET [PaymentStatus]='Refunded' WHERE [OrderID]=?");
                updateOrder.Parameters.AddWithValue("?", existing.MyOrderID);
                db.DoCommandInjection(updateOrder);

                return new PaymentResult
                {
                    MySuccess = true,
                    MyMessage = "ההחזר הכספי בוצע בהצלחה.",
                    MyPayment = GetPaymentByTransactionIdInternal(existing.MyTransactionID)
                };
            }
        }

        internal Payment GetLatestPaymentForOrderInternal(int orderID)
        {
            OleDbCommand cmd = new OleDbCommand("SELECT TOP 1 * FROM [Payments] WHERE [OrderID]=? ORDER BY [TransactionDate] DESC, [PaymentID] DESC");
            cmd.Parameters.AddWithValue("?", orderID);
            DataSet ds = db.SelectcommandInjection(cmd);
            if (ds.Tables[0].Rows.Count == 0)
                return null;
            return MapPaymentRow(ds.Tables[0].Rows[0]);
        }

        internal List<Payment> GetPaymentsForOrderInternal(int orderID)
        {
            OleDbCommand cmd = new OleDbCommand("SELECT * FROM [Payments] WHERE [OrderID]=? ORDER BY [TransactionDate] DESC, [PaymentID] DESC");
            cmd.Parameters.AddWithValue("?", orderID);
            DataSet ds = db.SelectcommandInjection(cmd);
            return EnrichPayments(ds.Tables[0]);
        }

        private Payment GetPaymentByTransactionIdInternal(string transactionID)
        {
            OleDbCommand cmd = new OleDbCommand("SELECT * FROM [Payments] WHERE [TransactionID]=?");
            cmd.Parameters.AddWithValue("?", transactionID);
            DataSet ds = db.SelectcommandInjection(cmd);
            List<Payment> items = EnrichPayments(ds.Tables[0]);
            return items.FirstOrDefault();
        }

        private bool HasCompletedPayment(int orderID)
        {
            OleDbCommand cmd = new OleDbCommand("SELECT COUNT(*) FROM [Payments] WHERE [OrderID]=? AND [PaymentStatus]='Completed'");
            cmd.Parameters.AddWithValue("?", orderID);
            DataSet ds = db.SelectcommandInjection(cmd);
            return Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0;
        }

        private List<Payment> EnrichPayments(DataTable table)
        {
            List<Payment> list = new List<Payment>();
            if (table == null || table.Rows.Count == 0)
                return list;

            UserDB userDB = new UserDB { db = this.db };
            CarDB carDB = new CarDB { db = this.db };
            Dictionary<string, User> userCache = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);
            Dictionary<int, DataRow> orderRowCache = new Dictionary<int, DataRow>();
            Dictionary<int, Car> carCache = new Dictionary<int, Car>();

            foreach (DataRow row in table.Rows)
            {
                Payment payment = MapPaymentRow(row);

                User user;
                if (!userCache.TryGetValue(payment.MyUsername, out user))
                {
                    user = userDB.showUser(payment.MyUsername);
                    userCache[payment.MyUsername] = user;
                }
                if (user != null)
                {
                    payment.MyCustomerFullName = ((user.MyFirstName ?? string.Empty) + " " + (user.MyLastName ?? string.Empty)).Trim();
                    if (string.IsNullOrWhiteSpace(payment.MyCustomerFullName))
                        payment.MyCustomerFullName = user.MyUsername;
                    payment.MyCustomerEmail = user.MyEmail;
                }

                DataRow orderRow;
                if (!orderRowCache.TryGetValue(payment.MyOrderID, out orderRow))
                {
                    OleDbCommand orderCmd = new OleDbCommand("SELECT * FROM [Order] WHERE [OrderID]=?");
                    orderCmd.Parameters.AddWithValue("?", payment.MyOrderID);
                    DataSet orderDs = db.SelectcommandInjection(orderCmd);
                    orderRow = orderDs.Tables[0].Rows.Count > 0 ? orderDs.Tables[0].Rows[0] : null;
                    orderRowCache[payment.MyOrderID] = orderRow;
                }

                if (orderRow != null)
                {
                    payment.MyRentalStartDate = orderRow.IsNull("RentalStartDate") ? (DateTime?)null : Convert.ToDateTime(orderRow["RentalStartDate"]);
                    payment.MyRentalEndDate = orderRow.IsNull("RentalEndDate") ? (DateTime?)null : Convert.ToDateTime(orderRow["RentalEndDate"]);
                    payment.MyRentalStatus = orderRow["RentalStatus"].ToString();
                    if (!orderRow.IsNull("CarID"))
                    {
                        int carID = Convert.ToInt32(orderRow["CarID"]);
                        Car car;
                        if (!carCache.TryGetValue(carID, out car))
                        {
                            car = carDB.GetCar(carID);
                            carCache[carID] = car;
                        }
                        if (car != null)
                            payment.MyCarName = (car.MyManufacturer + " " + car.MyModelName).Trim();
                    }
                }

                list.Add(payment);
            }

            return list;
        }

        private static Payment MapPaymentRow(DataRow row)
        {
            return new Payment
            {
                MyPaymentID = Convert.ToInt32(row["PaymentID"]),
                MyTransactionID = row["TransactionID"].ToString(),
                MyOrderID = Convert.ToInt32(row["OrderID"]),
                MyUsername = row["Username"].ToString(),
                MyAmount = Convert.ToDecimal(row["Amount"]),
                MyPaymentMethod = row["PaymentMethod"].ToString(),
                MyPaymentStatus = row["PaymentStatus"].ToString(),
                MyTransactionDate = Convert.ToDateTime(row["TransactionDate"]),
                MyTransactionReference = row.IsNull("TransactionReference") ? string.Empty : row["TransactionReference"].ToString(),
                MyStatusNote = row.IsNull("StatusNote") ? string.Empty : row["StatusNote"].ToString(),
                MyRefundedDate = row.IsNull("RefundedDate") ? (DateTime?)null : Convert.ToDateTime(row["RefundedDate"]),
                MyRefundedBy = row.IsNull("RefundedBy") ? string.Empty : row["RefundedBy"].ToString()
            };
        }

        private static string NormalizePaymentMethod(string paymentMethod)
        {
            string value = (paymentMethod ?? string.Empty).Trim();
            if (string.Equals(value, "CreditCard", StringComparison.OrdinalIgnoreCase)) return "CreditCard";
            if (string.Equals(value, "DebitCard", StringComparison.OrdinalIgnoreCase)) return "DebitCard";
            if (string.Equals(value, "DigitalWallet", StringComparison.OrdinalIgnoreCase)) return "DigitalWallet";
            return string.Empty;
        }

        private static User SanitizeCustomer(User user)
        {
            if (user == null)
                return null;
            return new User
            {
                MyUsername = user.MyUsername,
                MyEmail = user.MyEmail,
                MyPhoneNumber = user.MyPhoneNumber,
                MyFirstName = user.MyFirstName,
                MyLastName = user.MyLastName,
                MyAdmin = user.MyAdmin,
                MyJoinDate = user.MyJoinDate
            };
        }

        private static PaymentResult FailResult(string message)
        {
            return new PaymentResult
            {
                MySuccess = false,
                MyMessage = message,
                MyPayment = null
            };
        }
    }
}