
using Mecanica_DBFirst.Modelos;
using System.Data;

namespace Mecanica_DBFirst.Vistas
{
    public partial class frm_Vehiculos : Form
    {
        public frm_Vehiculos()
        {
            InitializeComponent();
            CargarClientes();
            CargarVehiculos();
        }
        private void CargarClientes()
        {
            using (var db = new MecanicaDbfirstContext())
            {
                var clientes = db.Clientes
                                 .OrderBy(c => c.Nombre)
                                 .ToList();

                cmbCliente.DataSource = clientes;
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "IdCliente";
            }
        }
        private void CargarVehiculos()
        {
            using (var db = new MecanicaDbfirstContext())
            {
                var lista = db.Vehiculos
                    .Select(v => new
                    {
                        v.IdVehiculo,
                        v.Marca,
                        v.Modelo,
                        v.Placa,
                        Cliente = v.IdClienteNavigation.Nombre,
                        v.IdCliente
                    })
                    .ToList();

                dgvVehiculos.DataSource = lista;
            }

            dgvVehiculos.ClearSelection();
        }
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show("La marca es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMarca.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                MessageBox.Show("El modelo es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtModelo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPlaca.Text))
            {
                MessageBox.Show("La placa es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPlaca.Focus();
                return false;
            }

            if (cmbCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                using (var db = new MecanicaDbfirstContext())
                {
                    var veh = new Vehiculo
                    {
                        Marca = txtMarca.Text.Trim(),
                        Modelo = txtModelo.Text.Trim(),
                        Placa = txtPlaca.Text.Trim(),
                        IdCliente = (int)cmbCliente.SelectedValue
                    };

                    db.Vehiculos.Add(veh);
                    db.SaveChanges();
                }

                MessageBox.Show("Vehículo agregado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarVehiculos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar vehículo:\n{ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Debe seleccionar un vehículo para editar.", "Advertencia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos()) return;

            try
            {
                using (var db = new MecanicaDbfirstContext())
                {
                    int id = int.Parse(txtId.Text);
                    var veh = db.Vehiculos.Find(id);

                    if (veh == null)
                    {
                        MessageBox.Show("El vehículo no existe.", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    veh.Marca = txtMarca.Text.Trim();
                    veh.Modelo = txtModelo.Text.Trim();
                    veh.Placa = txtPlaca.Text.Trim();
                    veh.IdCliente = (int)cmbCliente.SelectedValue;

                    db.SaveChanges();
                }

                MessageBox.Show("Vehículo editado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarVehiculos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar vehículo:\n{ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Debe seleccionar un vehículo para eliminar.", "Advertencia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de que desea eliminar este vehículo?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (var db = new MecanicaDbfirstContext())
                {
                    int id = int.Parse(txtId.Text);
                    var veh = db.Vehiculos.Find(id);

                    if (veh == null)
                    {
                        MessageBox.Show("El vehículo no existe.", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    db.Vehiculos.Remove(veh);
                    db.SaveChanges();
                }

                MessageBox.Show("Vehículo eliminado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarVehiculos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar vehículo:\n{ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtId.Text = dgvVehiculos.Rows[e.RowIndex].Cells["IdVehiculo"].Value.ToString();
            txtMarca.Text = dgvVehiculos.Rows[e.RowIndex].Cells["Marca"].Value.ToString();
            txtModelo.Text = dgvVehiculos.Rows[e.RowIndex].Cells["Modelo"].Value.ToString();
            txtPlaca.Text = dgvVehiculos.Rows[e.RowIndex].Cells["Placa"].Value.ToString();
            cmbCliente.SelectedValue =
                dgvVehiculos.Rows[e.RowIndex].Cells["IdCliente"].Value;
        }
        private void Limpiar()
        {
            txtId.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtPlaca.Clear();

            if (cmbCliente.Items.Count > 0)
                cmbCliente.SelectedIndex = 0;

            dgvVehiculos.ClearSelection();
        }
    }
}
