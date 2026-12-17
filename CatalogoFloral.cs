using System;
using System.Collections.Generic;
using System.Linq;

namespace CasaFiore
{
    public class CatalogoFloral
    {
        // Instancia única compartida entre FrmCatalogoDoris y CatalogoclienteDoris
        public static CatalogoFloral Instancia { get; } = new CatalogoFloral();

        private List<ArregloFloral> listaArreglos = new List<ArregloFloral>();

        public CatalogoFloral()
        {
            listaArreglos = new List<ArregloFloral>();
        }

        public int TotalArreglos
        {
            get { return listaArreglos.Count; }
        }

        public void Agregar(ArregloFloral arreglo)
        {
            if (BuscarPorCodigo(arreglo.Codigo) != null)
            {
                throw new InvalidOperationException($"Ya existe un arreglo registrado con el código '{arreglo.Codigo}'.");
            }
            listaArreglos.Add(arreglo);
        }

        public ArregloFloral? BuscarPorCodigo(string codigo)
        {
            return listaArreglos.FirstOrDefault(a =>
                a.Codigo.Equals(codigo.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public bool EliminarPorCodigo(string codigo)
        {
            ArregloFloral? encontrado = BuscarPorCodigo(codigo);
            if (encontrado != null)
            {
                listaArreglos.Remove(encontrado);
                return true;
            }
            return false;
        }

        public List<ArregloFloral> ObtenerTodos()
        {
            return new List<ArregloFloral>(listaArreglos);
        }

        public double CalcularValorTotalCatalogo()
        {
            return listaArreglos.Sum(a => a.CalcularValorTotal());
        }

        public List<ArregloFloral> ObtenerStockBajo()
        {
            return listaArreglos.Where(a => a.EsStockBajo()).ToList();
        }
    }
}
