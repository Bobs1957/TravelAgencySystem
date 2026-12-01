using System;
using System.Windows.Forms;
using TravelAgency.Data;
using TravelAgency.Models;
using System.Data.SqlClient;

namespace TravelAgency.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Запрос к базе данных
            const string sql = @"
                SELECT u.UserID, u.Login, r.RoleName, e.FullName
                FROM Users u
                JOIN Roles r ON u.RoleID = r.RoleID
                JOIN Employees e ON u.EmployeeID = e.EmployeeID
                WHERE u.Login = @Login AND u.PasswordHash = @Pwd AND u.IsActive = 1";

            try
            {
                using (var conn = DbConnection.GetConnection())
                using (var cmd = new SqlCommand(sql, conn))
                {
                    // Передаем данные из текстовых полей
                    cmd.Parameters.AddWithValue("@Login", txtLogin.Text.Trim());
                    cmd.Parameters.AddWithValue("@Pwd", txtPassword.Text);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var user = new CurrentUser
                            {
                                UserID = (int)reader["UserID"],
                                Login = reader["Login"].ToString(),
                                Role = reader["RoleName"].ToString(),
                                FullName = reader["FullName"].ToString()
                            };

                            this.Hide();
                            new MainForm(user).ShowDialog(); // Вот здесь мы вызываем MainForm!
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе: " + ex.Message, "Ошибка");
            }
        }
    }
}