using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace EjemploClaseAbstracta1.HerenciaMultiple
{
    // No se puede instanciar, ya que sirve de molde para los hijos
    public abstract class ProductoH
    {
        // Atributos
        public string nombre { get; set; }
        public double precioUnitario { get; set; }

        // Constructor
        protected ProductoH(string nombre, double precioUnitario)
        {
            this.nombre = nombre;
            this.precioUnitario = precioUnitario;
        }

        // Metodo concreto para calcular la venta
        public double CalcularVenta(int cantidad)
        {
            return this.precioUnitario * cantidad;
        }

        // Metodo abstracto para calcular el IVA
        public abstract double CalcularIva(double totalVenta, double iva);

        // Mostrar info
        public void MostrarInfo()
        {
            WriteLine($"Nombre: {this.nombre} \nPrecio: {this.precioUnitario}");
        }
    }
}
