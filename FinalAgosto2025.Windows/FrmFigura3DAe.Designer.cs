namespace FinalAgosto2025.Windows
{
    partial class FrmFigura3DAe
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
            BtnOK = new Button();
            BtnCancelar = new Button();
            errorProvider1 = new ErrorProvider(components);
            CboFiguras = new ComboBox();
            label2 = new Label();
            CboMateriales = new ComboBox();
            label1 = new Label();
            LblAltura = new Label();
            LblRadio = new Label();
            LblLado = new Label();
            NudLado = new NumericUpDown();
            NudRadio = new NumericUpDown();
            NudAltura = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NudLado).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NudRadio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NudAltura).BeginInit();
            SuspendLayout();
            // 
            // BtnOK
            // 
            BtnOK.Image = Properties.Resources.ok_24px;
            BtnOK.Location = new Point(62, 316);
            BtnOK.Name = "BtnOK";
            BtnOK.Size = new Size(97, 71);
            BtnOK.TabIndex = 0;
            BtnOK.Text = "OK";
            BtnOK.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnOK.UseVisualStyleBackColor = true;
            BtnOK.Click += BtnOK_Click;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Image = Properties.Resources.cancel_24px;
            BtnCancelar.Location = new Point(493, 316);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(97, 71);
            BtnCancelar.TabIndex = 0;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // CboFiguras
            // 
            CboFiguras.FormattingEnabled = true;
            CboFiguras.Location = new Point(162, 42);
            CboFiguras.Name = "CboFiguras";
            CboFiguras.Size = new Size(121, 23);
            CboFiguras.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(80, 45);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 3;
            label2.Text = "Tipo Figura:";
            // 
            // CboMateriales
            // 
            CboMateriales.FormattingEnabled = true;
            CboMateriales.Location = new Point(162, 80);
            CboMateriales.Name = "CboMateriales";
            CboMateriales.Size = new Size(121, 23);
            CboMateriales.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(96, 83);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 4;
            label1.Text = "Material:";
            // 
            // LblAltura
            // 
            LblAltura.AutoSize = true;
            LblAltura.Location = new Point(107, 201);
            LblAltura.Name = "LblAltura";
            LblAltura.Size = new Size(42, 15);
            LblAltura.TabIndex = 7;
            LblAltura.Text = "Altura:";
            // 
            // LblRadio
            // 
            LblRadio.AutoSize = true;
            LblRadio.Location = new Point(109, 158);
            LblRadio.Name = "LblRadio";
            LblRadio.Size = new Size(40, 15);
            LblRadio.TabIndex = 8;
            LblRadio.Text = "Radio:";
            // 
            // LblLado
            // 
            LblLado.AutoSize = true;
            LblLado.Location = new Point(113, 116);
            LblLado.Name = "LblLado";
            LblLado.Size = new Size(36, 15);
            LblLado.TabIndex = 9;
            LblLado.Text = "Lado:";
            // 
            // NudLado
            // 
            NudLado.Location = new Point(162, 117);
            NudLado.Name = "NudLado";
            NudLado.Size = new Size(120, 23);
            NudLado.TabIndex = 10;
            // 
            // NudRadio
            // 
            NudRadio.Location = new Point(162, 156);
            NudRadio.Name = "NudRadio";
            NudRadio.Size = new Size(120, 23);
            NudRadio.TabIndex = 10;
            // 
            // NudAltura
            // 
            NudAltura.Location = new Point(162, 199);
            NudAltura.Name = "NudAltura";
            NudAltura.Size = new Size(120, 23);
            NudAltura.TabIndex = 10;
            // 
            // FrmFigura3DAe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 450);
            Controls.Add(NudAltura);
            Controls.Add(NudRadio);
            Controls.Add(NudLado);
            Controls.Add(LblAltura);
            Controls.Add(LblRadio);
            Controls.Add(LblLado);
            Controls.Add(CboFiguras);
            Controls.Add(label2);
            Controls.Add(CboMateriales);
            Controls.Add(label1);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnOK);
            MaximumSize = new Size(659, 489);
            MinimumSize = new Size(659, 489);
            Name = "FrmFigura3DAe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmFigura3DAe";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)NudLado).EndInit();
            ((System.ComponentModel.ISupportInitialize)NudRadio).EndInit();
            ((System.ComponentModel.ISupportInitialize)NudAltura).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnOK;
        private Button BtnCancelar;
        private ErrorProvider errorProvider1;
        private ComboBox CboFiguras;
        private Label label2;
        private ComboBox CboMateriales;
        private Label label1;
        private NumericUpDown NudAltura;
        private NumericUpDown NudRadio;
        private NumericUpDown NudLado;
        private Label LblAltura;
        private Label LblRadio;
        private Label LblLado;
    }
}