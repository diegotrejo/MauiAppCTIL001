namespace MauiAppCTIL001
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            lbltexto.Text = $"O botão foi clicado {count} vezes.";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private void cmdOk_Clicked(object sender, EventArgs e)
        {
            // navegar o abrir la pagina 2
            Navigation.PushAsync(new Pagina2( 1, txtNombres.Text, 70));
        }

        private void swOpciones_Toggled(object sender, ToggledEventArgs e)
        {
            DisplayAlert("Alerta", $"El valor del switch es: {e.Value}", "OK");
        }

        private void rbOpcion1_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value == true)
            {
                RadioButton rd = (RadioButton)sender;
                // mostrar el Caption del RadioButton seleccionado
                DisplayAlert("Alerta", $"El texto del RadioButton es: {rd.Content}", "OK");
            }
        }
    }
}
