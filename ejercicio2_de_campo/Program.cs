using System;
class Program
{ 
    static void Main(string[] args)
    {
        // Variables para almacenar la distancia, tarifa por distancia y si es de noche
        Console.WriteLine("====Sistema de taxi====");
        Console.WriteLine("Ingrese la distancia del viaje en km:");
        // Validar que la entrada sea un número válido
        if (!double.TryParse(Console.ReadLine(), out double distancia))
        {
            Console.WriteLine("Entrada no válida para la distancia.");
            return;
        }
        Console.WriteLine("Ingrese la tarifa por distancia:");
        if(!double.TryParse(Console.ReadLine(), out double tarifapordistancia))
        {
            Console.WriteLine("Entrada no válida para la tarifa por distancia.");
            return;
        }
        Console.WriteLine("El viaje es de noche? (si/no): ");
        string turno = Console.ReadLine();
        // Validar que la entrada sea "si" o "no"
        bool esdenoche = turnonoche(turno);
        // Calcular el costo base y el costo total
        double costobase = calcularCostobase(distancia, tarifapordistancia);
        double total = aplicarrecargo(costobase, esdenoche);
        //llamar a la función para mostrar el resultado
        mostrarresultado(costobase, total);
    }
    //crear función para calcular el costo base del viaje
    static double calcularCostobase(double costo, double tarifapordistancia)
    {
        costo= costo * tarifapordistancia;
        return costo;
    }
    //crear función para aplicar el recargo del 20% si el viaje es de noche
    static double aplicarrecargo(double costobase, bool esdenoche)
    {
        double total;
        // Si el viaje es de noche, se aplica un recargo del 20% al costo base
        if (esdenoche)
        {
            total = costobase + (costobase*0.20);
        }
        else
        {
            total= costobase;
        }
        return total;
    }
    //crear función para mostrar el resultado del costo base y el costo total del viaje
    static void mostrarresultado(double costobase, double total)
    {
        Console.WriteLine("##detalles del viaje##");
        Console.WriteLine($"El costo base del viaje es: {costobase}");
        Console.WriteLine($"El costo total del viaje es: {total}");
    }
    //crear función para convertir la respuesta del usuario
    //sobre si el viaje es de noche a un valor booleano
    static bool turnonoche(String turno)
    {
        turno = turno.ToLower();
        if (turno == "si")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}