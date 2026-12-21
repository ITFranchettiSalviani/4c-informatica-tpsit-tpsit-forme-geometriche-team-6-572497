namespace FormeGeometriche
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
            label1 = new Label();
            cmbFigura = new ComboBox();
            label2 = new Label();
            txtMisura = new TextBox();
            btnCalcola = new Button();
            lblArea = new Label();
            lblPerimetro = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 29);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 0;
            label1.Text = "Scegli la figura";
            label1.Click += label1_Click;
            // 
            // cmbFigura
            // 
            cmbFigura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFigura.FormattingEnabled = true;
            cmbFigura.Items.AddRange(new object[] { "Quadrato", "Cerchio", "Triangolo Equilatero" });
            cmbFigura.Location = new Point(151, 26);
            cmbFigura.Name = "cmbFigura";
            cmbFigura.Size = new Size(121, 23);
            cmbFigura.TabIndex = 1;
            cmbFigura.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 83);
            label2.Name = "label2";
            label2.Size = new Size(179, 15);
            label2.TabIndex = 2;
            label2.Text = "Inserisci la misura (lato / raggio):";
            // 
            // txtMisura
            // 
            txtMisura.Location = new Point(242, 75);
            txtMisura.Name = "txtMisura";
            txtMisura.Size = new Size(100, 23);
            txtMisura.TabIndex = 3;
            // 
            // btnCalcola
            // 
            btnCalcola.Location = new Point(389, 62);
            btnCalcola.Name = "btnCalcola";
            btnCalcola.Size = new Size(124, 46);
            btnCalcola.TabIndex = 4;
            btnCalcola.Text = "Calcola";
            btnCalcola.UseVisualStyleBackColor = true;
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Location = new Point(40, 132);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(36, 15);
            lblArea.TabIndex = 5;
            lblArea.Text = "Area-";
            // 
            // lblPerimetro
            // 
            lblPerimetro.AutoSize = true;
            lblPerimetro.Location = new Point(40, 170);
            lblPerimetro.Name = "lblPerimetro";
            lblPerimetro.Size = new Size(67, 15);
            lblPerimetro.TabIndex = 6;
            lblPerimetro.Text = "Perimetro -";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPerimetro);
            Controls.Add(lblArea);
            Controls.Add(btnCalcola);
            Controls.Add(txtMisura);
            Controls.Add(label2);
            Controls.Add(cmbFigura);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbFigura;
        private Label label2;
        private TextBox txtMisura;
        private Button btnCalcola;
        private Label lblArea;
        private Label lblPerimetro;
    }
}
