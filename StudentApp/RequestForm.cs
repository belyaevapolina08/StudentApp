using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace StudentApp
{
    public partial class RequestForm : Form
    {
        public int DocumentID { get; set; }
        string connStr = "server=localhost;port=3306;database=electronicarchive;user=belka;password=Polina2901;charset=utf8mb4;";

        public RequestForm()
        {
            InitializeComponent();
        }

        private void RequestForm_Load(object sender, EventArgs e)
        {
            // При открытии формы подтягиваем название документа
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "SELECT title FROM Documents WHERE document_id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", DocumentID);
                        object result = cmd.ExecuteScalar();
                        if (result != null) txtDocTitle.Text = result.ToString();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtReason.Text == "")
            {
                MessageBox.Show("Укажите причину запроса!");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Requests (employee_id, document_id, request_type, status) 
                           VALUES (2, @doc, @reason, 'Pending')";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@doc", DocumentID);
                        cmd.Parameters.AddWithValue("@reason", txtReason.Text);

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Заявка успешно отправлена администратору!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ОШИБКА БАЗЫ ДАННЫХ: " + ex.Message);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}