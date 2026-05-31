using System;

class VentasDiarias
{
    static void Main()
    {
        double[] ventas = new double[7];
        double total = 0;
        double maxVenta = 0;
        int diaMax = 0;

        for (int i = 0; i < ventas.Length; i++)
        {
            Console.Write($"Ingrese la venta del día {i + 1}: ");
            ventas[i] = Convert.ToDouble(Console.ReadLine());

            total += ventas[i];

            if (i == 0 || ventas[i] > maxVenta)
            {
                maxVenta = ventas[i];
                diaMax = i + 1;
            }
        }

        double promedio = total / ventas.Length;

        Console.WriteLine("\nRESULTADOS");
        Console.WriteLine($"Total vendido en la semana: {total}");
        Console.WriteLine($"Promedio diario: {promedio}");
        Console.WriteLine($"Día con la venta máxima: Día {diaMax}");
        Console.WriteLine($"Venta máxima: {maxVenta}");
    }
}