using LoginAppV2025.ViewModels; // Adiciona a referência à pasta de ViewModels

namespace LoginAppV2025.Pages
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();

            // Conecta a parte visual (XAML) com a lógica (ViewModel)
            BindingContext = new HomePageViewModel();
        }
    }
}