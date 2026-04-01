namespace CalculatorClient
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
            this.labelTitle = new System.Windows.Forms.Label();
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNum1 = new System.Windows.Forms.TextBox();
            this.txtNum2 = new System.Windows.Forms.TextBox();

            this.groupBoxAction = new System.Windows.Forms.GroupBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSubtract = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btnDivide = new System.Windows.Forms.Button();

            this.label3 = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();

            this.SuspendLayout();

            // ===== TITLE =====
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(230, 20);
            this.labelTitle.Text = "CALCULATOR SERVICE";

            // ===== GROUP INPUT =====
            this.groupBoxInput.Text = "Nhập số";
            this.groupBoxInput.Location = new System.Drawing.Point(200, 70);
            this.groupBoxInput.Size = new System.Drawing.Size(300, 120);

            // label1
            this.label1.Text = "Số 1:";
            this.label1.Location = new System.Drawing.Point(20, 30);

            // txtNum1
            this.txtNum1.Location = new System.Drawing.Point(100, 30);
            this.txtNum1.Size = new System.Drawing.Size(150, 22);

            // label2
            this.label2.Text = "Số 2:";
            this.label2.Location = new System.Drawing.Point(20, 70);

            // txtNum2
            this.txtNum2.Location = new System.Drawing.Point(100, 70);
            this.txtNum2.Size = new System.Drawing.Size(150, 22);

            this.groupBoxInput.Controls.Add(this.label1);
            this.groupBoxInput.Controls.Add(this.label2);
            this.groupBoxInput.Controls.Add(this.txtNum1);
            this.groupBoxInput.Controls.Add(this.txtNum2);

            // ===== GROUP ACTION =====
            this.groupBoxAction.Text = "Phép toán";
            this.groupBoxAction.Location = new System.Drawing.Point(200, 200);
            this.groupBoxAction.Size = new System.Drawing.Size(300, 100);

            int btnWidth = 60;
            int spacing = 10;

            // +
            this.btnAdd.Text = "+";
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAdd.Size = new System.Drawing.Size(btnWidth, 40);
            this.btnAdd.Location = new System.Drawing.Point(10, 30);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // -
            this.btnSubtract.Text = "-";
            this.btnSubtract.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSubtract.Size = new System.Drawing.Size(btnWidth, 40);
            this.btnSubtract.Location = new System.Drawing.Point(80, 30);
            this.btnSubtract.Click += new System.EventHandler(this.btnSubtract_Click);

            // x
            this.btnMultiply.Text = "×";
            this.btnMultiply.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnMultiply.Size = new System.Drawing.Size(btnWidth, 40);
            this.btnMultiply.Location = new System.Drawing.Point(150, 30);
            this.btnMultiply.Click += new System.EventHandler(this.btnMultiply_Click);

            // ÷
            this.btnDivide.Text = "÷";
            this.btnDivide.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDivide.Size = new System.Drawing.Size(btnWidth, 40);
            this.btnDivide.Location = new System.Drawing.Point(220, 30);
            this.btnDivide.Click += new System.EventHandler(this.btnDivide_Click);

            this.groupBoxAction.Controls.Add(this.btnAdd);
            this.groupBoxAction.Controls.Add(this.btnSubtract);
            this.groupBoxAction.Controls.Add(this.btnMultiply);
            this.groupBoxAction.Controls.Add(this.btnDivide);

            // ===== RESULT =====
            this.label3.Text = "Kết quả:";
            this.label3.Location = new System.Drawing.Point(230, 320);
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F);

            this.txtResult.Location = new System.Drawing.Point(310, 320);
            this.txtResult.Size = new System.Drawing.Size(150, 25);
            this.txtResult.ReadOnly = true;
            this.txtResult.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

            // ===== FORM =====
            this.ClientSize = new System.Drawing.Size(700, 400);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.groupBoxInput);
            this.Controls.Add(this.groupBoxAction);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtResult);

            this.Text = "Calculator Client";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNum1;
        private System.Windows.Forms.TextBox txtNum2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.GroupBox groupBoxAction;
    }
}

