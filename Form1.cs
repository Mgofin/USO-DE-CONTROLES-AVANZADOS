namespace PIZZERIA_LA_TOSCANA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
    "¿Desea salir del programa?",
    "Confirmar",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            grpExtras.Enabled = false;

            pnlResumen.Visible = false;

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;
        }

        private void rdbPersonal_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled = true;
        }

        private void rdbMediana_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled = true;
        }

        private void rdbFamiliar_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();

            rdbPersonal.Checked = false;
            rdbMediana.Checked = false;
            rdbFamiliar.Checked = false;

            chkQuesoExtra.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;

            rdbLlevar.Checked = false;
            rdbDomicilio.Checked = false;
            rdbLocal.Checked = false;

            nudCantidad.Value = 1;

            grpExtras.Enabled = false;

            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre del cliente");
                txtNombre.Focus();
                return;
            }
            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el teléfono");
                txtTelefono.Focus();
                return;
            }
            if (!rdbPersonal.Checked &&
    !rdbMediana.Checked &&
    !rdbFamiliar.Checked)
            {
                MessageBox.Show("Seleccione un tamaño de pizza");
                return;
            }
            if (!rdbLlevar.Checked &&
    !rdbDomicilio.Checked &&
    !rdbLocal.Checked)
            {
                MessageBox.Show("Seleccione un tipo de entrega");
                return;
            }
            double precioPizza = 0;
            if (rdbPersonal.Checked)
            {
                precioPizza = 350;
            }
            else if (rdbMediana.Checked)
            {
                precioPizza = 550;
            }
            else if (rdbFamiliar.Checked)
            {
                precioPizza = 750;
            }
            double subtotal = precioPizza * (double)nudCantidad.Value;
            double extras = 0;
            if (chkQuesoExtra.Checked)
            {
                extras += 75;
            }

            if (chkPepperoni.Checked)
            {
                extras += 100;
            }

            if (chkVegetales.Checked)
            {
                extras += 60;
            }
            subtotal += extras * (double)nudCantidad.Value;
            double descuento = 0;
            if (subtotal >= 2000)
            {
                descuento = subtotal * 0.10;
            }
            double recargo = 0;
            if (rdbDomicilio.Checked)
            {
                recargo = 150;
            }
            double total = subtotal - descuento + recargo;
            pnlResumen.Visible = true;
            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");

            lblDescuento.Text = "RD$ " + descuento.ToString("N2");

            lblRecargo.Text = "RD$ " + recargo.ToString("N2");

            lblTotal.Text = "RD$ " + total.ToString("N2");

        }
    }
}
