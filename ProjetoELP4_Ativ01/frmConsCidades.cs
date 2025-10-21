using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoELP4_Ativ01
{
    public partial class frmConsCidades : ProjetoELP4_Ativ01.frmConsultas
    {
        frmCadCidades oFrmCadCidades;
        Cidades oCidade;
        Controller aCtrl;
        public frmConsCidades()
        {
            InitializeComponent();
        }
        public override void Pesquisar()
        {

        }
        public override void Incluir()
        {
            oFrmCadCidades.LimparTxt();
            oFrmCadCidades.ConhecaObj(oCidade, aCtrl);
            oFrmCadCidades.ShowDialog();
            this.CarregaLV();
        }
        public override void Excluir()
        {
            string aux;
            oFrmCadCidades.ConhecaObj(oCidade, aCtrl);
            oFrmCadCidades.LimparTxt();
            oFrmCadCidades.CarregaTxt();
            oFrmCadCidades.BloquearTxt();
            aux = oFrmCadCidades.btnSalvar.Text;
            oFrmCadCidades.btnSalvar.Text = "Excluir";
            oFrmCadCidades.ShowDialog();
            oFrmCadCidades.DesbloquearTxt();
            oFrmCadCidades.btnSalvar.Text = aux;
        }
        public override void Alterar()
        {
            oFrmCadCidades.ConhecaObj(oCidade, aCtrl);
            oFrmCadCidades.LimparTxt();
            oFrmCadCidades.CarregaTxt();
            oFrmCadCidades.ShowDialog();

        }
        protected override void CarregaLV()
        {
            ListViewItem item = new ListViewItem(Convert.ToString(oCidade.Codigo));
            item.SubItems.Add(oCidade.Cidade);
            item.SubItems.Add(oCidade.Ddd);
            item.SubItems.Add(Convert.ToString(oCidade.OEstado.Codigo));
            item.SubItems.Add(oCidade.OEstado.Estado);
            ListV.Items.Add(item);
        }
        public override void setFrmCadastro(object obj)
        {
            if (obj != null)
                oFrmCadCidades = (frmCadCidades)obj;

        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            if (obj != null)
                oCidade = (Cidades)obj;
            if (ctrl != null)
                aCtrl = (Controller)ctrl;
        }
    }
}
