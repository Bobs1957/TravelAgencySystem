using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using TravelAgency.Data;

namespace TravelAgency.Forms
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
            this.Load += new EventHandler(ReportForm_Load);
        }
        private void ReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    string query = @"SELECT p.PaymentID AS [Код], 
                                            c.FullName AS [Клиент],
                                            p.PaymentDate AS [Дата], 
                                            p.Amount AS [Сумма], 
                                            p.PaymentType AS [Тип оплаты]
                                     FROM Payments p
                                     JOIN Applications a ON p.ApplicationID = a.ApplicationID
                                     JOIN Clients c ON a.ClientID = c.ClientID";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewReports.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки отчета: " + ex.Message);
            }
        }
        private void dataGridViewReports_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ReportForm_Load_1(object sender, EventArgs e)
        {

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
