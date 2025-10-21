using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoELP4_Ativ01
{
    public partial class frmCadCidades : ProjetoELP4_Ativ01.frmCadastros
    {
        Cidades oCidade;
        CtrlEstados aCtrlCidade;
        frmConsEstados ofrmConsEstados;
        public frmCadCidades()
        {
            InitializeComponent();
        }
        public void setFrmConsEstados(Object obj)
        {
            if (obj != null)
            {
                ofrmConsEstados = (frmConsEstados)obj;
            }
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            if (obj != null)
                oCidade = (Cidades)obj;
            if (ctrl != null)
                aCtrlCidade = (CtrlEstados)ctrl;
        }
        public void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }
        public override void Salvar()
        {
            oCidade.Codigo = Convert.ToInt32(txtCodigo.Text);
            oCidade.Cidade = txtCidade.Text;
            oCidade.Ddd = txtDdd.Text;
            MessageBox.Show(aCtrlCidade.Salvar(oCidade));
        }
        public override void CarregaTxt()
        {
            this.txtCodigo.Text = Convert.ToString(oCidade.Codigo);
            this.txtCidade.Text = oCidade.Cidade;
            this.txtDdd.Text = oCidade.Ddd;
            oCidade.OEstado.Codigo = Convert.ToInt32(txtCodigoEstado.Text);
            oCidade.OEstado.Estado = txtEstado.Text;
        }
        public override void LimparTxt()
        {
            this.txtCodigo.Text = "0";
            this.txtCidade.Clear();
            this.txtDdd.Clear();
        }
        public override void BloquearTxt()
        {
            this.txtCodigo.Enabled = false;
            this.txtCidade.Enabled = false;
            this.txtDdd.Enabled = false;
        }
        public override void DesbloquearTxt()
        {
            this.txtCodigo.Enabled = true;
            this.txtCidade.Enabled = true;
            this.txtDdd.Enabled = true;

        }

        private void frmCadCidades_Load(object sender, EventArgs e)
        {

        }

        private void lblCidade_Click(object sender, EventArgs e)
        {

        }

        private void txtCidade_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string btnSair = ofrmConsEstados.btnSair.Text;
            ofrmConsEstados.btnSair.Text = "Selecionar";
            ofrmConsEstados.ConhecaObj(oCidade.OEstado, aCtrlCidade);
            ofrmConsEstados.ShowDialog();
            this.txtCodigoEstado.Text = Convert.ToString(oCidade.OEstado.Codigo);
            this.txtEstado.Text = oCidade.OEstado.Estado.ToString();
            ofrmConsEstados.btnSair.Text = btnSair;
        }
    }
}
