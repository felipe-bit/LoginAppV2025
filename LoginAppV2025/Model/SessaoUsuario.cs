using LoginAppV2025.Model; // ou Models

namespace LoginAppV2025.Services
{
    public static class SessaoUsuario
    {
        public static Usuario UsuarioLogado { get; private set; }

        public static void IniciarSessao(Usuario usuario)
        {
            UsuarioLogado = usuario;
        }

        public static void EncerrarSessao()
        {
            UsuarioLogado = null;
        }
    }
}