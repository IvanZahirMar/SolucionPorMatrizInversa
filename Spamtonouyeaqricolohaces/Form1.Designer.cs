namespace Spamtonouyeaqricolohaces
{
    partial class Form1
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
            this.lblN = new System.Windows.Forms.Label();
            this.txtN = new System.Windows.Forms.TextBox();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.dgvMatriz = new System.Windows.Forms.DataGridView();
            this.dgvVectorB = new System.Windows.Forms.DataGridView();
            this.btnResolver = new System.Windows.Forms.Button();
            this.txtResultado = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatriz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVectorB)).BeginInit();
            this.SuspendLayout();
            // 
            // lblN
            // 
            this.lblN.AutoSize = true;
            this.lblN.Location = new System.Drawing.Point(24, 79);
            this.lblN.Name = "lblN";
            this.lblN.Size = new System.Drawing.Size(154, 20);
            this.lblN.TabIndex = 0;
            this.lblN.Text = "Tamano del Sistema";
            // 
            // txtN
            // 
            this.txtN.Location = new System.Drawing.Point(204, 76);
            this.txtN.Name = "txtN";
            this.txtN.Size = new System.Drawing.Size(100, 26);
            this.txtN.TabIndex = 1;
            // 
            // btnGenerar
            // 
            this.btnGenerar.Location = new System.Drawing.Point(28, 128);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(93, 38);
            this.btnGenerar.TabIndex = 2;
            this.btnGenerar.Text = "Generar";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // dgvMatriz
            // 
            this.dgvMatriz.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatriz.Location = new System.Drawing.Point(343, 92);
            this.dgvMatriz.Name = "dgvMatriz";
            this.dgvMatriz.RowHeadersWidth = 62;
            this.dgvMatriz.RowTemplate.Height = 28;
            this.dgvMatriz.Size = new System.Drawing.Size(395, 317);
            this.dgvMatriz.TabIndex = 3;
            // 
            // dgvVectorB
            // 
            this.dgvVectorB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVectorB.Location = new System.Drawing.Point(744, 92);
            this.dgvVectorB.Name = "dgvVectorB";
            this.dgvVectorB.RowHeadersWidth = 62;
            this.dgvVectorB.RowTemplate.Height = 28;
            this.dgvVectorB.Size = new System.Drawing.Size(223, 317);
            this.dgvVectorB.TabIndex = 4;
            // 
            // btnResolver
            // 
            this.btnResolver.Location = new System.Drawing.Point(149, 128);
            this.btnResolver.Name = "btnResolver";
            this.btnResolver.Size = new System.Drawing.Size(93, 39);
            this.btnResolver.TabIndex = 5;
            this.btnResolver.Text = "Resolver";
            this.btnResolver.UseVisualStyleBackColor = true;
            this.btnResolver.Click += new System.EventHandler(this.btnResolver_Click);
            // 
            // txtResultado
            // 
            this.txtResultado.Location = new System.Drawing.Point(28, 187);
            this.txtResultado.Multiline = true;
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.Size = new System.Drawing.Size(214, 222);
            this.txtResultado.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(979, 513);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.btnResolver);
            this.Controls.Add(this.dgvVectorB);
            this.Controls.Add(this.dgvMatriz);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.txtN);
            this.Controls.Add(this.lblN);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatriz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVectorB)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblN;
        private System.Windows.Forms.TextBox txtN;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.DataGridView dgvMatriz;
        private System.Windows.Forms.DataGridView dgvVectorB;
        private System.Windows.Forms.Button btnResolver;
        private System.Windows.Forms.TextBox txtResultado;
    }
}

