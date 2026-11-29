namespace StudentApp
{
    partial class RequestForm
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
            label1 = new Label();
            label2 = new Label();
            txtDocTitle = new TextBox();
            label3 = new Label();
            txtReason = new TextBox();
            btnSubmit = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(212, 68);
            label1.Name = "label1";
            label1.Size = new Size(385, 37);
            label1.TabIndex = 0;
            label1.Text = "Заявка на доступ к документу";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 140);
            label2.Name = "label2";
            label2.Size = new Size(154, 20);
            label2.TabIndex = 1;
            label2.Text = "Название документа";
            // 
            // txtDocTitle
            // 
            txtDocTitle.Location = new Point(52, 172);
            txtDocTitle.Name = "txtDocTitle";
            txtDocTitle.Size = new Size(699, 27);
            txtDocTitle.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 222);
            label3.Name = "label3";
            label3.Size = new Size(136, 20);
            label3.TabIndex = 3;
            label3.Text = "Причина запроса:";
            // 
            // txtReason
            // 
            txtReason.Location = new Point(54, 258);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(697, 92);
            txtReason.TabIndex = 4;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(97, 388);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(262, 29);
            btnSubmit.TabIndex = 5;
            btnSubmit.Text = "Отправить";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(460, 388);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(262, 29);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // RequestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(txtReason);
            Controls.Add(label3);
            Controls.Add(txtDocTitle);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RequestForm";
            Text = "Подать заявку";
            Load += RequestForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtDocTitle;
        private Label label3;
        private TextBox txtReason;
        private Button btnSubmit;
        private Button btnCancel;
    }
}