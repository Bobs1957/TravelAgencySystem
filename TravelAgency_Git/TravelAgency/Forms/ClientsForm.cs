using System.Windows.Forms;
using TravelAgency.Data;

namespace TravelAgency.Forms
{
    public partial class ClientsForm : Form
    {
        public ClientsForm()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            var repo = new ClientRepository();
            dgvClients.DataSource = repo.GetAll();

            // Прячем ID и делаем заголовки красивыми
            if (dgvClients.Columns["ClientID"] != null) dgvClients.Columns["ClientID"].Visible = false;

            if (dgvClients.Columns["FullName"] != null) dgvClients.Columns["FullName"].HeaderText = "ФИО Клиента";
            if (dgvClients.Columns["Phone"] != null) dgvClients.Columns["Phone"].HeaderText = "Телефон";
            if (dgvClients.Columns["Email"] != null) dgvClients.Columns["Email"].HeaderText = "Email";
            if (dgvClients.Columns["PassportSeries"] != null) dgvClients.Columns["PassportSeries"].HeaderText = "Серия паспорта";
            if (dgvClients.Columns["PassportNumber"] != null) dgvClients.Columns["PassportNumber"].HeaderText = "Номер паспорта";
        }
    }
}