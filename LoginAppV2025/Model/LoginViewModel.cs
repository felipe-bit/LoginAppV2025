using LoginAppV2025.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace LoginAppV2025.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        private string _senha;
        public string Senha
        {
            get => _senha;
            set { _senha = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public ICommand IrParaCadastroCommand { get; }
        public ICommand EsqueciSenhaCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new Command(async () => await EfetuarLogin());
            IrParaCadastroCommand = new Command(async () => await IrParaCadastro());
            EsqueciSenhaCommand = new Command(async () => await IrParaEsqueciSenha());
        }

        private async Task EfetuarLogin()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Senha))
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Digite o e-mail e a senha.", "OK");
                return;
            }

            // 1. Usa o serviço para encontrar o usuário pelo e-mail
            var usuario = ServicoDeUsuario.EncontrarUsuarioPorEmail(Email);

            // 2. Verifica se o usuário existe e se a senha está correta
            if (usuario != null && usuario.Senha == Senha)
            {
                // Login bem-sucedido! Salva os dados do usuário na sessão.
                SessaoUsuario.IniciarSessao(usuario);

                // Navega para a HomePage. O "//" na frente limpa a pilha de navegação.
                await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                // Login falhou
                await Application.Current.MainPage.DisplayAlert("Falha no Login", "E-mail ou senha incorretos.", "OK");
            }
        }

        private async Task IrParaCadastro()
        {
            // Navega para a página de cadastro
            await Shell.Current.GoToAsync("EditaUsuarioPage");
        }

        private async Task IrParaEsqueciSenha()
        {
            // Navega para a página de esqueci a senha
            await Shell.Current.GoToAsync("EsqueciSenha");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}