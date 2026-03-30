namespace pryProcesandoDosVectoresRomero
{
    partial class frmVectorTipoCaracter
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grbCargadeDatos = new System.Windows.Forms.GroupBox();
            this.btnCargar = new System.Windows.Forms.Button();
            this.txtImporte = new System.Windows.Forms.TextBox();
            this.cmbMes = new System.Windows.Forms.ComboBox();
            this.lblImporte = new System.Windows.Forms.Label();
            this.lblMes = new System.Windows.Forms.Label();
            this.grbListadodeDatos = new System.Windows.Forms.GroupBox();
            this.btnListarConWhile = new System.Windows.Forms.Button();
            this.dgvListado = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnListarConFor = new System.Windows.Forms.Button();
            this.grbCargadeDatos.SuspendLayout();
            this.grbListadodeDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListado)).BeginInit();
            this.SuspendLayout();
            // 
            // grbCargadeDatos
            // 
            this.grbCargadeDatos.Controls.Add(this.btnCargar);
            this.grbCargadeDatos.Controls.Add(this.txtImporte);
            this.grbCargadeDatos.Controls.Add(this.cmbMes);
            this.grbCargadeDatos.Controls.Add(this.lblImporte);
            this.grbCargadeDatos.Controls.Add(this.lblMes);
            this.grbCargadeDatos.Location = new System.Drawing.Point(32, 17);
            this.grbCargadeDatos.Name = "grbCargadeDatos";
            this.grbCargadeDatos.Size = new System.Drawing.Size(354, 168);
            this.grbCargadeDatos.TabIndex = 0;
            this.grbCargadeDatos.TabStop = false;
            this.grbCargadeDatos.Text = "Carga de Datos";
            // 
            // btnCargar
            // 
            this.btnCargar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCargar.Location = new System.Drawing.Point(175, 123);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(122, 39);
            this.btnCargar.TabIndex = 4;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // txtImporte
            // 
            this.txtImporte.Location = new System.Drawing.Point(137, 86);
            this.txtImporte.Name = "txtImporte";
            this.txtImporte.Size = new System.Drawing.Size(110, 20);
            this.txtImporte.TabIndex = 3;
            // 
            // cmbMes
            // 
            this.cmbMes.FormattingEnabled = true;
            this.cmbMes.Location = new System.Drawing.Point(137, 42);
            this.cmbMes.Name = "cmbMes";
            this.cmbMes.Size = new System.Drawing.Size(110, 21);
            this.cmbMes.TabIndex = 2;
            // 
            // lblImporte
            // 
            this.lblImporte.AutoSize = true;
            this.lblImporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte.Location = new System.Drawing.Point(34, 86);
            this.lblImporte.Name = "lblImporte";
            this.lblImporte.Size = new System.Drawing.Size(87, 24);
            this.lblImporte.TabIndex = 1;
            this.lblImporte.Text = "Importes:";
            // 
            // lblMes
            // 
            this.lblMes.AutoSize = true;
            this.lblMes.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMes.Location = new System.Drawing.Point(34, 37);
            this.lblMes.Name = "lblMes";
            this.lblMes.Size = new System.Drawing.Size(51, 24);
            this.lblMes.TabIndex = 0;
            this.lblMes.Text = "Mes:";
            // 
            // grbListadodeDatos
            // 
            this.grbListadodeDatos.Controls.Add(this.btnListarConWhile);
            this.grbListadodeDatos.Controls.Add(this.dgvListado);
            this.grbListadodeDatos.Controls.Add(this.btnListarConFor);
            this.grbListadodeDatos.Location = new System.Drawing.Point(32, 222);
            this.grbListadodeDatos.Name = "grbListadodeDatos";
            this.grbListadodeDatos.Size = new System.Drawing.Size(353, 227);
            this.grbListadodeDatos.TabIndex = 1;
            this.grbListadodeDatos.TabStop = false;
            this.grbListadodeDatos.Text = "Listado de Datos";
            // 
            // btnListarConWhile
            // 
            this.btnListarConWhile.Location = new System.Drawing.Point(229, 170);
            this.btnListarConWhile.Name = "btnListarConWhile";
            this.btnListarConWhile.Size = new System.Drawing.Size(107, 44);
            this.btnListarConWhile.TabIndex = 3;
            this.btnListarConWhile.Text = "Listar con While";
            this.btnListarConWhile.UseVisualStyleBackColor = true;
            this.btnListarConWhile.Click += new System.EventHandler(this.btnListarConWhile_Click);
            // 
            // dgvListado
            // 
            this.dgvListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dgvListado.Location = new System.Drawing.Point(3, 19);
            this.dgvListado.Name = "dgvListado";
            this.dgvListado.Size = new System.Drawing.Size(344, 137);
            this.dgvListado.TabIndex = 2;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Mes";
            this.Column1.Name = "Column1";
            this.Column1.Width = 150;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Importe";
            this.Column2.Name = "Column2";
            this.Column2.Width = 150;
            // 
            // btnListarConFor
            // 
            this.btnListarConFor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListarConFor.Location = new System.Drawing.Point(18, 170);
            this.btnListarConFor.Name = "btnListarConFor";
            this.btnListarConFor.Size = new System.Drawing.Size(101, 44);
            this.btnListarConFor.TabIndex = 0;
            this.btnListarConFor.Text = "Listar con For";
            this.btnListarConFor.UseVisualStyleBackColor = true;
            this.btnListarConFor.Click += new System.EventHandler(this.btnListarConFor_Click);
            // 
            // frmVectorTipoCaracter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(429, 500);
            this.Controls.Add(this.grbListadodeDatos);
            this.Controls.Add(this.grbCargadeDatos);
            this.Name = "frmVectorTipoCaracter";
            this.Text = "Vector Tipo Caracter";
            this.Load += new System.EventHandler(this.frmVectorTipoCaracter_Load);
            this.grbCargadeDatos.ResumeLayout(false);
            this.grbCargadeDatos.PerformLayout();
            this.grbListadodeDatos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListado)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbCargadeDatos;
        private System.Windows.Forms.GroupBox grbListadodeDatos;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.TextBox txtImporte;
        private System.Windows.Forms.ComboBox cmbMes;
        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.Label lblMes;
        private System.Windows.Forms.Button btnListarConFor;
        private System.Windows.Forms.DataGridView dgvListado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.Button btnListarConWhile;
    }
}

