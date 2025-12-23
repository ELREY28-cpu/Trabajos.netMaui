using RegistrodeUsuarios.Models;

namespace RegistrodeUsuarios.Services
{
    public interface IUsuarioService
    {
        Task<bool> RegistrarUsuarioAsync(Usuario usuario);
        Task<List<Usuario>> ObtenerUsuariosAsync();
    }

    public class UsuarioService : IUsuarioService
    {
        private readonly List<Usuario> _usuarios = new();
        private int _nextId = 1;

        public Task<bool> RegistrarUsuarioAsync(Usuario usuario)
        {
            // Verificar si el email ya existe
            if (_usuarios.Any(u => u.Email.Equals(usuario.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return Task.FromResult(false);
            }

            usuario.Id = _nextId++;
            usuario.FechaRegistro = DateTime.Now;
            _usuarios.Add(usuario);
            return Task.FromResult(true);
        }

        public Task<List<Usuario>> ObtenerUsuariosAsync()
        {
            return Task.FromResult(_usuarios.ToList());
        }
    }
}

