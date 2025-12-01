
namespace Mecanica_DBFirst.Vistas
{
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using Mecanica_DBFirst.Controladores;
    using Mecanica_DBFirst.Vistas.Main;

    public partial class frm_login : Form
    {
        private readonly UsuariosController _usuariosController = new UsuariosController();
        public frm_login()
        {
            InitializeComponent();
        }
        private void btn_Ingresar2_Click(object sender, EventArgs e)
        {
            var usuario = _usuariosController
                .AutenticarUsuario(txt_Correo.Text, txt_Contrasenia.Text);
            if (usuario != null)
            {

                MessageBox.Show("Inicio de sesión exitoso");
                frm_dashboard dashboard = new frm_dashboard(this);
                dashboard.Show();
                this.Hide();
                limpiarCampos();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }
        private void limpiarCampos()
        {
            txt_Correo.Text = string.Empty;
            txt_Contrasenia.Text = string.Empty;
        }
    }
}
