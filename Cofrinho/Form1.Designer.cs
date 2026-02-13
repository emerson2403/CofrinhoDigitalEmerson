namespace Cofrinho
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
            textBox1 = new TextBox();
            btnDepositar = new Button();
            btnSacar = new Button();
            lblSaldo = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(170, 81);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(130, 23);
            textBox1.TabIndex = 0;
            // 
            // btnDepositar
            // 
            btnDepositar.Location = new Point(111, 138);
            btnDepositar.Name = "btnDepositar";
            btnDepositar.Size = new Size(100, 43);
            btnDepositar.TabIndex = 1;
            btnDepositar.Text = "Depositar";
            btnDepositar.UseVisualStyleBackColor = true;
            btnDepositar.Click += btnDepositar_Click;
            // 
            // btnSacar
            // 
            btnSacar.Location = new Point(253, 138);
            btnSacar.Name = "btnSacar";
            btnSacar.Size = new Size(100, 43);
            btnSacar.TabIndex = 1;
            btnSacar.Text = "Sacar";
            btnSacar.UseVisualStyleBackColor = true;
            btnSacar.Click += btnSacar_Click;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(40, 33);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(73, 15);
            lblSaldo.TabIndex = 2;
            lblSaldo.Text = "Saldo R$0,00";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tomato;
            ClientSize = new Size(494, 316);
            Controls.Add(lblSaldo);
            Controls.Add(btnSacar);
            Controls.Add(btnDepositar);
            Controls.Add(textBox1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btnDepositar;
        private Button btnSacar;
        private Label lblSaldo;
    }
}
