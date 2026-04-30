using Microsoft.Extensions.DependencyInjection;

namespace MauiAppLogin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new Login(); //Lembrar de colocar amanhã o AppShell
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 600;
            
            return window;
        }
    }
}

//Primeiro arquivo a ser tralhado amanhã App.xaml.cs
//Depois eu adiciono novas telas Login e Protegida
// Lembrar de criar a classe DadosUsuario para armazenar os dados dos usuários no arquivo Login.xaml.cs