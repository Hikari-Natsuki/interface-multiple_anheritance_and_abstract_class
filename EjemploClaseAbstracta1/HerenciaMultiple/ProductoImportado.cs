using EjemploClaseAbstracta1.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace EjemploClaseAbstracta1.HerenciaMultiple
{
    public class ProductoImportado1 : ProductoH, IDescuento
    {
        public ProductoImportado1(string nombre, double precioUnitario) 
            : base(nombre, precioUnitario)
        {
        }

        // Sobreescribir el metodo del padre. Darle cuerpo al metodo abstracto de la clase base (Padre) 
        public override double CalcularIva(double totalVenta, double iva)
        {
            double porcentaje = iva / 100;
            return totalVenta * porcentaje;
        }

        public double AplicarDescuento(double total, double dcto)
        {
            return total * (dcto / 100);
        }
    }
}
