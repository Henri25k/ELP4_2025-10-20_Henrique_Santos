using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoELP4_Ativ01
{
    public partial class frmConsEstados : ProjetoELP4_Ativ01.frmConsultas
    {
        frmCadEstados oFrmCadEstados;
        Estados oEstado;
        Controller aCtrl;

        CtrlEstados aCtrlEstado;
        public frmConsEstados()
        {
            InitializeComponent();
        }
        public override void Pesquisar()
        {

        }
        public override void Incluir()
        {
            oFrmCadEstados.LimparTxt();
            oFrmCadEstados.ConhecaObj(oEstado, aCtrlEstado);
            oFrmCadEstados.ShowDialog();
            this.CarregaLV();
        }
        public override void Excluir()
        {
            string aux;
            oFrmCadEstados.ConhecaObj(oEstado, aCtrlEstado);
            oFrmCadEstados.LimparTxt();
            oFrmCadEstados.CarregaTxt();
            oFrmCadEstados.BloquearTxt();
            aux = oFrmCadEstados.btnSalvar.Text;
            oFrmCadEstados.btnSalvar.Text = "Excluir";
            oFrmCadEstados.ShowDialog();
            oFrmCadEstados.DesbloquearTxt();
            oFrmCadEstados.btnSalvar.Text = aux;
        }
        public override void Alterar()
        {
            oFrmCadEstados.ConhecaObj(oEstado, aCtrlEstado);
            oFrmCadEstados.LimparTxt();
            oFrmCadEstados.CarregaTxt();
            oFrmCadEstados.ShowDialog();
        }
        protected override void CarregaLV()
        {
            ListViewItem item = new ListViewItem(Convert.ToString(oEstado.Codigo));
            item.SubItems.Add(oEstado.Estado);
            item.SubItems.Add(oEstado.Uf);
            item.SubItems.Add(Convert.ToString(oEstado.OPais.Codigo));
            item.SubItems.Add(oEstado.OPais.Pais);
            ListV.Items.Add(item);

        }
        public override void setFrmCadastro(object obj)
        {
            if (obj != null)
                oFrmCadEstados = (frmCadEstados)obj;

        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            if (obj != null)
                oEstado = (Estados)obj;
            if (ctrl != null)
                aCtrlEstado = (CtrlEstados)ctrl;
        }
    }
}
