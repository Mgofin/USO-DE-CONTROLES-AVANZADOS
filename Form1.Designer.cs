namespace PIZZERIA_LA_TOSCANA
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpCliente = new GroupBox();
            nudCantidad = new NumericUpDown();
            txtNombre = new TextBox();
            label3 = new Label();
            txtTelefono = new TextBox();
            label2 = new Label();
            label1 = new Label();
            grpTamano = new GroupBox();
            panel2 = new Panel();
            panel1 = new Panel();
            rdbFamiliar = new RadioButton();
            rdbPersonal = new RadioButton();
            rdbMediana = new RadioButton();
            grpExtras = new GroupBox();
            chkVegetales = new CheckBox();
            chkPepperoni = new CheckBox();
            chkQuesoExtra = new CheckBox();
            grpEntrega = new GroupBox();
            rdbLocal = new RadioButton();
            rdbLlevar = new RadioButton();
            rdbDomicilio = new RadioButton();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            pnlEncabezado = new Panel();
            label5 = new Label();
            label4 = new Label();
            pnlResumen = new Panel();
            lblTotal = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            pnlBotones = new Panel();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            grpTamano.SuspendLayout();
            grpExtras.SuspendLayout();
            grpEntrega.SuspendLayout();
            pnlEncabezado.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudCantidad);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(label3);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(label2);
            grpCliente.Controls.Add(label1);
            grpCliente.ForeColor = Color.Maroon;
            grpCliente.Location = new Point(12, 113);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(848, 111);
            grpCliente.TabIndex = 0;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del pedido";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(613, 70);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(117, 31);
            nudCantidad.TabIndex = 4;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(175, 27);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(602, 31);
            txtNombre.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(520, 70);
            label3.Name = "label3";
            label3.Size = new Size(87, 25);
            label3.TabIndex = 2;
            label3.Text = "Cantidad:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(175, 64);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(312, 31);
            txtTelefono.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(6, 64);
            label2.Name = "label2";
            label2.Size = new Size(83, 25);
            label2.TabIndex = 1;
            label2.Text = "Telefono:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(6, 27);
            label1.Name = "label1";
            label1.Size = new Size(163, 25);
            label1.TabIndex = 0;
            label1.Text = "Nombre completo:";
            // 
            // grpTamano
            // 
            grpTamano.Controls.Add(panel2);
            grpTamano.Controls.Add(panel1);
            grpTamano.Controls.Add(rdbFamiliar);
            grpTamano.Controls.Add(rdbPersonal);
            grpTamano.Controls.Add(rdbMediana);
            grpTamano.ForeColor = Color.Maroon;
            grpTamano.Location = new Point(12, 230);
            grpTamano.Name = "grpTamano";
            grpTamano.Size = new Size(256, 135);
            grpTamano.TabIndex = 1;
            grpTamano.TabStop = false;
            grpTamano.Text = "Tamaño";
            // 
            // panel2
            // 
            panel2.Location = new Point(6, 150);
            panel2.Name = "panel2";
            panel2.Size = new Size(836, 107);
            panel2.TabIndex = 9;
            // 
            // panel1
            // 
            panel1.Location = new Point(-6, 150);
            panel1.Name = "panel1";
            panel1.Size = new Size(848, 110);
            panel1.TabIndex = 9;
            // 
            // rdbFamiliar
            // 
            rdbFamiliar.AutoSize = true;
            rdbFamiliar.ForeColor = Color.Black;
            rdbFamiliar.Location = new Point(6, 100);
            rdbFamiliar.Name = "rdbFamiliar";
            rdbFamiliar.Size = new Size(97, 29);
            rdbFamiliar.TabIndex = 3;
            rdbFamiliar.TabStop = true;
            rdbFamiliar.Text = "Familiar";
            rdbFamiliar.UseVisualStyleBackColor = true;
            // 
            // rdbPersonal
            // 
            rdbPersonal.AutoSize = true;
            rdbPersonal.ForeColor = Color.Black;
            rdbPersonal.Location = new Point(6, 30);
            rdbPersonal.Name = "rdbPersonal";
            rdbPersonal.Size = new Size(103, 29);
            rdbPersonal.TabIndex = 0;
            rdbPersonal.TabStop = true;
            rdbPersonal.Text = "Personal";
            rdbPersonal.UseVisualStyleBackColor = true;
            rdbPersonal.CheckedChanged += rdbPersonal_CheckedChanged;
            // 
            // rdbMediana
            // 
            rdbMediana.AutoSize = true;
            rdbMediana.ForeColor = Color.Black;
            rdbMediana.Location = new Point(6, 65);
            rdbMediana.Name = "rdbMediana";
            rdbMediana.Size = new Size(105, 29);
            rdbMediana.TabIndex = 2;
            rdbMediana.TabStop = true;
            rdbMediana.Text = "Mediana";
            rdbMediana.UseVisualStyleBackColor = true;
            rdbMediana.CheckedChanged += rdbMediana_CheckedChanged;
            // 
            // grpExtras
            // 
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Controls.Add(chkPepperoni);
            grpExtras.Controls.Add(chkQuesoExtra);
            grpExtras.ForeColor = Color.Maroon;
            grpExtras.Location = new Point(291, 230);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(282, 136);
            grpExtras.TabIndex = 2;
            grpExtras.TabStop = false;
            grpExtras.Text = "Extras";
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.ForeColor = Color.Black;
            chkVegetales.Location = new Point(6, 100);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(113, 29);
            chkVegetales.TabIndex = 5;
            chkVegetales.Text = "Vegetales";
            chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.ForeColor = Color.Black;
            chkPepperoni.Location = new Point(6, 65);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(118, 29);
            chkPepperoni.TabIndex = 4;
            chkPepperoni.Text = "Pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkQuesoExtra
            // 
            chkQuesoExtra.AutoSize = true;
            chkQuesoExtra.ForeColor = Color.Black;
            chkQuesoExtra.Location = new Point(6, 30);
            chkQuesoExtra.Name = "chkQuesoExtra";
            chkQuesoExtra.Size = new Size(133, 29);
            chkQuesoExtra.TabIndex = 3;
            chkQuesoExtra.Text = "Queso Extra";
            chkQuesoExtra.UseVisualStyleBackColor = true;
            // 
            // grpEntrega
            // 
            grpEntrega.Controls.Add(rdbLocal);
            grpEntrega.Controls.Add(rdbLlevar);
            grpEntrega.Controls.Add(rdbDomicilio);
            grpEntrega.ForeColor = Color.Maroon;
            grpEntrega.Location = new Point(590, 230);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Size = new Size(261, 136);
            grpEntrega.TabIndex = 3;
            grpEntrega.TabStop = false;
            grpEntrega.Text = "Entrega";
            // 
            // rdbLocal
            // 
            rdbLocal.AutoSize = true;
            rdbLocal.ForeColor = Color.Black;
            rdbLocal.Location = new Point(6, 100);
            rdbLocal.Name = "rdbLocal";
            rdbLocal.Size = new Size(115, 29);
            rdbLocal.TabIndex = 3;
            rdbLocal.TabStop = true;
            rdbLocal.Text = "En el local";
            rdbLocal.UseVisualStyleBackColor = true;
            // 
            // rdbLlevar
            // 
            rdbLlevar.AutoSize = true;
            rdbLlevar.ForeColor = Color.Black;
            rdbLlevar.Location = new Point(6, 30);
            rdbLlevar.Name = "rdbLlevar";
            rdbLlevar.Size = new Size(116, 29);
            rdbLlevar.TabIndex = 0;
            rdbLlevar.TabStop = true;
            rdbLlevar.Text = "Para llevar";
            rdbLlevar.UseVisualStyleBackColor = true;
            // 
            // rdbDomicilio
            // 
            rdbDomicilio.AutoSize = true;
            rdbDomicilio.ForeColor = Color.Black;
            rdbDomicilio.Location = new Point(6, 65);
            rdbDomicilio.Name = "rdbDomicilio";
            rdbDomicilio.Size = new Size(127, 29);
            rdbDomicilio.TabIndex = 2;
            rdbDomicilio.TabStop = true;
            rdbDomicilio.Text = "A domicilio";
            rdbDomicilio.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(27, 15);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(229, 70);
            btnCalcular.TabIndex = 4;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(307, 15);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(226, 70);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(584, 15);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(227, 70);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += button3_Click;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Firebrick;
            pnlEncabezado.Controls.Add(label5);
            pnlEncabezado.Controls.Add(label4);
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(848, 95);
            pnlEncabezado.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(307, 54);
            label5.Name = "label5";
            label5.Size = new Size(226, 32);
            label5.TabIndex = 1;
            label5.Text = "Registro de pedidos";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(203, 0);
            label4.Name = "label4";
            label4.Size = new Size(475, 54);
            label4.TabIndex = 0;
            label4.Text = "PIZEERIA LA TOSCONA";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.FromArgb(255, 224, 192);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(label9);
            pnlResumen.Controls.Add(label8);
            pnlResumen.Controls.Add(label7);
            pnlResumen.Controls.Add(label6);
            pnlResumen.Location = new Point(12, 377);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(845, 177);
            pnlResumen.TabIndex = 9;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.Maroon;
            lblTotal.Location = new Point(246, 132);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(96, 38);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "RD$ 0";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(175, 85);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(61, 25);
            lblRecargo.TabIndex = 6;
            lblRecargo.Text = "RD$ 0";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(175, 48);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(61, 25);
            lblDescuento.TabIndex = 5;
            lblDescuento.Text = "RD$ 0";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(175, 12);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(61, 25);
            lblSubtotal.TabIndex = 4;
            lblSubtotal.Text = "RD$ 0";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Maroon;
            label9.Location = new Point(3, 132);
            label9.Name = "label9";
            label9.Size = new Size(237, 38);
            label9.TabIndex = 3;
            label9.Text = "TOTAL A PAGAR:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(9, 85);
            label8.Name = "label8";
            label8.Size = new Size(80, 25);
            label8.TabIndex = 2;
            label8.Text = "Recargo:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(9, 48);
            label7.Name = "label7";
            label7.Size = new Size(100, 25);
            label7.TabIndex = 1;
            label7.Text = "Descuento:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(9, 12);
            label6.Name = "label6";
            label6.Size = new Size(83, 25);
            label6.TabIndex = 0;
            label6.Text = "Subtotal:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(255, 255, 192);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(12, 577);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(845, 106);
            pnlBotones.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(872, 695);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(pnlEncabezado);
            Controls.Add(grpEntrega);
            Controls.Add(grpExtras);
            Controls.Add(grpTamano);
            Controls.Add(grpCliente);
            Name = "Form1";
            Text = "La Toscona - Pedidos";
            Load += Form1_Load_1;
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            grpTamano.ResumeLayout(false);
            grpTamano.PerformLayout();
            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();
            grpEntrega.ResumeLayout(false);
            grpEntrega.PerformLayout();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpCliente;
        private Label label1;
        private Label label2;
        private Label label3;
        private NumericUpDown nudCantidad;
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private GroupBox grpTamano;
        private RadioButton rdbFamiliar;
        private RadioButton rdbPersonal;
        private RadioButton rdbMediana;
        private GroupBox grpExtras;
        private CheckBox chkVegetales;
        private CheckBox chkPepperoni;
        private CheckBox chkQuesoExtra;
        private GroupBox grpEntrega;
        private RadioButton rdbLocal;
        private RadioButton rdbLlevar;
        private RadioButton rdbDomicilio;
        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;
        private Panel pnlEncabezado;
        private Label label4;
        private Label label5;
        private Panel panel2;
        private Panel panel1;
        private Panel pnlResumen;
        private Label label6;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label lblTotal;
        private Label lblRecargo;
        private Label lblDescuento;
        private Label lblSubtotal;
        private Panel pnlBotones;
    }
}
