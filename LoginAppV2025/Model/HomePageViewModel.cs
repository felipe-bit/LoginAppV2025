using System.Windows.Input;

namespace LoginAppV2025.ViewModels
{
    public class HomePageViewModel
    {
        public ICommand IrParaPerfilCommand { get; }

        public HomePageViewModel()
        {
            IrParaPerfilCommand = new Command(async () => await IrParaPerfil());
        }

        private async Task IrParaPerfil()
        {
            await Shell.Current.GoToAsync("PerfilPage");
        }
    }
}