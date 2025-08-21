using LoginAppV2025.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace LoginAppV2025.ViewModels
{
    public class PerfilViewModel : INotifyPropertyChanged
    {
        private string _nome;
        public string Nome
        {
            get => _nome;
            set { _nome = value; OnPropertyChanged(); }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        private string _caminhoFotoPerfil;
        public string CaminhoFotoPerfil
        {
            get => _caminhoFotoPerfil;
            set { _caminhoFotoPerfil = value; OnPropertyChanged(); }
        }

        public ICommand AlterarFotoCommand { get; }

        public PerfilViewModel()
        {
            CarregarDadosUsuario();
            AlterarFotoCommand = new Command(async () => await AlterarFoto());
        }

        private void CarregarDadosUsuario()
        {
            var usuario = SessaoUsuario.UsuarioLogado;
            if (usuario != null)
            {
                Nome = usuario.Nome;
                Email = usuario.Email;
                CaminhoFotoPerfil = usuario.CaminhoFotoPerfil ?? "default_profile_icon.png"; // Usa uma imagem padrão se não houver foto
            }
        }

        private async Task AlterarFoto()
        {
            var resultado = await MediaPicker.PickPhotoAsync();
            if (resultado != null)
            {
                CaminhoFotoPerfil = resultado.FullPath;
                SessaoUsuario.UsuarioLogado.CaminhoFotoPerfil = resultado.FullPath;
                // Aqui você também deveria atualizar o usuário no ServicoDeUsuario
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}