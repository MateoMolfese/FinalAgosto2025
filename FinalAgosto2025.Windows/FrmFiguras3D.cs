using FinalAgosto2025.Datos;
using FinalAgosto2025.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalAgosto2025.Windows
{
    public partial class FrmFiguras3D : Form
    {
        private RepositorioFiguras repositorio;
        private List<Figura3D> listaFiguras;
        private int cantidad;
        public FrmFiguras3D()
        {
            InitializeComponent();
            repositorio = new RepositorioFiguras();
        }
        private void frmFiguras3D_Load(object sender, EventArgs e)
        {
            listaFiguras = repositorio.ObtenerLista();
            cantidad = listaFiguras.Count;
            if (cantidad > 0)
            {
                MostrarDatosEnGrilla();
            }
        }

        private void MostrarDatosEnGrilla()
        {
            dgvDatos.Rows.Clear();
            foreach (var figura in listaFiguras)
            {
                var r = ConstruirFila();
                SetearFila(r, figura);
                AgregarFila(r);
            }
            MostrarCantidadFiguras();
        }

        private void MostrarCantidadFiguras()
        {
            TxtCantidadFiguras.Text = cantidad.ToString();
        }

        private void AgregarFila(object r)
        {
            dgvDatos.Rows.Add(r);
        }

        private void SetearFila(object r, Figura3D figura)
        {
            var fila = (DataGridViewRow)r;
            fila.Cells[0].Value = figura.Tipo;
            fila.Cells[1].Value = figura.Material;
            fila.Cells[2].Value = figura.Lado;
            fila.Cells[3].Value = figura.Radio;
            fila.Cells[4].Value = figura.Altura;
            fila.Tag = figura;
        }

        private object ConstruirFila()
        {
            var r = new DataGridViewRow();
            r.CreateCells(dgvDatos);
            return r;
        }

        private void TsbNuevo_Click(object sender, EventArgs e)
        {
            FrmFigura3DAe frm = new FrmFigura3DAe() { Text = "Agregar figura" };
            DialogResult dr = frm.ShowDialog(this);
            if (dr == DialogResult.Cancel) return;
            Figura3D figura3D = frm.GetFigura();
            if (figura3D == null)
            {
                return;
            }
            if (!repositorio.Existe(figura3D))
            {
                repositorio.Agregar(figura3D);
                cantidad = repositorio.ObtenerCantidad(out cantidad);
                var r = ConstruirFila();
                SetearFila(r, figura3D);
                AgregarFila(r);
                MostrarCantidadFiguras();
                MessageBox.Show("Figura 3D agregada correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("La figura 3D ya existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TsbBorrar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count == 0)
            {
                return;
            }
            var r = dgvDatos.SelectedRows[0];
            var figura = (Figura3D)r.Tag;
            DialogResult dr = MessageBox.Show($"¿Está seguro que desea eliminar la figura {figura.Tipo}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dr == DialogResult.No) return;
            repositorio.Borrar(figura);
            QuitarFila(r);
            cantidad = repositorio.ObtenerCantidad(out cantidad);
            MostrarCantidadFiguras();
            MessageBox.Show("Figura 3D eliminada correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void QuitarFila(DataGridViewRow r)
        {
            dgvDatos.Rows.Remove(r);
        }

        private void TsbActualizar_Click(object sender, EventArgs e)
        {
            listaFiguras = repositorio.ObtenerLista();
            cantidad = listaFiguras.Count;
            MostrarCantidadFiguras();
            MostrarDatosEnGrilla();
        }

        private void TsbSalir_Click(object sender, EventArgs e)
        {
            repositorio.GuardarDatos();
            MessageBox.Show("Datos guardados correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }

        private void TsbEditar_Click(object sender, EventArgs e)
        {

        }

        private void TsbDetalles_Click(object sender, EventArgs e)
        {
            var r = dgvDatos.SelectedRows[0];
            var figura = (Figura3D)r.Tag as Figura3D;
            FrmDetallesFigura3D form = new FrmDetallesFigura3D(){ Text = "Detalles de la Figura." };
            form.SetFigura(figura);
            DialogResult dr = form.ShowDialog(this);
            if (dr == DialogResult.OK)
            {
                form.Close();
            }
        }
    }
}
