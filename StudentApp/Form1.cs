using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace StudentApp
{
    public partial class Form1 : Form
    {
        string connStr = "server=localhost;port=3306;database=electronicarchive;user=belka;password=Polina2901;charset=utf8mb4;";
        public string CurrentUserRole = "Employee";

        public Form1()
        {
            InitializeComponent();
        }

        // === 1. ЗАГРУЗКА ДАННЫХ ИЗ БАЗЫ ===
        private void LoadData()
        {
            try
            {
                DataTable table = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    // Выводим документы, подтягиваем автора и категорию, а также флаг секретности
                    string sql = @"SELECT 
                                    d.document_id AS `ID`, 
                                    d.title AS `Название`, 
                                    d.reg_number AS `Рег_номер`, 
                                    d.created_date AS `Дата`, 
                                    c.name AS `Категория`, 
                                    CONCAT(e.last_name, ' ', e.first_name) AS `Автор`,
                                    d.is_secret AS `Секретный`
                                   FROM Documents d
                                   LEFT JOIN Employees e ON d.employee_id = e.employee_id
                                   LEFT JOIN Categories c ON d.category_id = c.category_id";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
                    adapter.Fill(table);
                }
                dataGridView1.DataSource = table;
                LoadComboBoxes();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки: " + ex.Message); }
        }

        // === 2. ЗАПОЛНЕНИЕ СПИСКОВ ===
        private void LoadComboBoxes()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sqlEmp = "SELECT employee_id, CONCAT(last_name, ' ', first_name) AS fio FROM Employees";
                    MySqlDataAdapter daEmp = new MySqlDataAdapter(sqlEmp, conn);
                    DataTable dtEmp = new DataTable();
                    daEmp.Fill(dtEmp);
                    comboEmployee.DataSource = dtEmp;
                    comboEmployee.DisplayMember = "fio";
                    comboEmployee.ValueMember = "employee_id";

                    string sqlCat = "SELECT category_id, name FROM Categories";
                    MySqlDataAdapter daCat = new MySqlDataAdapter(sqlCat, conn);
                    DataTable dtCat = new DataTable();
                    daCat.Fill(dtCat);
                    comboCategory.DataSource = dtCat;
                    comboCategory.DisplayMember = "name";
                    comboCategory.ValueMember = "category_id";
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки списков: " + ex.Message); }
        }

        // === 3. ДОБАВЛЕНИЕ ДОКУМЕНТА ===
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Documents (title, reg_number, created_date, employee_id, category_id) 
                                   VALUES (@title, @reg, @date, @emp, @cat)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", titleBox.Text);
                        cmd.Parameters.AddWithValue("@reg", regNumberBox.Text);
                        cmd.Parameters.AddWithValue("@date", datePicker.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@emp", comboEmployee.SelectedValue);
                        cmd.Parameters.AddWithValue("@cat", comboCategory.SelectedValue);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Документ добавлен!");
                LoadData();
                LogAction("Добавление", "Добавлен документ: " + titleBox.Text);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка добавления: " + ex.Message); }
        }

        // === 4. УДАЛЕНИЕ ДОКУМЕНТА ===
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("Выберите строку!"); return; }
            var cellValue = dataGridView1.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Удалить документ?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.No) return;

            try
            {
                int id = Convert.ToInt32(cellValue);
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    // Удаляем метаданные (если есть)
                    string sqlMeta = "DELETE FROM Metadata WHERE document_id=@id";
                    using (MySqlCommand cmd = new MySqlCommand(sqlMeta, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    // Удаляем сам документ
                    string sqlDoc = "DELETE FROM Documents WHERE document_id=@id";
                    using (MySqlCommand cmd = new MySqlCommand(sqlDoc, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Документ удален!");
                LoadData();
                LogAction("Удаление", "Удален документ с ID: " + id);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
        }

        // === 5. ЖУРНАЛ ДЕЙСТВИЙ ===
        private void LogAction(string action, string details)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "INSERT INTO AuditLog (user_login, action_type, details) VALUES (@login, @action, @details)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", CurrentUserRole);
                        cmd.Parameters.AddWithValue("@action", action);
                        cmd.Parameters.AddWithValue("@details", details);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        // === 6. ЗАГРУЗКА ФОРМЫ (РОЛИ) ===
        private void Form1_Load(object sender, EventArgs e)
        {
            if (CurrentUserRole == "Admin")
            {
                btnSave.Visible = true;
                btnDelete.Visible = true;
                btnDynamicAction.Text = "Посмотреть заявки";
            }
            else
            {
                btnSave.Visible = false;
                btnDelete.Visible = false;
                btnDynamicAction.Text = "Подать заявку";
            }
            btnSave.Enabled = false;
        }

        // === 7. ПОИСК ===
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Format("Название LIKE '%{0}%'", txtSearch.Text);
        }

        // === 8. ДИНАМИЧЕСКАЯ КНОПКА (ЗАЯВКИ) ===
        private void btnDynamicAction_Click(object sender, EventArgs e)
        {
            if (CurrentUserRole == "Admin")
            {
                ShowRequestsForAdmin();
            }
            else
            {
                SubmitRequestForEmployee();
            }
        }

        private void SubmitRequestForEmployee()
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("Выберите документ!"); return; }

            var secretCell = dataGridView1.CurrentRow.Cells["Секретный"].Value;
            int isSecret = (secretCell != null) ? Convert.ToInt32(secretCell) : 0;

            if (isSecret == 1)
            {
                int docId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                RequestForm req = new RequestForm();
                req.DocumentID = docId;
                req.ShowDialog();
            }
            else
            {
                MessageBox.Show("Этот документ не секретный. Заявка не требуется.");
            }
        }

        private void ShowRequestsForAdmin()
        {
            try
            {
                DataTable table = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"SELECT r.request_id AS `ID`, CONCAT(e.last_name, ' ', e.first_name) AS `Сотрудник`,
                                   d.title AS `Документ`, r.request_type AS `Причина`, r.status AS `Статус`
                                   FROM Requests r
                                   LEFT JOIN Employees e ON r.employee_id = e.employee_id
                                   LEFT JOIN Documents d ON r.document_id = d.document_id
                                   WHERE r.status = 'Pending'";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
                    adapter.Fill(table);
                }

                Form viewForm = new Form();
                viewForm.Text = "Заявки на доступ";
                viewForm.Size = new Size(700, 450);
                viewForm.StartPosition = FormStartPosition.CenterScreen;

                DataGridView grid = new DataGridView();
                grid.Dock = DockStyle.Top;
                grid.Height = 350;
                grid.DataSource = table;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                viewForm.Controls.Add(grid);

                Panel panel = new Panel { Dock = DockStyle.Bottom, Height = 60 };
                viewForm.Controls.Add(panel);

                Button btnApprove = new Button { Text = "Одобрить", Dock = DockStyle.Left, Width = 150, BackColor = Color.LightGreen };
                Button btnReject = new Button { Text = "Отклонить", Dock = DockStyle.Left, Width = 150, BackColor = Color.LightCoral };
                panel.Controls.Add(btnApprove);
                panel.Controls.Add(btnReject);

                btnApprove.Click += (s, ev) => UpdateRequestStatus(grid, "Approved");
                btnReject.Click += (s, ev) => UpdateRequestStatus(grid, "Rejected");

                viewForm.ShowDialog();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void UpdateRequestStatus(DataGridView grid, string newStatus)
        {
            if (grid.CurrentRow == null) return;
            int requestId = Convert.ToInt32(grid.CurrentRow.Cells["ID"].Value);

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "UPDATE Requests SET status = @status WHERE request_id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@status", newStatus);
                        cmd.Parameters.AddWithValue("@id", requestId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show($"Заявка {newStatus}!");
                grid.Rows.RemoveAt(grid.CurrentRow.Index);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        // === 9. ВСПОМОГАТЕЛЬНЫЕ КНОПКИ ===
        private void btnLoad_Click(object sender, EventArgs e) { LoadData(); }

        private void button1_Click(object sender, EventArgs e)
        {
            EditorForm editor = new EditorForm();
            editor.ShowDialog();
        }

        private void titleBox_TextChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = !string.IsNullOrWhiteSpace(titleBox.Text);
        }

        private void btnShowEmployees_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable table = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "SELECT employee_id AS `ID`, CONCAT(last_name, ' ', first_name) AS `ФИО`, email AS `Email (Зашифрован)`, role AS `Роль` FROM Employees";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
                    adapter.Fill(table);
                }

                // Теперь расшифруем Email перед показом
                foreach (DataRow row in table.Rows)
                {
                    string encryptedEmail = row["Email (Зашифрован)"].ToString();
                    row["Email (Зашифрован)"] = CryptoHelper.Decrypt(encryptedEmail, 3);
                }
                // Переименуем колонку для красоты
                table.Columns["Email (Зашифрован)"].ColumnName = "Email (Расшифрован)";

                // Создаем окошко на лету
                Form viewForm = new Form();
                viewForm.Text = "Сотрудники (Демонстрация шифрования)";
                viewForm.Size = new Size(600, 400);
                viewForm.StartPosition = FormStartPosition.CenterScreen;
                DataGridView grid = new DataGridView();
                grid.Dock = DockStyle.Fill;
                grid.DataSource = table;
                viewForm.Controls.Add(grid);
                viewForm.ShowDialog();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
    }
}