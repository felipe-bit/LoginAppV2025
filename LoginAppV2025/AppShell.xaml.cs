using LoginAppV2025.Pages;

namespace LoginAppV2025
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // ...
            Routing.RegisterRoute(nameof(EditaUsuarioPage), typeof(EditaUsuarioPage));
            Routing.RegisterRoute(nameof(EsqueciSenha), typeof(EsqueciSenha));

            // ADICIONE A ROTA PARA A PÁGINA DE PERFIL
            Routing.RegisterRoute(nameof(PerfilPage), typeof(PerfilPage));
        }

    }
}
