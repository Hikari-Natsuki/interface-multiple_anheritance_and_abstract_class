using EjemploClaseAbstracta1.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EjemploClaseAbstracta1.HerenciaMultiple;
using static System.Console;

namespace EjemploClaseAbstracta1
{
    internal class Program
    {
        // static Producto producto1 = new Producto(); -> No se puede crear una instancia de la clase abstracta
        static Producto producto1 = new ProductoNacional("Zapato", 500000);
        static Producto producto2 = new ProductoImportado("Reloj", 120000);

        static ProductoH producto3 = new ProductoImportado1("Play Station 6 Pro Max", 9000000);
        static ProductoH producto4 = new ProductoNacional1("PCsardo", 10000000);
        // Metodo para probar la abstraccion
        private static void ClaseAbstracta()
        {
            // Constante IVA
            double iva = 19;

            // Producto nacional ----------------------------------------------------

            // Ingresar la cantidad
            WriteLine("Ingrese la cantidad a llevar del producto nacional: ");
            int cantidad = int.Parse(ReadLine());

            // Mostrar la información del producto
            WriteLine("INFORMACIÓN DEL PRODUCTO NACIONAL: ");
            producto1.MostrarInfo();

            // Calcular el subtotal
            double venta1 = producto1.CalcularVenta(cantidad);
            WriteLine($"Valor de la venta: {producto1.CalcularVenta(cantidad)}");
            
            // Calcular el iva del producto
            double iva1 = producto1.CalcularIva(venta1, iva);

            // Mostrar el valor del IVA
            WriteLine($"Valor del IVA: {iva1}");

            // Mostrar el total a pagar
            WriteLine($"Total a pagar: {iva1 + venta1}");

            // Producto importado ----------------------------------------------------
            // Ingresar la cantidad
            WriteLine("Ingrese la cantidad a llevar del producto nacional: ");
            int cantidad2 = int.Parse(ReadLine());

            // Mostrar la información del producto
            WriteLine("INFORMACIÓN DEL PRODUCTO IMPORTADO: ");
            producto2.MostrarInfo();

            // Calcular el subtotal
            double venta2 = producto2.CalcularVenta(cantidad2);
            WriteLine($"Valor de la venta: {producto2.CalcularVenta(cantidad2)}");

            // Calcular el iva del producto
            double iva2 = producto2.CalcularIva(venta1, iva);

            // Mostrar el valor del IVA
            WriteLine($"Valor del IVA: {iva2}");

            // Mostrar el total a pagar
            WriteLine($"Total a pagar: {iva2 + venta2}");
        }
        private static void HerenciaMultiple()
        {
            // Constante IVA
            double ivaH = 19;

            // Producto nacional ----------------------------------------------------

            // Ingresar la cantidad
            WriteLine("Ingrese la cantidad a llevar del producto nacional: ");
            int cantidadH = int.Parse(ReadLine());

            // Mostrar la información del producto
            WriteLine("INFORMACIÓN DEL PRODUCTO NACIONAL: ");
            producto3.MostrarInfo();

            // Calcular el subtotal
            double venta1H = producto1.CalcularVenta(cantidadH);
            WriteLine($"Valor de la venta: {producto3.CalcularVenta(cantidadH)}");

            // Calcular el iva del producto
            double iva1H = producto3.CalcularIva(venta1H, ivaH);

            // Mostrar el valor del IVA
            WriteLine($"Valor del IVA: {iva1H}");

            // Mostrar el total a pagar
            WriteLine($"Total a pagar: {iva1H + venta1H}");

            // Producto importado ----------------------------------------------------
            // Ingresar la cantidad
            WriteLine("Ingrese la cantidad a llevar del producto nacional: ");
            int cantidad2H = int.Parse(ReadLine());

            // Mostrar la información del producto
            WriteLine("INFORMACIÓN DEL PRODUCTO IMPORTADO: ");
            producto2.MostrarInfo();

            // Calcular el subtotal
            double venta2H = producto4.CalcularVenta(cantidad2H);
            WriteLine($"Valor de la venta: {producto4.CalcularVenta(cantidad2H)}");

            // Calcular el iva del producto
            double iva2 = producto2.CalcularIva(venta2H, ivaH);

            // Mostrar el valor del IVA
            WriteLine($"Valor del IVA: {iva2}");

            // Mostrar el total a pagar
            WriteLine($"Total a pagar: {iva2 + venta2H}");
        }
        static void Main(string[] args)
        {
            ClaseAbstracta();
            ReadKey();
        }
    }
}
