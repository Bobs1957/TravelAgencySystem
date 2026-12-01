using System;
using System.Data.SqlClient;
using TravelAgency.Data;
using TravelAgency.Models;

namespace TravelAgency.Services
{
    public class PaymentService
    {
        // Получаем остаток к оплате (стоимость тура минус то, что уже оплачено)
        public decimal GetRemainder(int applicationId)
        {
            decimal total = 0;
            decimal paid = 0;

            using (var conn = DbConnection.GetConnection())
            {
                // Узнаем общую стоимость заявки
                using (var cmd = new SqlCommand("SELECT TotalAmount FROM Applications WHERE ApplicationID = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", applicationId);
                    total = (decimal)cmd.ExecuteScalar();
                }

                // Узнаем, сколько уже оплачено
                string sqlPaid = @"
                    SELECT ISNULL(SUM(CASE WHEN PaymentType = N'Возврат' THEN -Amount ELSE Amount END), 0) 
                    FROM Payments WHERE ApplicationID = @Id";
                using (var cmd = new SqlCommand(sqlPaid, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", applicationId);
                    paid = (decimal)cmd.ExecuteScalar();
                }
            }
            return total - paid;
        }

        // Сохраняем платеж в базу
        public bool RegisterPayment(Payment payment, out string error)
        {
            error = null;
            decimal remainder = GetRemainder(payment.ApplicationID);

            // Защита: нельзя оплатить больше, чем стоит тур
            if (payment.PaymentType != "Возврат" && payment.Amount > remainder)
            {
                error = $"Сумма платежа ({payment.Amount:N2}) превышает остаток к оплате ({remainder:N2}).";
                return false;
            }

            using (var conn = DbConnection.GetConnection())
            {
                // Добавляем платеж
                const string sql = @"
                    INSERT INTO Payments (ApplicationID, PaymentType, Amount, AgencyFee, PaymentMethod)
                    VALUES (@AppId, @Type, @Amount, @Fee, @Method)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@AppId", payment.ApplicationID);
                    cmd.Parameters.AddWithValue("@Type", payment.PaymentType);
                    cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                    cmd.Parameters.AddWithValue("@Fee", payment.AgencyFee);
                    cmd.Parameters.AddWithValue("@Method", payment.PaymentMethod ?? "Наличные");
                    cmd.ExecuteNonQuery();
                }

                // Если оплачено полностью, меняем статус заявки на "Оплачена"
                if (payment.PaymentType != "Возврат" && GetRemainder(payment.ApplicationID) <= 0)
                {
                    using (var cmd = new SqlCommand("UPDATE Applications SET Status = N'Оплачена' WHERE ApplicationID = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", payment.ApplicationID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            return true;
        }
    }
}