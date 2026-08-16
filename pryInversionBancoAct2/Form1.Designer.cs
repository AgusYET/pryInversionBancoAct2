namespace pryInversionBancoAct2
{
    partial class InversionDelBanco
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
            label1 = new Label();
            txtCapital = new TextBox();
            btnCalcularInversion = new Button();
            lblResultadoInversion = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(137, 150);
            label1.Name = "label1";
            label1.Size = new Size(142, 20);
            label1.TabIndex = 0;
            label1.Text = "Capital a invertir  ->";
            label1.Click += label1_Click;
            // 
            // txtCapital
            // 
            txtCapital.Location = new Point(305, 147);
            txtCapital.Name = "txtCapital";
            txtCapital.Size = new Size(216, 27);
            txtCapital.TabIndex = 1;
            // 
            // btnCalcularInversion
            // 
            btnCalcularInversion.Location = new Point(338, 210);
            btnCalcularInversion.Name = "btnCalcularInversion";
            btnCalcularInversion.Size = new Size(156, 84);
            btnCalcularInversion.TabIndex = 2;
            btnCalcularInversion.Text = "Calcular Ganancia";
            btnCalcularInversion.UseVisualStyleBackColor = true;
            btnCalcularInversion.Click += btnCalcularInversion_Click;
            // 
            // lblResultadoInversion
            // 
            lblResultadoInversion.AutoSize = true;
            lblResultadoInversion.Location = new Point(183, 356);
            lblResultadoInversion.Name = "lblResultadoInversion";
            lblResultadoInversion.Size = new Size(21, 20);
            lblResultadoInversion.TabIndex = 3;
            lblResultadoInversion.Text = "\"\"";
            // 
            // InversionDelBanco
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GrayText;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResultadoInversion);
            Controls.Add(btnCalcularInversion);
            Controls.Add(txtCapital);
            Controls.Add(label1);
            Name = "InversionDelBanco";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCapital;
        private Button btnCalcularInversion;
        private Label lblResultadoInversion;
    }
}
