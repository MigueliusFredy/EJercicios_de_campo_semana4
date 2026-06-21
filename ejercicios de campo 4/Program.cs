using System;
using System.Transactions;
class Program
{
    // Función principal del programa
    static void Main(string[] args)
    {
        // Solicitar al usuario que ingrese la temperatura en grados Celsius
        int temperaturaCelsius;
        Console.WriteLine("Ingrese la temperatura en grados Celsius:");
        // Validar que la entrada sea un número entero válido
        if (!int.TryParse(Console.ReadLine(), out temperaturaCelsius))
        {
            Console.WriteLine("Dato invalido , por favor ingrese un valor numerico");
        }
        // Llamar a la función para convertir de Celsius a Fahrenheit
        int temperaturaFahrenheit = convertirdeCelsiusAFahrenheit(temperaturaCelsius);
        Console.WriteLine($"La temperatura en grados Fahrenheit es: {temperaturaFahrenheit}°");
        Console.ReadKey();
    }
    // Función para convertir de Celsius a Fahrenheit
    static int convertirdeCelsiusAFahrenheit(int celsius)
    {
        // Fórmula de conversión: (Celsius * 9/5) + 32
        int fahrenheit = (celsius * 9 / 5) + 32;
        return fahrenheit;
    }
}
