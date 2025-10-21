using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoELP4_Ativ01
{
    public partial class FrmPrincipal : Form
    {
        Interfaces aInter = new Interfaces();
        Paises oPais = new Paises();
        Paises oPais1 = new Paises();
        Estados oEstado = new Estados();
        Cidades oCidades = new Cidades();
        Controller aCtrl = new Controller();

        CtrlPaises aCtrlPaises = new CtrlPaises(); 
        CtrlEstados aCtrlEstado = new CtrlEstados();
        CtrlCidades aCtrlCidade = new CtrlCidades();

        public FrmPrincipal()
        {
            InitializeComponent();
        }
        private void ciToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cadastrosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void paisesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aInter.PecaPaises(oPais, aCtrlPaises);

        }

        private void estadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aInter.PecaEstados(oEstado, aCtrlEstado);
        }

        private void cidadesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aInter.PecaCidades(oCidades, aCtrlCidade);
        }
    }
}