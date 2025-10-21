using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoELP4_Ativ01
{
    public partial class frmCadPaises : ProjetoELP4_Ativ01.frmCadastros
    {
        Paises oPais;
        CtrlPaises aCtrlPaises;
        public frmCadPaises()
        {
            InitializeComponent();
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            if (obj != null)
                oPais = (Paises)obj;
            if (ctrl != null)
                aCtrlPaises = (CtrlPaises)ctrl;
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }
        public override void Salvar()
        {
          //  if (MessageDlg("Confirma (S/N)") == "S") ;oPais.Codigo = Convert.ToInt32(txtCodigo.Text);
            oPais.Codigo = Convert.ToInt32(txtCodigo.Text);
            oPais.Pais = txtPais.Text;
            oPais.Sigla = txtSigla.Text;
            oPais.Ddi = txtDdi.Text;
            oPais.Moeda = txtMoeda.Text;
            MessageBox.Show(aCtrlPaises.Salvar(oPais));
        }
        public override void CarregaTxt()
        {
            this.txtCodigo.Text = Convert.ToString(oPais.Codigo);
            this.txtPais.Text = oPais.Pais;
            this.txtSigla.Text = oPais.Sigla;
            this.txtDdi.Text = oPais.Ddi;
            this.txtMoeda.Text = oPais.Moeda;
        }
        public override void LimparTxt()
        {
            this.txtCodigo.Text = "0";
            this.txtPais.Clear();
            this.txtSigla.Clear();
            this.txtDdi.Clear();
            this.txtMoeda.Clear();
        }
        public override void BloquearTxt()
        {
            this.txtCodigo.Enabled = false;
            this.txtPais.Enabled = false;
            this.txtSigla.Enabled = false;
            this.txtDdi.Enabled = false;
            this.txtMoeda.Enabled = false;
        }
        public override void DesbloquearTxt()
        {
            this.txtCodigo.Enabled = true;
            this.txtPais.Enabled = true;
            this.txtSigla.Enabled = true;
            this.txtDdi.Enabled = true;
            this.txtMoeda.Enabled = true;

        }

        private void frmCadPaises_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
