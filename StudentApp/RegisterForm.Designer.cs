namespace StudentApp
{
    partial class RegisterForm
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
            textBoxName = new TextBox();
            textBoxEmail = new TextBox();
            groupBox1 = new GroupBox();
            radioMale = new RadioButton();
            radioFemale = new RadioButton();
            textBoxLogin = new TextBox();
            textBoxPassword = new TextBox();
            buttonRegister = new Button();
            buttonCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(27, 52);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(431, 27);
            textBoxName.TabIndex = 0;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(27, 106);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(431, 27);
            textBoxEmail.TabIndex = 1;
            textBoxEmail.TextChanged += textBoxEmail_TextChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioMale);
            groupBox1.Controls.Add(radioFemale);
            groupBox1.Location = new Point(27, 159);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 125);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Пол:";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // radioMale
            // 
            radioMale.AutoSize = true;
            radioMale.Location = new Point(18, 82);
            radioMale.Name = "radioMale";
            radioMale.Size = new Size(43, 24);
            radioMale.TabIndex = 1;
            radioMale.TabStop = true;
            radioMale.Text = "М";
            radioMale.UseVisualStyleBackColor = true;
            // 
            // radioFemale
            // 
            radioFemale.AutoSize = true;
            radioFemale.Location = new Point(17, 43);
            radioFemale.Name = "radioFemale";
            radioFemale.Size = new Size(43, 24);
            radioFemale.TabIndex = 0;
            radioFemale.TabStop = true;
            radioFemale.Text = "Ж";
            radioFemale.UseVisualStyleBackColor = true;
            // 
            // textBoxLogin
            // 
            textBoxLogin.Location = new Point(27, 319);
            textBoxLogin.Name = "textBoxLogin";
            textBoxLogin.Size = new Size(188, 27);
            textBoxLogin.TabIndex = 4;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(274, 319);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = '*';
            textBoxPassword.Size = new Size(184, 27);
            textBoxPassword.TabIndex = 5;
            // 
            // buttonRegister
            // 
            buttonRegister.Location = new Point(27, 378);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(188, 45);
            buttonRegister.TabIndex = 6;
            buttonRegister.Text = "Зарегистрироваться";
            buttonRegister.UseVisualStyleBackColor = true;
            buttonRegister.Click += buttonRegister_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(274, 378);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(184, 45);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 31);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 8;
            label1.Text = "ФИО";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 86);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 9;
            label2.Text = "E-mail";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 296);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 10;
            label3.Text = "Логин";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(274, 296);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 11;
            label4.Text = "Пароль";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonCancel);
            Controls.Add(buttonRegister);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxLogin);
            Controls.Add(groupBox1);
            Controls.Add(textBoxEmail);
            Controls.Add(textBoxName);
            Name = "RegisterForm";
            Text = "Регистрация";
            Load += RegisterForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxName;
        private TextBox textBoxEmail;
        private GroupBox groupBox1;
        private RadioButton radioMale;
        private RadioButton radioFemale;
        private TextBox textBoxLogin;
        private TextBox textBoxPassword;
        private Button buttonRegister;
        private Button buttonCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}