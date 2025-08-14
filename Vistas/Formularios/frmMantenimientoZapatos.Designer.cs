namespace Vistas.Formularios
{
    partial class frmMantenimientoZapatos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpRegistrarZapatos = new System.Windows.Forms.TabPage();
            this.tpActualizarInformacion = new System.Windows.Forms.TabPage();
            this.pnlInfoZapatos = new System.Windows.Forms.Panel();
            this.lblInfoZapato = new System.Windows.Forms.Label();
            this.lblNombreZapato = new System.Windows.Forms.Label();
            this.lblPrecioZapato = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtNombreZapato = new System.Windows.Forms.TextBox();
            this.txtPrecioZapato = new System.Windows.Forms.TextBox();
            this.dtpFechaRegistro = new System.Windows.Forms.DateTimePicker();
            this.cbCategoria = new System.Windows.Forms.ComboBox();
            this.ptbImagen = new System.Windows.Forms.PictureBox();
            this.btnAñadirImg = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.gbProductosAlmacen = new System.Windows.Forms.GroupBox();
            this.dgvInventario = new System.Windows.Forms.DataGridView();
            this.gbInfoZapatos = new System.Windows.Forms.GroupBox();
            this.cbActualizar = new System.Windows.Forms.ComboBox();
            this.dtpActualizar = new System.Windows.Forms.DateTimePicker();
            this.txtPrecioActualizar = new System.Windows.Forms.TextBox();
            this.txtNombreActualizar = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvActualizar = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tpRegistrarZapatos.SuspendLayout();
            this.tpActualizarInformacion.SuspendLayout();
            this.pnlInfoZapatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbImagen)).BeginInit();
            this.gbProductosAlmacen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).BeginInit();
            this.gbInfoZapatos.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActualizar)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpRegistrarZapatos);
            this.tabControl1.Controls.Add(this.tpActualizarInformacion);
            this.tabControl1.Location = new System.Drawing.Point(-1, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(847, 483);
            this.tabControl1.TabIndex = 0;
            // 
            // tpRegistrarZapatos
            // 
            this.tpRegistrarZapatos.Controls.Add(this.gbProductosAlmacen);
            this.tpRegistrarZapatos.Controls.Add(this.btnEliminar);
            this.tpRegistrarZapatos.Controls.Add(this.btnRegistrar);
            this.tpRegistrarZapatos.Controls.Add(this.btnAñadirImg);
            this.tpRegistrarZapatos.Controls.Add(this.ptbImagen);
            this.tpRegistrarZapatos.Controls.Add(this.pnlInfoZapatos);
            this.tpRegistrarZapatos.Location = new System.Drawing.Point(4, 22);
            this.tpRegistrarZapatos.Name = "tpRegistrarZapatos";
            this.tpRegistrarZapatos.Padding = new System.Windows.Forms.Padding(3);
            this.tpRegistrarZapatos.Size = new System.Drawing.Size(839, 457);
            this.tpRegistrarZapatos.TabIndex = 0;
            this.tpRegistrarZapatos.Text = "Registrar Zapatos ";
            this.tpRegistrarZapatos.UseVisualStyleBackColor = true;
            // 
            // tpActualizarInformacion
            // 
            this.tpActualizarInformacion.Controls.Add(this.groupBox1);
            this.tpActualizarInformacion.Controls.Add(this.gbInfoZapatos);
            this.tpActualizarInformacion.Location = new System.Drawing.Point(4, 22);
            this.tpActualizarInformacion.Name = "tpActualizarInformacion";
            this.tpActualizarInformacion.Padding = new System.Windows.Forms.Padding(3);
            this.tpActualizarInformacion.Size = new System.Drawing.Size(839, 457);
            this.tpActualizarInformacion.TabIndex = 1;
            this.tpActualizarInformacion.Text = "Actualizar Información";
            this.tpActualizarInformacion.UseVisualStyleBackColor = true;
            this.tpActualizarInformacion.Click += new System.EventHandler(this.tpActualizarInformacion_Click);
            // 
            // pnlInfoZapatos
            // 
            this.pnlInfoZapatos.Controls.Add(this.cbCategoria);
            this.pnlInfoZapatos.Controls.Add(this.dtpFechaRegistro);
            this.pnlInfoZapatos.Controls.Add(this.txtPrecioZapato);
            this.pnlInfoZapatos.Controls.Add(this.txtNombreZapato);
            this.pnlInfoZapatos.Controls.Add(this.label5);
            this.pnlInfoZapatos.Controls.Add(this.label4);
            this.pnlInfoZapatos.Controls.Add(this.lblPrecioZapato);
            this.pnlInfoZapatos.Controls.Add(this.lblNombreZapato);
            this.pnlInfoZapatos.Controls.Add(this.lblInfoZapato);
            this.pnlInfoZapatos.Location = new System.Drawing.Point(6, 20);
            this.pnlInfoZapatos.Name = "pnlInfoZapatos";
            this.pnlInfoZapatos.Size = new System.Drawing.Size(577, 228);
            this.pnlInfoZapatos.TabIndex = 0;
            // 
            // lblInfoZapato
            // 
            this.lblInfoZapato.AutoSize = true;
            this.lblInfoZapato.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoZapato.Location = new System.Drawing.Point(3, 0);
            this.lblInfoZapato.Name = "lblInfoZapato";
            this.lblInfoZapato.Size = new System.Drawing.Size(98, 18);
            this.lblInfoZapato.TabIndex = 0;
            this.lblInfoZapato.Text = "info. Zapato";
            // 
            // lblNombreZapato
            // 
            this.lblNombreZapato.AutoSize = true;
            this.lblNombreZapato.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreZapato.Location = new System.Drawing.Point(13, 39);
            this.lblNombreZapato.Name = "lblNombreZapato";
            this.lblNombreZapato.Size = new System.Drawing.Size(157, 18);
            this.lblNombreZapato.TabIndex = 1;
            this.lblNombreZapato.Text = "Nombre del Zapato:";
            // 
            // lblPrecioZapato
            // 
            this.lblPrecioZapato.AutoSize = true;
            this.lblPrecioZapato.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioZapato.Location = new System.Drawing.Point(13, 84);
            this.lblPrecioZapato.Name = "lblPrecioZapato";
            this.lblPrecioZapato.Size = new System.Drawing.Size(62, 18);
            this.lblPrecioZapato.TabIndex = 2;
            this.lblPrecioZapato.Text = "Precio:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(13, 134);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "fecha de Registro :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(13, 180);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "Categoria:";
            // 
            // txtNombreZapato
            // 
            this.txtNombreZapato.Location = new System.Drawing.Point(200, 37);
            this.txtNombreZapato.Name = "txtNombreZapato";
            this.txtNombreZapato.Size = new System.Drawing.Size(347, 20);
            this.txtNombreZapato.TabIndex = 5;
            // 
            // txtPrecioZapato
            // 
            this.txtPrecioZapato.Location = new System.Drawing.Point(200, 85);
            this.txtPrecioZapato.Name = "txtPrecioZapato";
            this.txtPrecioZapato.Size = new System.Drawing.Size(347, 20);
            this.txtPrecioZapato.TabIndex = 6;
            // 
            // dtpFechaRegistro
            // 
            this.dtpFechaRegistro.Location = new System.Drawing.Point(200, 132);
            this.dtpFechaRegistro.Name = "dtpFechaRegistro";
            this.dtpFechaRegistro.Size = new System.Drawing.Size(347, 20);
            this.dtpFechaRegistro.TabIndex = 7;
            // 
            // cbCategoria
            // 
            this.cbCategoria.FormattingEnabled = true;
            this.cbCategoria.Location = new System.Drawing.Point(200, 180);
            this.cbCategoria.Name = "cbCategoria";
            this.cbCategoria.Size = new System.Drawing.Size(347, 21);
            this.cbCategoria.TabIndex = 8;
            // 
            // ptbImagen
            // 
            this.ptbImagen.Location = new System.Drawing.Point(604, 20);
            this.ptbImagen.Name = "ptbImagen";
            this.ptbImagen.Size = new System.Drawing.Size(228, 127);
            this.ptbImagen.TabIndex = 7;
            this.ptbImagen.TabStop = false;
            // 
            // btnAñadirImg
            // 
            this.btnAñadirImg.Location = new System.Drawing.Point(675, 153);
            this.btnAñadirImg.Name = "btnAñadirImg";
            this.btnAñadirImg.Size = new System.Drawing.Size(87, 47);
            this.btnAñadirImg.TabIndex = 8;
            this.btnAñadirImg.Text = "Añadir imagen";
            this.btnAñadirImg.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(745, 212);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(87, 47);
            this.btnRegistrar.TabIndex = 9;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(604, 212);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(87, 47);
            this.btnEliminar.TabIndex = 10;
            this.btnEliminar.Text = "eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // gbProductosAlmacen
            // 
            this.gbProductosAlmacen.Controls.Add(this.dgvInventario);
            this.gbProductosAlmacen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbProductosAlmacen.Location = new System.Drawing.Point(6, 265);
            this.gbProductosAlmacen.Name = "gbProductosAlmacen";
            this.gbProductosAlmacen.Size = new System.Drawing.Size(830, 189);
            this.gbProductosAlmacen.TabIndex = 11;
            this.gbProductosAlmacen.TabStop = false;
            this.gbProductosAlmacen.Text = "Producto de Almacen";
            // 
            // dgvInventario
            // 
            this.dgvInventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventario.Location = new System.Drawing.Point(6, 23);
            this.dgvInventario.Name = "dgvInventario";
            this.dgvInventario.RowHeadersWidth = 45;
            this.dgvInventario.Size = new System.Drawing.Size(818, 160);
            this.dgvInventario.TabIndex = 0;
            // 
            // gbInfoZapatos
            // 
            this.gbInfoZapatos.Controls.Add(this.cbActualizar);
            this.gbInfoZapatos.Controls.Add(this.txtNombreActualizar);
            this.gbInfoZapatos.Controls.Add(this.dtpActualizar);
            this.gbInfoZapatos.Controls.Add(this.label6);
            this.gbInfoZapatos.Controls.Add(this.txtPrecioActualizar);
            this.gbInfoZapatos.Controls.Add(this.label3);
            this.gbInfoZapatos.Controls.Add(this.label2);
            this.gbInfoZapatos.Controls.Add(this.label1);
            this.gbInfoZapatos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbInfoZapatos.Location = new System.Drawing.Point(9, 19);
            this.gbInfoZapatos.Name = "gbInfoZapatos";
            this.gbInfoZapatos.Size = new System.Drawing.Size(464, 244);
            this.gbInfoZapatos.TabIndex = 0;
            this.gbInfoZapatos.TabStop = false;
            this.gbInfoZapatos.Text = "info. Zapato";
            // 
            // cbActualizar
            // 
            this.cbActualizar.FormattingEnabled = true;
            this.cbActualizar.Location = new System.Drawing.Point(193, 193);
            this.cbActualizar.Name = "cbActualizar";
            this.cbActualizar.Size = new System.Drawing.Size(253, 26);
            this.cbActualizar.TabIndex = 16;
            this.cbActualizar.SelectedIndexChanged += new System.EventHandler(this.cbActualizar_SelectedIndexChanged);
            // 
            // dtpActualizar
            // 
            this.dtpActualizar.Location = new System.Drawing.Point(193, 145);
            this.dtpActualizar.Name = "dtpActualizar";
            this.dtpActualizar.Size = new System.Drawing.Size(253, 24);
            this.dtpActualizar.TabIndex = 15;
            // 
            // txtPrecioActualizar
            // 
            this.txtPrecioActualizar.Location = new System.Drawing.Point(193, 98);
            this.txtPrecioActualizar.Name = "txtPrecioActualizar";
            this.txtPrecioActualizar.Size = new System.Drawing.Size(253, 24);
            this.txtPrecioActualizar.TabIndex = 14;
            // 
            // txtNombreActualizar
            // 
            this.txtNombreActualizar.Location = new System.Drawing.Point(193, 50);
            this.txtNombreActualizar.Name = "txtNombreActualizar";
            this.txtNombreActualizar.Size = new System.Drawing.Size(253, 24);
            this.txtNombreActualizar.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 193);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 18);
            this.label1.TabIndex = 12;
            this.label1.Text = "Categoria:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 18);
            this.label2.TabIndex = 11;
            this.label2.Text = "fecha de Registro :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 18);
            this.label3.TabIndex = 10;
            this.label3.Text = "Precio:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 52);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(157, 18);
            this.label6.TabIndex = 9;
            this.label6.Text = "Nombre del Zapato:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvActualizar);
            this.groupBox1.Location = new System.Drawing.Point(9, 269);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(823, 182);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // dgvActualizar
            // 
            this.dgvActualizar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActualizar.Location = new System.Drawing.Point(9, 19);
            this.dgvActualizar.Name = "dgvActualizar";
            this.dgvActualizar.RowHeadersWidth = 45;
            this.dgvActualizar.Size = new System.Drawing.Size(808, 157);
            this.dgvActualizar.TabIndex = 0;
            // 
            // frmMantenimientoZapatos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(847, 486);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmMantenimientoZapatos";
            this.Text = "frmMantenimientoZapatos";
            this.Load += new System.EventHandler(this.frmMantenimientoZapatos_Load);
            this.tabControl1.ResumeLayout(false);
            this.tpRegistrarZapatos.ResumeLayout(false);
            this.tpActualizarInformacion.ResumeLayout(false);
            this.pnlInfoZapatos.ResumeLayout(false);
            this.pnlInfoZapatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbImagen)).EndInit();
            this.gbProductosAlmacen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).EndInit();
            this.gbInfoZapatos.ResumeLayout(false);
            this.gbInfoZapatos.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActualizar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpRegistrarZapatos;
        private System.Windows.Forms.Panel pnlInfoZapatos;
        private System.Windows.Forms.TabPage tpActualizarInformacion;
        private System.Windows.Forms.TextBox txtPrecioZapato;
        private System.Windows.Forms.TextBox txtNombreZapato;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPrecioZapato;
        private System.Windows.Forms.Label lblNombreZapato;
        private System.Windows.Forms.Label lblInfoZapato;
        private System.Windows.Forms.ComboBox cbCategoria;
        private System.Windows.Forms.DateTimePicker dtpFechaRegistro;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAñadirImg;
        private System.Windows.Forms.PictureBox ptbImagen;
        private System.Windows.Forms.GroupBox gbProductosAlmacen;
        private System.Windows.Forms.DataGridView dgvInventario;
        private System.Windows.Forms.GroupBox gbInfoZapatos;
        private System.Windows.Forms.ComboBox cbActualizar;
        private System.Windows.Forms.TextBox txtNombreActualizar;
        private System.Windows.Forms.DateTimePicker dtpActualizar;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPrecioActualizar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvActualizar;
    }
}