namespace BMIWinFormsApp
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
            btnCalculate = new Button();
            btnReset = new Button();
            label1 = new Label();
            label2 = new Label();
            txtWeight = new TextBox();
            txtHeight = new TextBox();
            lblResult = new Label();
            rbMale = new RadioButton();
            rbFemale = new RadioButton();
            SuspendLayout();
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(931, 163);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(216, 98);
            btnCalculate.TabIndex = 0;
            btnCalculate.Text = "BMI";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnReset
            // 
            btnReset.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReset.Location = new Point(931, 301);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(216, 98);
            btnReset.TabIndex = 1;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(167, 202);
            label1.Name = "label1";
            label1.Size = new Size(133, 48);
            label1.TabIndex = 2;
            label1.Text = "น้ำหนัก (Kg.)";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(410, 202);
            label2.Name = "label2";
            label2.Size = new Size(172, 48);
            label2.TabIndex = 3;
            label2.Text = "ส่วนสูง(cm.)";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtWeight
            // 
            txtWeight.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtWeight.Location = new Point(167, 266);
            txtWeight.Multiline = true;
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(133, 46);
            txtWeight.TabIndex = 4;
            // 
            // txtHeight
            // 
            txtHeight.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHeight.Location = new Point(410, 266);
            txtHeight.Multiline = true;
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(172, 46);
            txtHeight.TabIndex = 5;
            // 
            // lblResult
            // 
            lblResult.BackColor = SystemColors.Control;
            lblResult.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(167, 454);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(415, 175);
            lblResult.TabIndex = 6;
            // 
            // rbMale
            // 
            rbMale.AutoSize = true;
            rbMale.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbMale.Location = new Point(167, 345);
            rbMale.Name = "rbMale";
            rbMale.Size = new Size(70, 36);
            rbMale.TabIndex = 7;
            rbMale.TabStop = true;
            rbMale.Text = "ชาย";
            rbMale.UseVisualStyleBackColor = true;
            // 
            // rbFemale
            // 
            rbFemale.AutoSize = true;
            rbFemale.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbFemale.Location = new Point(167, 398);
            rbFemale.Name = "rbFemale";
            rbFemale.Size = new Size(75, 36);
            rbFemale.TabIndex = 8;
            rbFemale.TabStop = true;
            rbFemale.Text = "หญิง";
            rbFemale.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1318, 722);
            Controls.Add(rbFemale);
            Controls.Add(rbMale);
            Controls.Add(lblResult);
            Controls.Add(txtHeight);
            Controls.Add(txtWeight);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnReset);
            Controls.Add(btnCalculate);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalculate;
        private Button btnReset;
        private Label label1;
        private Label label2;
        private TextBox txtWeight;
        private TextBox txtHeight;
        private Label lblResult;
        private RadioButton rbMale;
        private RadioButton rbFemale;
    }
}
