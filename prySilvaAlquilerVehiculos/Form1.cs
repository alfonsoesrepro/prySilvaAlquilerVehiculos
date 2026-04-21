using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using prySilvaAlquilerVehiculos.Models;

namespace prySilvaAlquilerVehiculos
{
    public partial class Form1 : Form
    {
        private List<Chofer> choferes = new List<Chofer>();
        private List<Vehiculo> vehiculos = new List<Vehiculo>();
        private List<Alquiler> alquileres = new List<Alquiler>();

        public Form1()
        {
            InitializeComponent();
            UpdateBindings();
        }

        private void UpdateBindings()
        {
            lstChoferes.Items.Clear();
            foreach (var c in choferes) lstChoferes.Items.Add(c);

            lstVehiculos.Items.Clear();
            foreach (var v in vehiculos) lstVehiculos.Items.Add(v);

            lstAlquileres.Items.Clear();
            foreach (var a in alquileres) lstAlquileres.Items.Add(a);

            cmbChofer.Items.Clear();
            foreach (var c in choferes) cmbChofer.Items.Add(c);

            cmbVehiculo.Items.Clear();
            foreach (var v in vehiculos) cmbVehiculo.Items.Add(v);
        }

        private void btnGuardarChofer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDNI.Text))
            {
                MessageBox.Show("Ingrese DNI");
                return;
            }

            var c = new Chofer { DNI = txtDNI.Text.Trim(), Licencia = txtLicencia.Text.Trim() };
            choferes.Add(c);
            UpdateBindings();
            txtDNI.Clear(); txtLicencia.Clear();
        }

        private void btnGuardarVehiculo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show("Ingrese Marca");
                return;
            }

            var v = new Vehiculo
            {
                Marca = txtMarca.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                Anio = (int)txtAnio.Value,
                Patente = txtPatente.Text.Trim(),
                Seguro = chkSeguro.Checked
            };

            vehiculos.Add(v);
            UpdateBindings();
            txtMarca.Clear(); txtModelo.Clear(); txtPatente.Clear(); chkSeguro.Checked = false;
        }

        private void btnGuardarAlquiler_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContrato.Text))
            {
                MessageBox.Show("Ingrese contrato");
                return;
            }

            if (cmbChofer.SelectedItem == null || cmbVehiculo.SelectedItem == null)
            {
                MessageBox.Show("Seleccione chofer y vehiculo");
                return;
            }

            var a = new Alquiler
            {
                Contrato = txtContrato.Text.Trim(),
                Fecha = dtpFecha.Value.Date,
                Chofer = (Chofer)cmbChofer.SelectedItem,
                Vehiculo = (Vehiculo)cmbVehiculo.SelectedItem,
                Tiempo = 0
            };

            alquileres.Add(a);
            UpdateBindings();
            txtContrato.Clear();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            decimal tarifa = 0;
            if (rbSemanal.Checked)
            {
                if (!decimal.TryParse(txtTarifaSemanal.Text, out tarifa))
                {
                    MessageBox.Show("Tarifa semanal inválida");
                    return;
                }
            }
            else
            {
                if (!decimal.TryParse(txtTarifaMensual.Text, out tarifa))
                {
                    MessageBox.Show("Tarifa mensual inválida");
                    return;
                }
            }

            var cantidad = (int)numCantidad.Value;
            var total = tarifa * cantidad;
            lblTotal.Text = total.ToString("C2");
        }
    }
}
