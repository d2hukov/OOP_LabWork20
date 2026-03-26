namespace LabWork20
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.Label lblResult;

        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtC;

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.lblC = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();

            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();

            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // lblA
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(20, 20);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(18, 15);
            this.lblA.TabIndex = 0;
            this.lblA.Text = "a:";

            // txtA
            this.txtA.Location = new System.Drawing.Point(70, 17);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(150, 23);
            this.txtA.TabIndex = 1;

            // lblB
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(20, 60);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(18, 15);
            this.lblB.TabIndex = 2;
            this.lblB.Text = "b:";

            // txtB
            this.txtB.Location = new System.Drawing.Point(70, 57);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(150, 23);
            this.txtB.TabIndex = 3;

            // lblC
            this.lblC.AutoSize = true;
            this.lblC.Location = new System.Drawing.Point(20, 100);
            this.lblC.Name = "lblC";
            this.lblC.Size = new System.Drawing.Size(17, 15);
            this.lblC.TabIndex = 4;
            this.lblC.Text = "c:";

            // txtC
            this.txtC.Location = new System.Drawing.Point(70, 97);
            this.txtC.Name = "txtC";
            this.txtC.Size = new System.Drawing.Size(150, 23);
            this.txtC.TabIndex = 5;

            // btnCalculate
            this.btnCalculate.Location = new System.Drawing.Point(20, 145);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(100, 30);
            this.btnCalculate.TabIndex = 6;
            this.btnCalculate.Text = "Обчислити";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(135, 145);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(85, 30);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblResult
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(20, 195);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(67, 15);
            this.lblResult.TabIndex = 8;
            this.lblResult.Text = "Результат:";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(260, 240);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtC);
            this.Controls.Add(this.lblC);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblA);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Квадратне рівняння";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}