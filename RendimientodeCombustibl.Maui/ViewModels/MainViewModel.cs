using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RendimientodeCombustibl.Maui.Models;

namespace RendimientodeCombustibl.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _distancia;
        [ObservableProperty] private string _litro;
        [ObservableProperty] private string _rendkm;
        [ObservableProperty] private string _rendlit;

        [RelayCommand]
        public void Calcular()
        {
            decimal distancia = decimal.Parse(Distancia);
            decimal litro = decimal.Parse(Litro);

            decimal rendkm = CalculadoraRendimientoDeCombustible.KmPorLitro(distancia, litro);
            decimal rendlit = CalculadoraRendimientoDeCombustible.LitroPor100km(distancia, litro);

            Rendkm = rendkm.ToString("F2");
            Rendlit = rendlit.ToString("F2");
        }

        [RelayCommand]
        public void Limpiar()
        {
            Distancia = string.Empty;
            Litro = string.Empty;
            Rendlit = string.Empty;
            Rendkm = string.Empty;
        }

    }
}
