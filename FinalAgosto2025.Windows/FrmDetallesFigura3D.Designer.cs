namespace FinalAgosto2025.Windows
{
    partial class FrmDetallesFigura3D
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
            BtnOK = new Button();
            label1 = new Label();
            TxtTipoFigura = new TextBox();
            label2 = new Label();
            TxtMaterial = new TextBox();
            LblLado = new Label();
            TxtLado = new TextBox();
            LblRadio = new Label();
            TxtRadio = new TextBox();
            LblAltura = new Label();
            TxtAltura = new TextBox();
            LblVolumen = new Label();
            TxtVolumen = new TextBox();
            LblSuperficie = new Label();
            TxtSuperficie = new TextBox();
            SuspendLayout();
            // 
            // BtnOK
            // 
            BtnOK.Image = Properties.Resources.ok_24px;
            BtnOK.Location = new Point(157, 336);
            BtnOK.Name = "BtnOK";
            BtnOK.Size = new Size(97, 71);
            BtnOK.TabIndex = 1;
            BtnOK.Text = "OK";
            BtnOK.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnOK.UseVisualStyleBackColor = true;
            BtnOK.Click += BtnOK_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 36);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 2;
            label1.Text = "Tipo de Figura:";
            // 
            // TxtTipoFigura
            // 
            TxtTipoFigura.Location = new Point(148, 33);
            TxtTipoFigura.Name = "TxtTipoFigura";
            TxtTipoFigura.ReadOnly = true;
            TxtTipoFigura.Size = new Size(218, 23);
            TxtTipoFigura.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 76);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 2;
            label2.Text = "Material:";
            // 
            // TxtMaterial
            // 
            TxtMaterial.Location = new Point(148, 73);
            TxtMaterial.Name = "TxtMaterial";
            TxtMaterial.ReadOnly = true;
            TxtMaterial.Size = new Size(218, 23);
            TxtMaterial.TabIndex = 3;
            // 
            // LblLado
            // 
            LblLado.AutoSize = true;
            LblLado.Location = new Point(57, 116);
            LblLado.Name = "LblLado";
            LblLado.Size = new Size(36, 15);
            LblLado.TabIndex = 2;
            LblLado.Text = "Lado:";
            // 
            // TxtLado
            // 
            TxtLado.Location = new Point(148, 113);
            TxtLado.Name = "TxtLado";
            TxtLado.ReadOnly = true;
            TxtLado.Size = new Size(218, 23);
            TxtLado.TabIndex = 3;
            // 
            // LblRadio
            // 
            LblRadio.AutoSize = true;
            LblRadio.Location = new Point(57, 158);
            LblRadio.Name = "LblRadio";
            LblRadio.Size = new Size(40, 15);
            LblRadio.TabIndex = 2;
            LblRadio.Text = "Radio:";
            // 
            // TxtRadio
            // 
            TxtRadio.Location = new Point(148, 155);
            TxtRadio.Name = "TxtRadio";
            TxtRadio.ReadOnly = true;
            TxtRadio.Size = new Size(218, 23);
            TxtRadio.TabIndex = 3;
            // 
            // LblAltura
            // 
            LblAltura.AutoSize = true;
            LblAltura.Location = new Point(57, 201);
            LblAltura.Name = "LblAltura";
            LblAltura.Size = new Size(42, 15);
            LblAltura.TabIndex = 2;
            LblAltura.Text = "Altura:";
            // 
            // TxtAltura
            // 
            TxtAltura.Location = new Point(148, 198);
            TxtAltura.Name = "TxtAltura";
            TxtAltura.ReadOnly = true;
            TxtAltura.Size = new Size(218, 23);
            TxtAltura.TabIndex = 3;
            // 
            // LblVolumen
            // 
            LblVolumen.AutoSize = true;
            LblVolumen.Location = new Point(57, 243);
            LblVolumen.Name = "LblVolumen";
            LblVolumen.Size = new Size(57, 15);
            LblVolumen.TabIndex = 2;
            LblVolumen.Text = "Volumen:";
            // 
            // TxtVolumen
            // 
            TxtVolumen.Location = new Point(148, 240);
            TxtVolumen.Name = "TxtVolumen";
            TxtVolumen.ReadOnly = true;
            TxtVolumen.Size = new Size(218, 23);
            TxtVolumen.TabIndex = 3;
            // 
            // LblSuperficie
            // 
            LblSuperficie.AutoSize = true;
            LblSuperficie.Location = new Point(57, 287);
            LblSuperficie.Name = "LblSuperficie";
            LblSuperficie.Size = new Size(62, 15);
            LblSuperficie.TabIndex = 2;
            LblSuperficie.Text = "Superficie:";
            // 
            // TxtSuperficie
            // 
            TxtSuperficie.Location = new Point(148, 284);
            TxtSuperficie.Name = "TxtSuperficie";
            TxtSuperficie.ReadOnly = true;
            TxtSuperficie.Size = new Size(218, 23);
            TxtSuperficie.TabIndex = 3;
            // 
            // FrmDetallesFigura3D
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 427);
            Controls.Add(TxtSuperficie);
            Controls.Add(LblSuperficie);
            Controls.Add(TxtVolumen);
            Controls.Add(LblVolumen);
            Controls.Add(TxtAltura);
            Controls.Add(LblAltura);
            Controls.Add(TxtRadio);
            Controls.Add(LblRadio);
            Controls.Add(TxtLado);
            Controls.Add(LblLado);
            Controls.Add(TxtMaterial);
            Controls.Add(label2);
            Controls.Add(TxtTipoFigura);
            Controls.Add(label1);
            Controls.Add(BtnOK);
            MaximumSize = new Size(450, 466);
            MinimumSize = new Size(450, 466);
            Name = "FrmDetallesFigura3D";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmDetalles";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnOK;
        private Label label1;
        private TextBox TxtTipoFigura;
        private Label label2;
        private TextBox TxtMaterial;
        private Label LblLado;
        private TextBox TxtLado;
        private Label LblRadio;
        private TextBox TxtRadio;
        private Label LblAltura;
        private TextBox TxtAltura;
        private Label LblVolumen;
        private TextBox TxtVolumen;
        private Label LblSuperficie;
        private TextBox TxtSuperficie;
    }
}