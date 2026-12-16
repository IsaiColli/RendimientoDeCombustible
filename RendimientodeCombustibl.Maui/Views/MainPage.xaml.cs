using RendimientodeCombustibl.Maui.ViewModels;

namespace RendimientodeCombustibl.Maui.Views;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		BindingContext = new MainViewModel();
	}
}