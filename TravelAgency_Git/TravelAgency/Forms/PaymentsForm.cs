using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TravelAgency.Data;

namespace TravelAgency.Forms
{
    public partial class PaymentsForm : Form
    {
        public PaymentsForm()
        {
            InitializeComponent();
            LoadPayments();
        }

        private void LoadPayments()
        {
            // Запрос, который берет все платежи и присоединяет к ним имена клиентов
            const string sql = @"
                SELECT p.PaymentID AS [Код], 
                       p.ApplicationID AS [Заявка], 
                       c.FullName AS [Клиент], 
                       p.PaymentType AS [Тип], 
                       p.PaymentMethod AS [Способ оплаты],
                       p.Amount AS [Сумма], 
                       p.AgencyFee AS [Агентские], 
                       p.PaymentDate AS [Дата]
                FROM Payments p
                JOIN Applications a ON p.ApplicationID = a.ApplicationID
                JOIN Clients c ON a.ClientID = c.ClientID
                ORDER BY p.PaymentDate DESC";

            using (var conn = DbConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table); // Загружаем данные
                dgvPayments.DataSource = table; // Показываем в таблице
            }
        }

        private void dgvPayments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}