
namespace Mecanica_DBFirst.Vistas.Main
{

    public partial class frm_dashboard : Form
    {
        public static Panel PanelContenedorGlobal;
        private frm_login _login;
        public frm_dashboard(frm_login login)
        {
            InitializeComponent();
            _login = login;
            PanelContenedorGlobal = panelContenedor;
        }

        private void frm_dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            _login.Show();
        }

        //método general para cargar formularios dentro del panel contenedor
        public static void CargarVistaEnPanel(Form vista)
        {
            PanelContenedorGlobal.Controls.Clear();

            //configuramos el formulario para funcionar como control
            vista.TopLevel = false;
            vista.FormBorderStyle = FormBorderStyle.None;
            vista.Dock = DockStyle.Fill;

            PanelContenedorGlobal.Controls.Add(vista); //agrega al panel
            vista.Show();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CargarVistaEnPanel(new frm_Clientes());
        }

        private void vehiculosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CargarVistaEnPanel(new frm_Vehiculos());
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CargarVistaEnPanel(new frm_Usuarios());
        }
    }
}
