namespace pryGaidoSP3
{
    partial class frmBoletosFerroviarios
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
            lblDias = new Label();
            lblDistancia = new Label();
            lblBoleteria = new Label();
            mtbDias = new MaskedTextBox();
            mtbDistancia = new MaskedTextBox();
            btnCancelar = new Button();
            btnAceptar = new Button();
            SuspendLayout();
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Font = new Font("Segoe UI", 12F);
            lblDias.Location = new Point(30, 128);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(121, 21);
            lblDias.TabIndex = 0;
            lblDias.Text = "Dias de Estancia";
            // 
            // lblDistancia
            // 
            lblDistancia.AutoSize = true;
            lblDistancia.Font = new Font("Segoe UI", 12F);
            lblDistancia.Location = new Point(30, 95);
            lblDistancia.Name = "lblDistancia";
            lblDistancia.Size = new Size(106, 21);
            lblDistancia.TabIndex = 1;
            lblDistancia.Text = "Distancia(Km)";
            // 
            // lblBoleteria
            // 
            lblBoleteria.AutoSize = true;
            lblBoleteria.Font = new Font("Segoe UI", 16F);
            lblBoleteria.Location = new Point(103, 23);
            lblBoleteria.Name = "lblBoleteria";
            lblBoleteria.Size = new Size(99, 30);
            lblBoleteria.TabIndex = 2;
            lblBoleteria.Text = "Boleteria";
            // 
            // mtbDias
            // 
            mtbDias.Location = new Point(157, 128);
            mtbDias.Mask = "00";
            mtbDias.Name = "mtbDias";
            mtbDias.Size = new Size(126, 23);
            mtbDias.TabIndex = 3;
            // 
            // mtbDistancia
            // 
            mtbDistancia.Location = new Point(157, 97);
            mtbDistancia.Mask = "000";
            mtbDistancia.Name = "mtbDistancia";
            mtbDistancia.Size = new Size(126, 23);
            mtbDistancia.TabIndex = 4;
            mtbDistancia.MaskInputRejected += mtbDistancia_MaskInputRejected;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(127, 213);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(208, 213);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 6;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // frmBoletosFerroviarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(312, 255);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(mtbDistancia);
            Controls.Add(mtbDias);
            Controls.Add(lblBoleteria);
            Controls.Add(lblDistancia);
            Controls.Add(lblDias);
            Name = "frmBoletosFerroviarios";
            Text = "Venta de boletos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDias;
        private Label lblDistancia;
        private Label lblBoleteria;
        private MaskedTextBox mtbDias;
        private MaskedTextBox mtbDistancia;
        private Button btnCancelar;
        private Button btnAceptar;
    }
}
