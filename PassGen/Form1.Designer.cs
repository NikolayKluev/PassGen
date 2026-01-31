namespace PassGen
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            gen = new Button();
            copy = new Button();
            passLen = new TextBox();
            label2 = new Label();
            textBoxPassword = new TextBox();
            SuspendLayout();
            // 
            // gen
            // 
            gen.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            gen.Location = new Point(139, 180);
            gen.Name = "gen";
            gen.Size = new Size(204, 58);
            gen.TabIndex = 0;
            gen.Text = "Создать";
            gen.UseVisualStyleBackColor = true;
            gen.Click += button1_Click;
            // 
            // copy
            // 
            copy.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            copy.Location = new Point(139, 274);
            copy.Name = "copy";
            copy.Size = new Size(204, 58);
            copy.TabIndex = 2;
            copy.Text = "Копировать";
            copy.UseVisualStyleBackColor = true;
            copy.Click += copy_Click;
            // 
            // passLen
            // 
            passLen.Location = new Point(201, 99);
            passLen.MaxLength = 2;
            passLen.Name = "passLen";
            passLen.Size = new Size(91, 23);
            passLen.TabIndex = 3;
            passLen.TextAlign = HorizontalAlignment.Center;
            passLen.KeyDown += passLen_KeyDown;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 102);
            label2.Name = "label2";
            label2.Size = new Size(142, 15);
            label2.TabIndex = 4;
            label2.Text = "Введите число от 8 до 30";
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(95, 137);
            textBoxPassword.MaxLength = 30;
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.ReadOnly = true;
            textBoxPassword.Size = new Size(307, 23);
            textBoxPassword.TabIndex = 5;
            textBoxPassword.TextAlign = HorizontalAlignment.Center;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(479, 389);
            Controls.Add(textBoxPassword);
            Controls.Add(label2);
            Controls.Add(passLen);
            Controls.Add(copy);
            Controls.Add(gen);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PassGen";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button gen;
        private Button copy;
        private TextBox passLen;
        private Label label2;
        private TextBox textBoxPassword;
    }
}
