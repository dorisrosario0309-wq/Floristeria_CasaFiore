using System;
using System.Collections.Generic;
using System.Text;

namespace CasaFiore
{
    public class ItemCarrito
    {
        public ArregloFloral Arreglo { get; set; }
        public int Cantidad { get; set; }

        public ItemCarrito(ArregloFloral arreglo, int cantidad = 1)
        {
            Arreglo = arreglo;
            Cantidad = cantidad;
        }

        public double Subtotal => Arreglo.Precio * Cantidad;
    }
}
