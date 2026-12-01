using System;
using System.Windows.Forms;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class MainForm : Form
    {
        private readonly CurrentUser _user;

        // Конструктор, который принимает пользователя (лечит ошибку CS1729)
        public MainForm(CurrentUser user)
        {
            InitializeComponent();
            _user = user;
            ApplyRolePermissions();
        }

        private void ApplyRolePermissions()
        {
            lblUser.Text = $"Добро пожаловать, {_user.FullName} ({_user.Role})";
            btnPayments.Visible = _user.Role == "Бухгалтер" || _user.Role == "Администратор";
        }

        private void btnApplications_Click(object sender, EventArgs e)
        {
            new ApplicationForm().ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Используем полное имя, чтобы C# не путался (лечит ошибку CS0104)
            System.Windows.Forms.Application.Exit();
        }
        private void btnPayments_Click(object sender, EventArgs e)
        {
            new PaymentsForm().ShowDialog(); // Открываем окно платежей
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            new ClientsForm().ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportForm reportForm = new ReportForm();
            reportForm.Show();
        }
    }
}