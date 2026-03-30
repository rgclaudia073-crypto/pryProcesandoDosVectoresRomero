using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryProcesandoDosVectoresRomero
{
    public partial class frmVectorTipoCaracter : Form
    {
        public frmVectorTipoCaracter()
        {
            InitializeComponent();
        }

        String[] Meses = new String[12] { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Ocrubre", "Noviembre", "Dicioembre" };
        Decimal[] Importes = new Decimal[12];

        private void btnCargar_Click(object sender, EventArgs e)
        {
            Int32 i = cmbMes.SelectedIndex;
            Decimal Importe = Convert.ToDecimal(txtImporte.Text);
            //Importes[i] = Importe;
            Importes[i] = Importes[i] + Importe;
            Listar();
            //MessageBox.Show("El importe se cargó correctamente");
        }

        private void frmVectorTipoCaracter_Load(object sender, EventArgs e)
        {
            cmbMes.Items.Clear();
            for (Int32 i = 0; i < Meses.Length; i++)
            {
                cmbMes.Items.Add(Meses[i]);
            }
            cmbMes.SelectedIndex = 0;
        }

        private void btnListarConFor_Click(object sender, EventArgs e)
        {
            for (Int32 i = 0; i < Meses.Length; i++)
            {
                dgvListado.Rows.Add(Meses[i], Importes[i]);

            }
        }

        private void btnListarConWhile_Click(object sender, EventArgs e)
        {
            Listar();
        }
        private void Listar()
        {
            Int32 i = 0;
            dgvListado.Rows.Clear();
            while (i < Meses.Length)
            {
                dgvListado.Rows.Add(Meses[i], Importes[i]);
            }
        }
    }
}
