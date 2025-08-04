namespace FinalAgosto2025.Windows
{
    partial class FrmFiguras3D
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            toolStrip1 = new ToolStrip();
            TsbNuevo = new ToolStripButton();
            TsbBorrar = new ToolStripButton();
            TsbEditar = new ToolStripButton();
            TsbDetalles = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            TsbFiltrar = new ToolStripDropDownButton();
            TcboMateriales = new ToolStripComboBox();
            TsbActualizar = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            TsbOrdenar = new ToolStripDropDownButton();
            porVolumen09ToolStripMenuItem = new ToolStripMenuItem();
            porVolumen90ToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            TsbSalir = new ToolStripButton();
            panelInferior = new Panel();
            TxtCantidadFiguras = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            dgvDatos = new DataGridView();
            colTipoFigura = new DataGridViewTextBoxColumn();
            colMaterial = new DataGridViewTextBoxColumn();
            colLado = new DataGridViewTextBoxColumn();
            colRadio = new DataGridViewTextBoxColumn();
            colAltura = new DataGridViewTextBoxColumn();
            colVolumen = new DataGridViewTextBoxColumn();
            colSuperficie = new DataGridViewTextBoxColumn();
            toolStrip1.SuspendLayout();
            panelInferior.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { TsbNuevo, TsbBorrar, TsbEditar, TsbDetalles, toolStripSeparator1, TsbFiltrar, TsbActualizar, toolStripSeparator2, TsbOrdenar, toolStripSeparator3, TsbSalir });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 70);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // TsbNuevo
            // 
            TsbNuevo.Image = Properties.Resources.add_file_48px;
            TsbNuevo.ImageScaling = ToolStripItemImageScaling.None;
            TsbNuevo.ImageTransparentColor = Color.Magenta;
            TsbNuevo.Name = "TsbNuevo";
            TsbNuevo.Size = new Size(52, 67);
            TsbNuevo.Text = "Nuevo";
            TsbNuevo.TextImageRelation = TextImageRelation.ImageAboveText;
            TsbNuevo.Click += TsbNuevo_Click;
            // 
            // TsbBorrar
            // 
            TsbBorrar.Image = Properties.Resources.delete_file_48px;
            TsbBorrar.ImageScaling = ToolStripItemImageScaling.None;
            TsbBorrar.ImageTransparentColor = Color.Magenta;
            TsbBorrar.Name = "TsbBorrar";
            TsbBorrar.Size = new Size(52, 67);
            TsbBorrar.Text = "Borrar";
            TsbBorrar.TextImageRelation = TextImageRelation.ImageAboveText;
            TsbBorrar.Click += TsbBorrar_Click;
            // 
            // TsbEditar
            // 
            TsbEditar.Image = Properties.Resources.edit_file_48px;
            TsbEditar.ImageScaling = ToolStripItemImageScaling.None;
            TsbEditar.ImageTransparentColor = Color.Magenta;
            TsbEditar.Name = "TsbEditar";
            TsbEditar.Size = new Size(52, 67);
            TsbEditar.Text = "Editar";
            TsbEditar.TextImageRelation = TextImageRelation.ImageAboveText;
            TsbEditar.Click += TsbEditar_Click;
            // 
            // TsbDetalles
            // 
            TsbDetalles.Image = Properties.Resources.content_48px;
            TsbDetalles.ImageScaling = ToolStripItemImageScaling.None;
            TsbDetalles.ImageTransparentColor = Color.Magenta;
            TsbDetalles.Name = "TsbDetalles";
            TsbDetalles.Size = new Size(52, 67);
            TsbDetalles.Text = "Detalle";
            TsbDetalles.TextImageRelation = TextImageRelation.ImageAboveText;
            TsbDetalles.Click += TsbDetalles_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 70);
            // 
            // TsbFiltrar
            // 
            TsbFiltrar.DropDownItems.AddRange(new ToolStripItem[] { TcboMateriales });
            TsbFiltrar.Image = Properties.Resources.filled_filter_48px;
            TsbFiltrar.ImageScaling = ToolStripItemImageScaling.None;
            TsbFiltrar.ImageTransparentColor = Color.Magenta;
            TsbFiltrar.Name = "TsbFiltrar";
            TsbFiltrar.Size = new Size(61, 67);
            TsbFiltrar.Text = "Filtrar";
            TsbFiltrar.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // TcboMateriales
            // 
            TcboMateriales.Name = "TcboMateriales";
            TcboMateriales.Size = new Size(121, 23);
            // 
            // TsbActualizar
            // 
            TsbActualizar.Image = Properties.Resources.restart_48px;
            TsbActualizar.ImageScaling = ToolStripItemImageScaling.None;
            TsbActualizar.ImageTransparentColor = Color.Magenta;
            TsbActualizar.Name = "TsbActualizar";
            TsbActualizar.Size = new Size(63, 67);
            TsbActualizar.Text = "Actualizar";
            TsbActualizar.TextImageRelation = TextImageRelation.ImageAboveText;
            TsbActualizar.Click += TsbActualizar_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 70);
            // 
            // TsbOrdenar
            // 
            TsbOrdenar.DropDownItems.AddRange(new ToolStripItem[] { porVolumen09ToolStripMenuItem, porVolumen90ToolStripMenuItem });
            TsbOrdenar.Image = Properties.Resources.sorting_answers_48px;
            TsbOrdenar.ImageScaling = ToolStripItemImageScaling.None;
            TsbOrdenar.ImageTransparentColor = Color.Magenta;
            TsbOrdenar.Name = "TsbOrdenar";
            TsbOrdenar.Size = new Size(63, 67);
            TsbOrdenar.Text = "Ordenar";
            TsbOrdenar.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // porVolumen09ToolStripMenuItem
            // 
            porVolumen09ToolStripMenuItem.Image = Properties.Resources.numerical_sorting_12_48px;
            porVolumen09ToolStripMenuItem.Name = "porVolumen09ToolStripMenuItem";
            porVolumen09ToolStripMenuItem.Size = new Size(170, 22);
            porVolumen09ToolStripMenuItem.Text = "Por Volumen (0-9)";
            // 
            // porVolumen90ToolStripMenuItem
            // 
            porVolumen90ToolStripMenuItem.Image = Properties.Resources.numerical_sorting_21_48px;
            porVolumen90ToolStripMenuItem.Name = "porVolumen90ToolStripMenuItem";
            porVolumen90ToolStripMenuItem.Size = new Size(170, 22);
            porVolumen90ToolStripMenuItem.Text = "Por Volumen (9-0)";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 70);
            // 
            // TsbSalir
            // 
            TsbSalir.Image = Properties.Resources.exit_48px;
            TsbSalir.ImageScaling = ToolStripItemImageScaling.None;
            TsbSalir.ImageTransparentColor = Color.Magenta;
            TsbSalir.Name = "TsbSalir";
            TsbSalir.Size = new Size(52, 67);
            TsbSalir.Text = "Salir";
            TsbSalir.TextImageRelation = TextImageRelation.ImageAboveText;
            TsbSalir.Click += TsbSalir_Click;
            // 
            // panelInferior
            // 
            panelInferior.Controls.Add(TxtCantidadFiguras);
            panelInferior.Controls.Add(label1);
            panelInferior.Dock = DockStyle.Bottom;
            panelInferior.Location = new Point(0, 373);
            panelInferior.Name = "panelInferior";
            panelInferior.Size = new Size(800, 77);
            panelInferior.TabIndex = 1;
            // 
            // TxtCantidadFiguras
            // 
            TxtCantidadFiguras.Location = new Point(162, 24);
            TxtCantidadFiguras.Name = "TxtCantidadFiguras";
            TxtCantidadFiguras.ReadOnly = true;
            TxtCantidadFiguras.Size = new Size(100, 23);
            TxtCantidadFiguras.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 27);
            label1.Name = "label1";
            label1.Size = new Size(115, 15);
            label1.TabIndex = 0;
            label1.Text = "Cantidad de Figuras:";
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvDatos);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 70);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 303);
            panel1.TabIndex = 2;
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(224, 224, 224);
            dgvDatos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Columns.AddRange(new DataGridViewColumn[] { colTipoFigura, colMaterial, colLado, colRadio, colAltura, colVolumen, colSuperficie });
            dgvDatos.Dock = DockStyle.Fill;
            dgvDatos.Location = new Point(0, 0);
            dgvDatos.MultiSelect = false;
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersVisible = false;
            dgvDatos.Size = new Size(800, 303);
            dgvDatos.TabIndex = 0;
            // 
            // colTipoFigura
            // 
            colTipoFigura.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTipoFigura.HeaderText = "Figura";
            colTipoFigura.Name = "colTipoFigura";
            colTipoFigura.ReadOnly = true;
            // 
            // colMaterial
            // 
            colMaterial.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMaterial.HeaderText = "Material";
            colMaterial.Name = "colMaterial";
            colMaterial.ReadOnly = true;
            // 
            // colLado
            // 
            colLado.HeaderText = "Lado";
            colLado.Name = "colLado";
            colLado.ReadOnly = true;
            // 
            // colRadio
            // 
            colRadio.HeaderText = "Radio";
            colRadio.Name = "colRadio";
            colRadio.ReadOnly = true;
            // 
            // colAltura
            // 
            colAltura.HeaderText = "Altura";
            colAltura.Name = "colAltura";
            colAltura.ReadOnly = true;
            // 
            // colVolumen
            // 
            colVolumen.HeaderText = "Volumen";
            colVolumen.Name = "colVolumen";
            colVolumen.ReadOnly = true;
            // 
            // colSuperficie
            // 
            colSuperficie.HeaderText = "Superficie";
            colSuperficie.Name = "colSuperficie";
            colSuperficie.ReadOnly = true;
            // 
            // FrmFiguras3D
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(panelInferior);
            Controls.Add(toolStrip1);
            Name = "FrmFiguras3D";
            Text = "FrmFiguras3D";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            panelInferior.ResumeLayout(false);
            panelInferior.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton TsbNuevo;
        private ToolStripButton TsbBorrar;
        private ToolStripButton TsbEditar;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton TsbActualizar;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton TsbSalir;
        private Panel panelInferior;
        private Panel panel1;
        private DataGridView dgvDatos;
        private ToolStripDropDownButton TsbFiltrar;
        private ToolStripDropDownButton TsbOrdenar;
        private ToolStripButton TsbDetalles;
        private TextBox TxtCantidadFiguras;
        private Label label1;
        private ToolStripComboBox TcboMateriales;
        private ToolStripMenuItem porVolumen09ToolStripMenuItem;
        private ToolStripMenuItem porVolumen90ToolStripMenuItem;
        private DataGridViewTextBoxColumn colTipoFigura;
        private DataGridViewTextBoxColumn colMaterial;
        private DataGridViewTextBoxColumn colLado;
        private DataGridViewTextBoxColumn colRadio;
        private DataGridViewTextBoxColumn colAltura;
        private DataGridViewTextBoxColumn colVolumen;
        private DataGridViewTextBoxColumn colSuperficie;
    }
}