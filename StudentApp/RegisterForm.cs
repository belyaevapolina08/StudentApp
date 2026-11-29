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

namespace StudentApp
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {

        }
        private void buttonRegister_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text == "" || textBoxEmail.Text == "" || textBoxLogin.Text == "" || textBoxPassword.Text == "")
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ПРОВЕРКА ДЛИНЫ ПАРОЛЯ (перенесли сюда, до сохранения)
            if (textBoxPassword.Text.Length < 5)
            {
                MessageBox.Show("Пароль должен быть не менее 5 символов!");
                return;
            }

            string gender = radioMale.Checked ? "Male" : "Female";

            // РАЗБИВАЕМ ФИО НА ЧАСТИ
            // Предполагаем, что пользователь вводит: "Фамилия Имя Отчество" (через пробел)
            string[] fioParts = textBoxName.Text.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string lastName = fioParts.Length > 0 ? fioParts[0] : ""; // Фамилия
            string firstName = fioParts.Length > 1 ? fioParts[1] : ""; // Имя
            string middleName = fioParts.Length > 2 ? fioParts[2] : ""; // Отчество (если есть)

            try
            {
                string connStr = "server=localhost;port=3306;database=electronicarchive;user=belka;password=Polina2901;charset=utf8mb4;";
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // Проверка логина
                    string checkSql = "SELECT COUNT(*) FROM Employees WHERE login = @login";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@login", textBoxLogin.Text);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Такой логин уже занят! Придумайте другой.");
                            return;
                        }
                    }

                    // Вставляем данные с 7 параметрами
                    string sql = "INSERT INTO Employees (last_name, first_name, middle_name, email, login, password, gender) VALUES (@last, @first, @middle, @email, @login, @pass, @gender)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@last", lastName);
                        cmd.Parameters.AddWithValue("@first", firstName);
                        // Если отчества нет, записываем пустую строку или DBNull
                        cmd.Parameters.AddWithValue("@middle", string.IsNullOrEmpty(middleName) ? (object)DBNull.Value : middleName);

                        string encryptedEmail = CryptoHelper.Encrypt(textBoxEmail.Text, 3);
                        cmd.Parameters.AddWithValue("@email", encryptedEmail);
                        cmd.Parameters.AddWithValue("@login", textBoxLogin.Text);
                        cmd.Parameters.AddWithValue("@pass", GetHash(textBoxPassword.Text));
                        cmd.Parameters.AddWithValue("@gender", gender);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Сотрудник успешно зарегистрирован!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMsg += "\n--- ДЕТАЛИ ---\n" + ex.InnerException.Message;
                }
                MessageBox.Show("Ошибка: " + errorMsg);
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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}