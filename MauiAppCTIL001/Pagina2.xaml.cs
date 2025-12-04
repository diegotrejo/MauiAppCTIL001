

namespace MauiAppCTIL001;

public partial class Pagina2 : ContentPage
{
	public Pagina2()
	{
		InitializeComponent();
	}

	public Pagina2(int id, string nombre, int edad)
	{ 
		InitializeComponent();
		lblPagina2.Text = $"Hola: {nombre}, sé que tienes {edad} años de edad !";
    }

    private void cmdGoBack_Clicked(object sender, EventArgs e)
    {
		Navigation.PopAsync();
    }
}