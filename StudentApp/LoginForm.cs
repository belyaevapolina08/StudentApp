using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;
using iText.Svg.Renderers.Impl;

namespace StudentApp
{
    public partial class LoginForm : Form
    {
        private int loginAttempts = 0;
        public string UserRole = "Employee";
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (textBoxLogin.Text == "" || textBoxPassword.Text == "")
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            try
            {
                string connStr = "server=localhost;port=3306;database=electronicarchive;user=belka;password=Polina2901;charset=utf8mb4;";
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string sql = "SELECT role FROM Employees WHERE login = @login AND password = @pass";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", textBoxLogin.Text);
                        cmd.Parameters.AddWithValue("@pass", GetHash(textBoxPassword.Text));

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            UserRole = result.ToString();
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            loginAttempts++;
                            MessageBox.Show($"Неверный логин или пароль! Попытка {loginAttempts} из 3.");

                            if (loginAttempts >= 3)
                            {
                                MessageBox.Show("Превышено количество попыток. Программа будет закрыта.");
                                Application.Exit();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message);
            }
        }
        private string GetHash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }

}
