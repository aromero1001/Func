using System;

// DTO inmutable (Heap)
public record Factura(string Concepto, decimal Monto);

public class ProcesadorContable
{
    public static void Ejecutar()
    {
        // 1. Declaración de la instancia del delegado Func
        // Recibe una 'Factura' y devuelve un 'decimal'
        // Usamos 'static' para evitar que el GC rastree capturas innecesarias
        Func<Factura, decimal> calcularIVA = static f => f.Monto * 0.16m;

        // 2. Nueva sintaxis de C# 12/13/14 para colecciones (Optimización de Heap)
        Factura[] facturas = [
            new("Laptop", 1000m),
            new("Teclado", 50m),
            new("Mouse", 25m)
        ];

        // 3. Pasamos la función 'calcularIVA' como parámetro a otra función
        ImprimirTotales(facturas, calcularIVA);
    }

    // Función de Orden Superior: recibe el delegado Func
    public static void ImprimirTotales(Factura[] facturas, Func<Factura, decimal> calculador)
    {
        foreach (var f in facturas)
        {
            // Invocamos el delegado
            decimal impuesto = calculador(f);
            Console.WriteLine($"{f.Concepto}: Total con IVA = {f.Monto + impuesto}");
        }
    }
}