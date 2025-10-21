namespace ProjetoELP4_Ativ01
{
    partial class frmConsEstados
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.colEstados = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUF = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCodPais = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPais = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // ListV
            // 
            this.ListV.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colEstados,
            this.colUF,
            this.colCodPais,
            this.colPais});
            // 
            // colEstados
            // 
            this.colEstados.Text = "Estados";
            this.colEstados.Width = 200;
            // 
            // colUF
            // 
            this.colUF.Text = "UF";
            this.colUF.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // colCodPais
            // 
            this.colCodPais.Text = "Codigo";
            this.colCodPais.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // colPais
            // 
            this.colPais.Text = "Pais";
            this.colPais.Width = 200;
            // 
            // frmConsEstados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "frmConsEstados";
            this.Text = "Consulta Estados";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ColumnHeader colEstados;
        private System.Windows.Forms.ColumnHeader colUF;
        private System.Windows.Forms.ColumnHeader colCodPais;
        private System.Windows.Forms.ColumnHeader colPais;
    }
}
