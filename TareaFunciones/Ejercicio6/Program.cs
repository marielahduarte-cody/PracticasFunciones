// Validar edades utilizando funciones.
using System;

int edad = 0;

try
{
    Console.Write("Ingrese la edad: ");
    edad = int.Parse(Console.ReadLine()!);
}
catch (FormatException)
{
    Console.WriteLine("Por favor, ingrese un número válido para la edad.");
    return;
}

ValidarEdad(edad);

void ValidarEdad(int edadIngresada)
{
    if (edadIngresada >= 18)
    {
        Console.WriteLine("Eres mayor de edad.");
    }
    else
    {
        Console.WriteLine("Eres menor de edad."); 
    }
}