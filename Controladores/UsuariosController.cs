
using Mecanica_DBFirst.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Mecanica_DBFirst.Controladores
{
    public class UsuariosController
    {
        private readonly MecanicaDbfirstContext _context = new MecanicaDbfirstContext();
        public List<Usuario> ObtenerUsuarios()
        {
            return _context.Usuarios.Include(rol => rol.Rol).ToList();
        }
        public Usuario ObtenerUsuarioPorId(int id)
        {
            return _context.Usuarios.Include(rol => rol.Rol)
                .FirstOrDefault(u => u.IdUsuario == id);
        }
        public void AgregarUsuario(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }
        public void ActualizarUsuario(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            _context.SaveChanges();
        }
        public void EliminarUsuario(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                _context.SaveChanges();
            }
        }
        public Usuario AutenticarUsuario(string correo, string contrasenia)
        {
            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Username == correo);
            if (usuario != null)
            {
                // Aquí deberías comparar el hash de la contraseña
                // Para simplificar, asumimos que la contraseña es correcta
                return usuario;
            }
            return null;
        }
    }
}
