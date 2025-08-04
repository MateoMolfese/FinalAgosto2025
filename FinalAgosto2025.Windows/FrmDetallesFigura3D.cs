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
    public partial class FrmDetallesFigura3D : Form
    {
        private Figura3D? figura;
        public FrmDetallesFigura3D()
        {
            InitializeComponent();
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            DialogResult=DialogResult.OK;
        }
        public void FrmDetallesFigura3D_Load(object sender, EventArgs e)
        {
            if (figura != null)
            {
                TxtTipoFigura.Text = figura.Tipo.ToString();
                TxtMaterial.Text = figura.Material.ToString();
                TxtLado.Text = figura.Lado.ToString();
                TxtRadio.Text = figura.Radio.ToString();
                TxtAltura.Text = figura.Altura.ToString();
            }
        }
        public void SetFigura(Figura3D figura)
        {
            this.figura = figura;
        }
    }
}
