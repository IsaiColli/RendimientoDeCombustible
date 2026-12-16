using System;
using System.Collections.Generic;
using System.Text;

namespace RendimientodeCombustibl.Maui.Models
{
    public static class CalculadoraRendimientoDeCombustible
    {
        public static decimal KmPorLitro(decimal distancia, decimal litro)
        {
            return distancia / litro;
        }
        public static decimal LitroPor100km(decimal distancia, decimal litro)
        {

            return (litro * 100) / distancia;
        }
    }
}
