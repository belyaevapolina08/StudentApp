namespace StudentApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnSave = new Button();
            btnLoad = new Button();
            btnDelete = new Button();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            datePicker = new DateTimePicker();
            regNumberBox = new TextBox();
            titleBox = new TextBox();
            comboEmployee = new ComboBox();
            comboCategory = new ComboBox();
            txtSearch = new TextBox();
            label6 = new Label();
            btnDynamicAction = new Button();
            btnShowEmployees = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.Location = new Point(12, 335);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 5;
            btnSave.Text = "Добавить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(124, 335);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(130, 29);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Показать всех";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(12, 381);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(284, 83);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(483, 267);
            dataGridView1.TabIndex = 8;
            // 
            // button1
            // 
            button1.Location = new Point(608, 381);
            button1.Name = "button1";
            button1.Size = new Size(159, 29);
            button1.TabIndex = 9;
            button1.Text = "Открыть редактор";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 25);
            label1.Name = "label1";
            label1.Size = new Size(154, 20);
            label1.TabIndex = 10;
            label1.Text = "Название документа";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 83);
            label2.Name = "label2";
            label2.Size = new Size(185, 20);
            label2.TabIndex = 11;
            label2.Text = "Регистрационный номер";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 140);
            label3.Name = "label3";
            label3.Size = new Size(41, 20);
            label3.TabIndex = 12;
            label3.Text = "Дата";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 199);
            label4.Name = "label4";
            label4.Size = new Size(107, 20);
            label4.TabIndex = 13;
            label4.Text = "ID сотрудника";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 262);
            label5.Name = "label5";
            label5.Size = new Size(99, 20);
            label5.TabIndex = 14;
            label5.Text = "ID категории";
            // 
            // datePicker
            // 
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Location = new Point(13, 169);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(250, 27);
            datePicker.TabIndex = 15;
            // 
            // regNumberBox
            // 
            regNumberBox.Location = new Point(12, 103);
            regNumberBox.Name = "regNumberBox";
            regNumberBox.Size = new Size(242, 27);
            regNumberBox.TabIndex = 3;
            // 
            // titleBox
            // 
            titleBox.Location = new Point(12, 45);
            titleBox.Name = "titleBox";
            titleBox.Size = new Size(242, 27);
            titleBox.TabIndex = 2;
            titleBox.Click += titleBox_TextChanged;
            titleBox.TextChanged += titleBox_TextChanged;
            // 
            // comboEmployee
            // 
            comboEmployee.FormattingEnabled = true;
            comboEmployee.Location = new Point(16, 226);
            comboEmployee.Name = "comboEmployee";
            comboEmployee.Size = new Size(247, 28);
            comboEmployee.TabIndex = 16;
            // 
            // comboCategory
            // 
            comboCategory.FormattingEnabled = true;
            comboCategory.Location = new Point(16, 285);
            comboCategory.Name = "comboCategory";
            comboCategory.Size = new Size(247, 28);
            comboCategory.TabIndex = 17;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(345, 45);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(422, 27);
            txtSearch.TabIndex = 18;
            txtSearch.Click += txtSearch_TextChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(284, 48);
            label6.Name = "label6";
            label6.Size = new Size(55, 20);
            label6.TabIndex = 19;
            label6.Text = "Поиск:";
            // 
            // btnDynamicAction
            // 
            btnDynamicAction.Location = new Point(124, 381);
            btnDynamicAction.Name = "btnDynamicAction";
            btnDynamicAction.Size = new Size(130, 29);
            btnDynamicAction.TabIndex = 20;
            btnDynamicAction.Text = "Заявка";
            btnDynamicAction.UseVisualStyleBackColor = true;
            btnDynamicAction.Click += btnDynamicAction_Click;
            // 
            // btnShowEmployees
            // 
            btnShowEmployees.Location = new Point(410, 381);
            btnShowEmployees.Name = "btnShowEmployees";
            btnShowEmployees.Size = new Size(182, 29);
            btnShowEmployees.TabIndex = 21;
            btnShowEmployees.Text = "Показать сотрудников";
            btnShowEmployees.UseVisualStyleBackColor = true;
            btnShowEmployees.Click += btnShowEmployees_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShowEmployees);
            Controls.Add(btnDynamicAction);
            Controls.Add(label6);
            Controls.Add(txtSearch);
            Controls.Add(comboCategory);
            Controls.Add(comboEmployee);
            Controls.Add(datePicker);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(btnDelete);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(regNumberBox);
            Controls.Add(titleBox);
            Name = "Form1";
            Text = "Рабочая панель";
            Load += Form1_Load;
            Click += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnSave;
        private Button btnLoad;
        private Button btnDelete;
        private DataGridView dataGridView1;
        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private DateTimePicker datePicker;
        private TextBox regNumberBox;
        private TextBox titleBox;
        private ComboBox comboEmployee;
        private ComboBox comboCategory;
        private TextBox txtSearch;
        private Label label6;
        private Button btnDynamicAction;
        private Button btnShowEmployees;
    }
}