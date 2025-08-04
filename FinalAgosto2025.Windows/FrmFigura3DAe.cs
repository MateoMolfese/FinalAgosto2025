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
    public partial class FrmFigura3DAe : Form
    {
        private Figura3D? figura;
        public FrmFigura3DAe()
        {
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (figura == null)
            {
                figura = new Figura3D();
            }
            else
            {
                Text = "Edición de figura 3D";

            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {

            if (figura is null)
            {
                Material material = (Material)CboMateriales.SelectedItem;
                TipoFigura tipoFigura = (TipoFigura)CboFiguras.SelectedItem;
                figura.Lado = double.Parse(NudLado.Text);
                figura.Radio = double.Parse(NudRadio.Text);
                figura.Altura = int.Parse(NudAltura.Text);
                DialogResult = DialogResult.OK;
                figura = new Figura3D(tipoFigura, material); 
            }
            figura.Material = (Material)CboMateriales.SelectedIndex;
            figura.Tipo = (TipoFigura)CboFiguras.SelectedIndex;
            figura.Lado = double.Parse(NudLado.Text);
            figura.Radio = double.Parse(NudRadio.Text);
            figura.Altura = int.Parse(NudAltura.Text);
            DialogResult = DialogResult.OK;

        }

        public Figura3D? GetFigura()
        {
            return figura;
        }
        public void SetFigura(Figura3D figura)
        {
            this.figura = figura;
        }
    }
}
