namespace SimuladorVotacionesWinForms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dgvRepublicanos = new System.Windows.Forms.DataGridView();
            this.dgvDemocratas = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btnAgregarR = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnAgregard = new System.Windows.Forms.Button();
            this.btnEliminard = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRepublicanos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDemocratas)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(148, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Repubilcanos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(652, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Democratas";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(617, 71);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(152, 158);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(100, 65);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(166, 156);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // dgvRepublicanos
            // 
            this.dgvRepublicanos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRepublicanos.Location = new System.Drawing.Point(46, 239);
            this.dgvRepublicanos.Name = "dgvRepublicanos";
            this.dgvRepublicanos.RowHeadersWidth = 51;
            this.dgvRepublicanos.RowTemplate.Height = 24;
            this.dgvRepublicanos.Size = new System.Drawing.Size(297, 169);
            this.dgvRepublicanos.TabIndex = 4;
            // 
            // dgvDemocratas
            // 
            this.dgvDemocratas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDemocratas.Location = new System.Drawing.Point(551, 239);
            this.dgvDemocratas.Name = "dgvDemocratas";
            this.dgvDemocratas.RowHeadersWidth = 51;
            this.dgvDemocratas.RowTemplate.Height = 24;
            this.dgvDemocratas.Size = new System.Drawing.Size(274, 169);
            this.dgvDemocratas.TabIndex = 5;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(391, 138);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(119, 24);
            this.comboBox1.TabIndex = 6;
            // 
            // btnAgregarR
            // 
            this.btnAgregarR.Location = new System.Drawing.Point(46, 416);
            this.btnAgregarR.Name = "btnAgregarR";
            this.btnAgregarR.Size = new System.Drawing.Size(98, 33);
            this.btnAgregarR.TabIndex = 7;
            this.btnAgregarR.Text = "Agregar";
            this.btnAgregarR.UseVisualStyleBackColor = true;
            this.btnAgregarR.Click += new System.EventHandler(this.btnAgregarR_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(245, 416);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(98, 33);
            this.btnEliminar.TabIndex = 8;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnAgregard
            // 
            this.btnAgregard.Location = new System.Drawing.Point(727, 416);
            this.btnAgregard.Name = "btnAgregard";
            this.btnAgregard.Size = new System.Drawing.Size(98, 33);
            this.btnAgregard.TabIndex = 9;
            this.btnAgregard.Text = "Agregar";
            this.btnAgregard.UseVisualStyleBackColor = true;
            this.btnAgregard.Click += new System.EventHandler(this.btnAgregard_Click);
            // 
            // btnEliminard
            // 
            this.btnEliminard.Location = new System.Drawing.Point(551, 416);
            this.btnEliminard.Name = "btnEliminard";
            this.btnEliminard.Size = new System.Drawing.Size(98, 33);
            this.btnEliminard.TabIndex = 10;
            this.btnEliminard.Text = "Eliminar";
            this.btnEliminard.UseVisualStyleBackColor = true;
            this.btnEliminard.Click += new System.EventHandler(this.btnEliminard_Click);
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Location = new System.Drawing.Point(411, 363);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(99, 45);
            this.btnReiniciar.TabIndex = 11;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(411, 433);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(101, 49);
            this.btnCalcular.TabIndex = 12;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 538);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.btnEliminard);
            this.Controls.Add(this.btnAgregard);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnAgregarR);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.dgvDemocratas);
            this.Controls.Add(this.dgvRepublicanos);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRepublicanos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDemocratas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.DataGridView dgvRepublicanos;
        private System.Windows.Forms.DataGridView dgvDemocratas;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button btnAgregarR;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnAgregard;
        private System.Windows.Forms.Button btnEliminard;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Button btnCalcular;
    }
}

