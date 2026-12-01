using System;
using System.Windows.Forms;
using TravelAgency.Services;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class PaymentForm : Form
    {
        private readonly PaymentService _service = new PaymentService();
        private readonly int _applicationId;
        private decimal _remainder;

        public PaymentForm(int applicationId)
        {
            InitializeComponent();
            _applicationId = applicationId;
            _remainder = _service.GetRemainder(applicationId);

            lblRemainder.Text = $"Остаток к оплате: {_remainder:N2} руб.";

            cmbPaymentType.Items.AddRange(new[] { "Аванс", "Доплата", "Возврат" });
            cmbPaymentType.SelectedIndex = 0;

            cmbMethod.Items.AddRange(new[] { "Наличные", "Карта", "Безналичный расчёт" });
            cmbMethod.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректную сумму.");
                return;
            }

            var payment = new Payment
            {
                ApplicationID = _applicationId,
                PaymentType = cmbPaymentType.SelectedItem.ToString(),
                Amount = amount,
                AgencyFee = amount * 0.10m, // 10% агентских
                PaymentMethod = cmbMethod.SelectedItem?.ToString()
            };

            if (_service.RegisterPayment(payment, out string error))
            {
                MessageBox.Show("Платёж успешно зарегистрирован!");
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}