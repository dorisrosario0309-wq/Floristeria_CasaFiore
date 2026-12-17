using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace CasaFiore
{
    public static class CarritoCompras
    {
        public static List<ItemCarrito> Items { get; } = new List<ItemCarrito>();

        public static void Agregar(ArregloFloral arreglo)
        {
            var existente = Items.FirstOrDefault(i => i.Arreglo.Codigo == arreglo.Codigo);
            if (existente != null)
                existente.Cantidad++;
            else
                Items.Add(new ItemCarrito(arreglo, 1));
        }

        public static int TotalArticulos => Items.Sum(i => i.Cantidad);
        public static double TotalPagar => Items.Sum(i => i.Subtotal);
    }
}
