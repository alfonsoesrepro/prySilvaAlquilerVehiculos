namespace prySilvaAlquilerVehiculos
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
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabChofer = new System.Windows.Forms.TabPage();
            this.lstChoferes = new System.Windows.Forms.ListBox();
            this.btnGuardarChofer = new System.Windows.Forms.Button();
            this.txtLicencia = new System.Windows.Forms.TextBox();
            this.txtDNI = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabVehiculo = new System.Windows.Forms.TabPage();
            this.lstVehiculos = new System.Windows.Forms.ListBox();
            this.btnGuardarVehiculo = new System.Windows.Forms.Button();
            this.chkSeguro = new System.Windows.Forms.CheckBox();
            this.txtPatente = new System.Windows.Forms.TextBox();
            this.txtAnio = new System.Windows.Forms.NumericUpDown();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tabAlquiler = new System.Windows.Forms.TabPage();
            this.lstAlquileres = new System.Windows.Forms.ListBox();
            this.btnGuardarAlquiler = new System.Windows.Forms.Button();
            this.cmbVehiculo = new System.Windows.Forms.ComboBox();
            this.cmbChofer = new System.Windows.Forms.ComboBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.txtContrato = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tabCobro = new System.Windows.Forms.TabPage();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.txtTarifaMensual = new System.Windows.Forms.TextBox();
            this.txtTarifaSemanal = new System.Windows.Forms.TextBox();
            this.rbMensual = new System.Windows.Forms.RadioButton();
            this.rbSemanal = new System.Windows.Forms.RadioButton();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabChofer.SuspendLayout();
            this.tabVehiculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAnio)).BeginInit();
            this.tabAlquiler.SuspendLayout();
            this.tabCobro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabChofer);
            this.tabControl1.Controls.Add(this.tabVehiculo);
            this.tabControl1.Controls.Add(this.tabAlquiler);
            this.tabControl1.Controls.Add(this.tabCobro);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 0;
            // 
            // tabChofer
            // 
            this.tabChofer.Controls.Add(this.lstChoferes);
            this.tabChofer.Controls.Add(this.btnGuardarChofer);
            this.tabChofer.Controls.Add(this.txtLicencia);
            this.tabChofer.Controls.Add(this.txtDNI);
            this.tabChofer.Controls.Add(this.label2);
            this.tabChofer.Controls.Add(this.label1);
            this.tabChofer.Location = new System.Drawing.Point(4, 22);
            this.tabChofer.Name = "tabChofer";
            this.tabChofer.Padding = new System.Windows.Forms.Padding(3);
            this.tabChofer.Size = new System.Drawing.Size(792, 424);
            this.tabChofer.TabIndex = 0;
            this.tabChofer.Text = "Chofer";
            this.tabChofer.UseVisualStyleBackColor = true;
            // 
            // lstChoferes
            // 
            this.lstChoferes.FormattingEnabled = true;
            this.lstChoferes.Location = new System.Drawing.Point(400, 20);
            this.lstChoferes.Name = "lstChoferes";
            this.lstChoferes.Size = new System.Drawing.Size(360, 342);
            this.lstChoferes.TabIndex = 5;
            // 
            // btnGuardarChofer
            // 
            this.btnGuardarChofer.Location = new System.Drawing.Point(50, 140);
            this.btnGuardarChofer.Name = "btnGuardarChofer";
            this.btnGuardarChofer.Size = new System.Drawing.Size(120, 30);
            this.btnGuardarChofer.TabIndex = 4;
            this.btnGuardarChofer.Text = "Guardar Chofer";
            this.btnGuardarChofer.UseVisualStyleBackColor = true;
            this.btnGuardarChofer.Click += new System.EventHandler(this.btnGuardarChofer_Click);
            // 
            // txtLicencia
            // 
            this.txtLicencia.Location = new System.Drawing.Point(120, 80);
            this.txtLicencia.Name = "txtLicencia";
            this.txtLicencia.Size = new System.Drawing.Size(200, 20);
            this.txtLicencia.TabIndex = 3;
            // 
            // txtDNI
            // 
            this.txtDNI.Location = new System.Drawing.Point(120, 40);
            this.txtDNI.Name = "txtDNI";
            this.txtDNI.Size = new System.Drawing.Size(200, 20);
            this.txtDNI.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Licencia conducir:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "DNI:";
            // 
            // tabVehiculo
            // 
            this.tabVehiculo.Controls.Add(this.lstVehiculos);
            this.tabVehiculo.Controls.Add(this.btnGuardarVehiculo);
            this.tabVehiculo.Controls.Add(this.chkSeguro);
            this.tabVehiculo.Controls.Add(this.txtPatente);
            this.tabVehiculo.Controls.Add(this.txtAnio);
            this.tabVehiculo.Controls.Add(this.txtModelo);
            this.tabVehiculo.Controls.Add(this.txtMarca);
            this.tabVehiculo.Controls.Add(this.label7);
            this.tabVehiculo.Controls.Add(this.label6);
            this.tabVehiculo.Controls.Add(this.label5);
            this.tabVehiculo.Controls.Add(this.label4);
            this.tabVehiculo.Location = new System.Drawing.Point(4, 22);
            this.tabVehiculo.Name = "tabVehiculo";
            this.tabVehiculo.Padding = new System.Windows.Forms.Padding(3);
            this.tabVehiculo.Size = new System.Drawing.Size(792, 424);
            this.tabVehiculo.TabIndex = 1;
            this.tabVehiculo.Text = "Vehículo";
            this.tabVehiculo.UseVisualStyleBackColor = true;
            // 
            // lstVehiculos
            // 
            this.lstVehiculos.FormattingEnabled = true;
            this.lstVehiculos.Location = new System.Drawing.Point(400, 20);
            this.lstVehiculos.Name = "lstVehiculos";
            this.lstVehiculos.Size = new System.Drawing.Size(360, 342);
            this.lstVehiculos.TabIndex = 10;
            // 
            // btnGuardarVehiculo
            // 
            this.btnGuardarVehiculo.Location = new System.Drawing.Point(50, 220);
            this.btnGuardarVehiculo.Name = "btnGuardarVehiculo";
            this.btnGuardarVehiculo.Size = new System.Drawing.Size(120, 30);
            this.btnGuardarVehiculo.TabIndex = 9;
            this.btnGuardarVehiculo.Text = "Guardar Vehículo";
            this.btnGuardarVehiculo.UseVisualStyleBackColor = true;
            this.btnGuardarVehiculo.Click += new System.EventHandler(this.btnGuardarVehiculo_Click);
            // 
            // chkSeguro
            // 
            this.chkSeguro.AutoSize = true;
            this.chkSeguro.Location = new System.Drawing.Point(120, 180);
            this.chkSeguro.Name = "chkSeguro";
            this.chkSeguro.Size = new System.Drawing.Size(59, 17);
            this.chkSeguro.TabIndex = 8;
            this.chkSeguro.Text = "Activo";
            this.chkSeguro.UseVisualStyleBackColor = true;
            // 
            // txtPatente
            // 
            this.txtPatente.Location = new System.Drawing.Point(120, 140);
            this.txtPatente.Name = "txtPatente";
            this.txtPatente.Size = new System.Drawing.Size(200, 20);
            this.txtPatente.TabIndex = 7;
            // 
            // txtAnio
            // 
            this.txtAnio.Location = new System.Drawing.Point(120, 100);
            this.txtAnio.Maximum = new decimal(new int[] {
            3000,
            0,
            0,
            0});
            this.txtAnio.Minimum = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            this.txtAnio.Name = "txtAnio";
            this.txtAnio.Size = new System.Drawing.Size(200, 20);
            this.txtAnio.TabIndex = 6;
            this.txtAnio.Value = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            // 
            // txtModelo
            // 
            this.txtModelo.Location = new System.Drawing.Point(120, 60);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.Size = new System.Drawing.Size(200, 20);
            this.txtModelo.TabIndex = 5;
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(120, 20);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(200, 20);
            this.txtMarca.TabIndex = 4;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 180);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 13);
            this.label7.TabIndex = 3;
            this.label7.Text = "Seguro";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 143);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Patente";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 102);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Año";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Marca / Modelo";
            // 
            // tabAlquiler
            // 
            this.tabAlquiler.Controls.Add(this.lstAlquileres);
            this.tabAlquiler.Controls.Add(this.btnGuardarAlquiler);
            this.tabAlquiler.Controls.Add(this.cmbVehiculo);
            this.tabAlquiler.Controls.Add(this.cmbChofer);
            this.tabAlquiler.Controls.Add(this.dtpFecha);
            this.tabAlquiler.Controls.Add(this.txtContrato);
            this.tabAlquiler.Controls.Add(this.label11);
            this.tabAlquiler.Controls.Add(this.label10);
            this.tabAlquiler.Controls.Add(this.label9);
            this.tabAlquiler.Controls.Add(this.label8);
            this.tabAlquiler.Location = new System.Drawing.Point(4, 22);
            this.tabAlquiler.Name = "tabAlquiler";
            this.tabAlquiler.Padding = new System.Windows.Forms.Padding(3);
            this.tabAlquiler.Size = new System.Drawing.Size(792, 424);
            this.tabAlquiler.TabIndex = 2;
            this.tabAlquiler.Text = "Alquiler";
            this.tabAlquiler.UseVisualStyleBackColor = true;
            // 
            // lstAlquileres
            // 
            this.lstAlquileres.FormattingEnabled = true;
            this.lstAlquileres.Location = new System.Drawing.Point(400, 20);
            this.lstAlquileres.Name = "lstAlquileres";
            this.lstAlquileres.Size = new System.Drawing.Size(360, 342);
            this.lstAlquileres.TabIndex = 9;
            // 
            // btnGuardarAlquiler
            // 
            this.btnGuardarAlquiler.Location = new System.Drawing.Point(50, 200);
            this.btnGuardarAlquiler.Name = "btnGuardarAlquiler";
            this.btnGuardarAlquiler.Size = new System.Drawing.Size(120, 30);
            this.btnGuardarAlquiler.TabIndex = 8;
            this.btnGuardarAlquiler.Text = "Guardar Alquiler";
            this.btnGuardarAlquiler.UseVisualStyleBackColor = true;
            this.btnGuardarAlquiler.Click += new System.EventHandler(this.btnGuardarAlquiler_Click);
            // 
            // cmbVehiculo
            // 
            this.cmbVehiculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehiculo.FormattingEnabled = true;
            this.cmbVehiculo.Location = new System.Drawing.Point(120, 140);
            this.cmbVehiculo.Name = "cmbVehiculo";
            this.cmbVehiculo.Size = new System.Drawing.Size(200, 21);
            this.cmbVehiculo.TabIndex = 7;
            // 
            // cmbChofer
            // 
            this.cmbChofer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChofer.FormattingEnabled = true;
            this.cmbChofer.Location = new System.Drawing.Point(120, 100);
            this.cmbChofer.Name = "cmbChofer";
            this.cmbChofer.Size = new System.Drawing.Size(200, 21);
            this.cmbChofer.TabIndex = 6;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Location = new System.Drawing.Point(120, 60);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(200, 20);
            this.dtpFecha.TabIndex = 5;
            // 
            // txtContrato
            // 
            this.txtContrato.Location = new System.Drawing.Point(120, 20);
            this.txtContrato.Name = "txtContrato";
            this.txtContrato.Size = new System.Drawing.Size(200, 20);
            this.txtContrato.TabIndex = 4;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(20, 143);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(48, 13);
            this.label11.TabIndex = 3;
            this.label11.Text = "Vehículo";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(20, 103);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(39, 13);
            this.label10.TabIndex = 2;
            this.label10.Text = "Chofer";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(20, 63);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(37, 13);
            this.label9.TabIndex = 1;
            this.label9.Text = "Fecha";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Contrato";
            // 
            // tabCobro
            // 
            this.tabCobro.Controls.Add(this.lblTotal);
            this.tabCobro.Controls.Add(this.btnCalcular);
            this.tabCobro.Controls.Add(this.numCantidad);
            this.tabCobro.Controls.Add(this.txtTarifaMensual);
            this.tabCobro.Controls.Add(this.txtTarifaSemanal);
            this.tabCobro.Controls.Add(this.rbMensual);
            this.tabCobro.Controls.Add(this.rbSemanal);
            this.tabCobro.Controls.Add(this.label15);
            this.tabCobro.Controls.Add(this.label14);
            this.tabCobro.Controls.Add(this.label13);
            this.tabCobro.Controls.Add(this.label12);
            this.tabCobro.Location = new System.Drawing.Point(4, 22);
            this.tabCobro.Name = "tabCobro";
            this.tabCobro.Padding = new System.Windows.Forms.Padding(3);
            this.tabCobro.Size = new System.Drawing.Size(792, 424);
            this.tabCobro.TabIndex = 3;
            this.tabCobro.Text = "Cobro";
            this.tabCobro.UseVisualStyleBackColor = true;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(120, 200);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(51, 17);
            this.lblTotal.TabIndex = 10;
            this.lblTotal.Text = "$0.00";
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(50, 230);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(120, 30);
            this.btnCalcular.TabIndex = 9;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // numCantidad
            // 
            this.numCantidad.Location = new System.Drawing.Point(120, 160);
            this.numCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(200, 20);
            this.numCantidad.TabIndex = 8;
            this.numCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtTarifaMensual
            // 
            this.txtTarifaMensual.Location = new System.Drawing.Point(120, 120);
            this.txtTarifaMensual.Name = "txtTarifaMensual";
            this.txtTarifaMensual.Size = new System.Drawing.Size(200, 20);
            this.txtTarifaMensual.TabIndex = 7;
            this.txtTarifaMensual.Text = "1000";
            // 
            // txtTarifaSemanal
            // 
            this.txtTarifaSemanal.Location = new System.Drawing.Point(120, 80);
            this.txtTarifaSemanal.Name = "txtTarifaSemanal";
            this.txtTarifaSemanal.Size = new System.Drawing.Size(200, 20);
            this.txtTarifaSemanal.TabIndex = 6;
            this.txtTarifaSemanal.Text = "300";
            // 
            // rbMensual
            // 
            this.rbMensual.AutoSize = true;
            this.rbMensual.Location = new System.Drawing.Point(120, 50);
            this.rbMensual.Name = "rbMensual";
            this.rbMensual.Size = new System.Drawing.Size(66, 17);
            this.rbMensual.TabIndex = 5;
            this.rbMensual.Text = "Mensual";
            this.rbMensual.UseVisualStyleBackColor = true;
            // 
            // rbSemanal
            // 
            this.rbSemanal.AutoSize = true;
            this.rbSemanal.Checked = true;
            this.rbSemanal.Location = new System.Drawing.Point(120, 30);
            this.rbSemanal.Name = "rbSemanal";
            this.rbSemanal.Size = new System.Drawing.Size(67, 17);
            this.rbSemanal.TabIndex = 4;
            this.rbSemanal.TabStop = true;
            this.rbSemanal.Text = "Semanal";
            this.rbSemanal.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(20, 200);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(34, 13);
            this.label15.TabIndex = 3;
            this.label15.Text = "Total";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(20, 162);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(52, 13);
            this.label14.TabIndex = 2;
            this.label14.Text = "Cantidad";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(20, 123);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(72, 13);
            this.label13.TabIndex = 1;
            this.label13.Text = "Tarifa mensual";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(20, 83);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(70, 13);
            this.label12.TabIndex = 0;
            this.label12.Text = "Tarifa semanal";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Sistema de Alquiler de Vehículos";
            this.tabControl1.ResumeLayout(false);
            this.tabChofer.ResumeLayout(false);
            this.tabChofer.PerformLayout();
            this.tabVehiculo.ResumeLayout(false);
            this.tabVehiculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAnio)).EndInit();
            this.tabAlquiler.ResumeLayout(false);
            this.tabAlquiler.PerformLayout();
            this.tabCobro.ResumeLayout(false);
            this.tabCobro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabChofer;
        private System.Windows.Forms.TabPage tabVehiculo;
        private System.Windows.Forms.TabPage tabAlquiler;
        private System.Windows.Forms.TabPage tabCobro;

        // Chofer controls
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDNI;
        private System.Windows.Forms.TextBox txtLicencia;
        private System.Windows.Forms.Button btnGuardarChofer;
        private System.Windows.Forms.ListBox lstChoferes;

        // Vehiculo controls
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.NumericUpDown txtAnio;
        private System.Windows.Forms.TextBox txtPatente;
        private System.Windows.Forms.CheckBox chkSeguro;
        private System.Windows.Forms.Button btnGuardarVehiculo;
        private System.Windows.Forms.ListBox lstVehiculos;

        // Alquiler controls
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtContrato;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.ComboBox cmbChofer;
        private System.Windows.Forms.ComboBox cmbVehiculo;
        private System.Windows.Forms.Button btnGuardarAlquiler;
        private System.Windows.Forms.ListBox lstAlquileres;

        // Cobro controls
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.RadioButton rbSemanal;
        private System.Windows.Forms.RadioButton rbMensual;
        private System.Windows.Forms.TextBox txtTarifaSemanal;
        private System.Windows.Forms.TextBox txtTarifaMensual;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblTotal;
    }
}

