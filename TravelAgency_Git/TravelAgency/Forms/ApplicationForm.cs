using System;
using System.Windows.Forms;
using TravelAgency.Data;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class ApplicationForm : Form
    {
        private readonly ApplicationRepository _repo = new ApplicationRepository();

        public ApplicationForm()
        {
            InitializeComponent();
            LoadApplications();
        }

        private void LoadApplications()
        {
            dgvApplications.DataSource = _repo.GetAll();

            // Скрываем системные ID, чтобы они не мешали
            if (dgvApplications.Columns["ApplicationID"] != null) dgvApplications.Columns["ApplicationID"].Visible = false;
            if (dgvApplications.Columns["ClientID"] != null) dgvApplications.Columns["ClientID"].Visible = false;
            if (dgvApplications.Columns["TourID"] != null) dgvApplications.Columns["TourID"].Visible = false;
            if (dgvApplications.Columns["ManagerID"] != null) dgvApplications.Columns["ManagerID"].Visible = false;
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow?.DataBoundItem is TravelAgency.Models.Application app)
            {
                // Открываем форму оплаты и передаем ей ID заявки
                using (var form = new PaymentForm(app.ApplicationID))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadApplications(); // Обновляем таблицу после оплаты
                    }
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите заявку в таблице.");
            }
        }
    } // Эта скобка закрывает сам класс ApplicationForm
} // Эта скобка закрывает пространство имен