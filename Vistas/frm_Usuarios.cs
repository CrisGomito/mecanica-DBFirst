
using Mecanica_DBFirst.Modelos;
using System.Data;
using System.Text;
using System.Security.Cryptography;

namespace Mecanica_DBFirst.Vistas
{
    public partial class frm_Usuarios : Form
    {
        public frm_Usuarios()
        {
            InitializeComponent();
            cmbRol.SelectedIndex = 0;
            CargarUsuarios();
        }
        private void CargarUsuarios()
        {
            try
            {
                using (var db = new MecanicaDbfirstContext())
                {
                    var lista = db.Usuarios
                        .Select(u => new
                        {
                            u.IdUsuario,
                            u.Username,
                            u.Rol
                        })
                        .ToList();

                    dgvUsuarios.DataSource = lista;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string GenerarHash(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] data = sha.ComputeHash(Encoding.UTF8.GetBytes(input));

                StringBuilder sb = new StringBuilder();
                foreach (byte b in data)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }
        private bool ValidarCampos(bool requierePassword)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("El campo 'Username' no puede estar vacío.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbRol.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un rol.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (requierePassword && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Debe ingresar una contraseña.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(requierePassword: true)) return;

            try
            {
                using (var db = new MecanicaDbfirstContext())
                {
                    bool existe = db.Usuarios.Any(u => u.Username == txtUsername.Text);
                    if (existe)
                    {
                        MessageBox.Show("Ya existe un usuario con ese nombre.",
                            "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var u = new Usuario
                    {
                        Username = txtUsername.Text.Trim(),
                        PasswordHash = GenerarHash(txtPassword.Text),
                        Rol = cmbRol.SelectedItem.ToString()
                    };

                    db.Usuarios.Add(u);
                    db.SaveChanges();
                }

                MessageBox.Show("Usuario agregado correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarUsuarios();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Debe seleccionar un usuario de la tabla.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos(requierePassword: false)) return;

            try
            {
                using (var db = new MecanicaDbfirstContext())
                {
                    int id = int.Parse(txtId.Text);
                    var u = db.Usuarios.Find(id);

                    if (u == null)
                    {
                        MessageBox.Show("El usuario no existe.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    bool existe = db.Usuarios
                        .Any(x => x.Username == txtUsername.Text && x.IdUsuario != id);

                    if (existe)
                    {
                        MessageBox.Show("Ya existe otro usuario con ese nombre.",
                            "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    u.Username = txtUsername.Text.Trim();
                    u.Rol = cmbRol.SelectedItem.ToString();

                    if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                        u.PasswordHash = GenerarHash(txtPassword.Text);

                    db.SaveChanges();
                }

                MessageBox.Show("Usuario actualizado correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarUsuarios();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Debe seleccionar un usuario.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar este usuario?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var db = new MecanicaDbfirstContext())
                {
                    int id = int.Parse(txtId.Text);
                    var u = db.Usuarios.Find(id);

                    if (u == null)
                    {
                        MessageBox.Show("El usuario no existe.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    db.Usuarios.Remove(u);
                    db.SaveChanges();
                }

                MessageBox.Show("Usuario eliminado correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarUsuarios();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                txtId.Text = dgvUsuarios.Rows[e.RowIndex].Cells["IdUsuario"].Value.ToString();
                txtUsername.Text = dgvUsuarios.Rows[e.RowIndex].Cells["Username"].Value.ToString();
                cmbRol.SelectedItem = dgvUsuarios.Rows[e.RowIndex].Cells["Rol"].Value.ToString();
                txtPassword.Clear();
            }
            catch
            {
            }
        }
        private void Limpiar()
        {
            txtId.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRol.SelectedIndex = 0;
        }
    }
}
