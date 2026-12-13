using System;
using System.Collections.Generic;
using System.Text;

namespace CasaFiore
{
    internal class ArregloFloral
    {
        private string codigo = "";
        private string nombre = "";
        private double precio;
        private int stock;

        public ArregloFloral(string codigo, string nombre, double precio, int stock)
        {
            Codigo = codigo;
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
        }

        public string Codigo
        {
            get { return codigo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El código del arreglo no puede estar vacio");
                codigo = value;
            }
        }
            
        public string Nombre
        {
            get { return nombre; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre del arreglo no puede estar vacio.");
                nombre = value;
            }
        }

        public double Precio
        {
            get { return precio; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("El precio debe ser mayor a 0.");
                precio = value;
            }
        }

        public int Stock
        {
            get { return stock; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("La existencia no puede ser negativa.");
                stock = value;
            }
        }

        public double CalcularValorTotal()
        {
            return precio * stock;
        }
        public override string ToString()
        {
            return $"{codigo} - {nombre} (Stock disponible: {stock})";
        }
        public bool EsStockBajo()
        {
            return stock <= 5;
        }

    }
}
