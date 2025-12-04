namespace MauiAppCTIL001
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // DEFINIR QUE SE VA A USAR NAVIGATION PAGE (PILA DE NAVEGACION)
            return new Window(new NavigationPage(new AppShell()));
        }
    }
}