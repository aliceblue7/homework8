namespace Comunity
{
    partial class SetUserInfoForm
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            TxtPib = new TextBox();
            TxtPhone = new TextBox();
            label2 = new Label();
            TxtAge = new TextBox();
            label3 = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            errorPro1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorPro1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(20, 31);
            label1.Name = "label1";
            label1.Size = new Size(45, 25);
            label1.TabIndex = 0;
            label1.Text = "ПІБ";
            // 
            // TxtPib
            // 
            TxtPib.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            TxtPib.Location = new Point(121, 28);
            TxtPib.Name = "TxtPib";
            TxtPib.Size = new Size(511, 33);
            TxtPib.TabIndex = 1;
            // 
            // TxtPhone
            // 
            TxtPhone.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            TxtPhone.Location = new Point(121, 78);
            TxtPhone.Name = "TxtPhone";
            TxtPhone.Size = new Size(511, 33);
            TxtPhone.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(20, 81);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 2;
            label2.Text = "Телефон";
            // 
            // TxtAge
            // 
            TxtAge.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            TxtAge.Location = new Point(121, 129);
            TxtAge.Name = "TxtAge";
            TxtAge.Size = new Size(511, 33);
            TxtAge.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(20, 132);
            label3.Name = "label3";
            label3.Size = new Size(40, 25);
            label3.TabIndex = 4;
            label3.Text = "Вік";
            // 
            // btnSave
            // 
            btnSave.ForeColor = Color.SeaGreen;
            btnSave.Location = new Point(141, 251);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(115, 63);
            btnSave.TabIndex = 6;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.ForeColor = Color.DarkRed;
            btnCancel.Location = new Point(388, 251);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 63);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // errorPro1
            // 
            errorPro1.ContainerControl = this;
            // 
            // SetUserInfoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(649, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(TxtAge);
            Controls.Add(label3);
            Controls.Add(TxtPhone);
            Controls.Add(label2);
            Controls.Add(TxtPib);
            Controls.Add(label1);
            Name = "SetUserInfoForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Вказати інформацію";
            ((System.ComponentModel.ISupportInitialize)errorPro1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox TxtPib;
        private TextBox TxtPhone;
        private Label label2;
        private TextBox TxtAge;
        private Label label3;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorPro1;
    }
}