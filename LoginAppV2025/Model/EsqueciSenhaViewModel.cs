// ViewModels/EsqueciSenhaViewModel.cs
using LoginAppV2025.Model; // Verifique se o namespace do seu modelo é este
using LoginAppV2025.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace LoginAppV2025.ViewModels
{
    public class EsqueciSenhaViewModel : INotifyPropertyChanged
    {
        private string _codigoVerificacao;

        private string _email;
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }

        private string _codigo;
        public string Codigo { get => _codigo; set { _codigo = value; OnPropertyChanged(); } }
        private string _novaSenha;
        public string NovaSenha { get => _novaSenha; set { _novaSenha = value; OnPropertyChanged(); } }
        private string _confirmarNovaSenha;
        public string ConfirmarNovaSenha { get => _confirmarNovaSenha; set { _confirmarNovaSenha = value; OnPropertyChanged(); } }
        private bool _isPasso1Visivel = true;
        public bool IsPasso1Visivel { get => _isPasso1Visivel; set { _isPasso1Visivel = value; OnPropertyChanged(); } }
        private bool _isPasso2Visivel = false;
        public bool IsPasso2Visivel { get => _isPasso2Visivel; set { _isPasso2Visivel = value; OnPropertyChanged(); } }

        public ICommand EnviarCodigoCommand { get; }
        public ICommand RedefinirSenhaCommand { get; }
        public ICommand VoltarCommand { get; }

        public EsqueciSenhaViewModel()
        {
            EnviarCodigoCommand = new Command(async () => await EnviarCodigo());
            RedefinirSenhaCommand = new Command(async () => await RedefinirSenha());
            VoltarCommand = new Command(async () => await VoltarParaLogin());
        }

        private async Task EnviarCodigo()
        {
            var usuario = ServicoDeUsuario.EncontrarUsuarioPorEmail(Email);

            if (usuario == null)
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "E-mail não encontrado em nosso sistema.", "OK");
                return;
            }

            _codigoVerificacao = new Random().Next(100000, 999999).ToString();
            await Application.Current.MainPage.DisplayAlert("Código Enviado", $"Um código de verificação foi enviado (para fins de teste, o código é: {_codigoVerificacao}).", "OK");

            IsPasso1Visivel = false;
            IsPasso2Visivel = true;
        }

        private async Task RedefinirSenha()
        {
            if (string.IsNullOrWhiteSpace(Codigo) || Codigo != _codigoVerificacao)
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Código de verificação incorreto.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(NovaSenha) || NovaSenha.Length < 6)
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "A nova senha deve ter pelo menos 6 caracteres.", "OK");
                return;
            }
            if (NovaSenha != ConfirmarNovaSenha)
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "As senhas não coincidem.", "OK");
                return;
            }

            bool sucesso = ServicoDeUsuario.AtualizarSenha(Email, NovaSenha);

            if (sucesso)
            {
                await Application.Current.MainPage.DisplayAlert("Sucesso", "Sua senha foi redefinida com sucesso!", "OK");
                await VoltarParaLogin();
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Não foi possível atualizar a senha. Tente novamente.", "OK");
            }
        }

        private async Task VoltarParaLogin()
        {
            // CORRIGIDO: Usando a navegação da página principal para voltar.
            // Este é o método correto para navegar a partir de um ViewModel sem usar Shell.
            await Application.Current.MainPage.Navigation.PopAsync();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}