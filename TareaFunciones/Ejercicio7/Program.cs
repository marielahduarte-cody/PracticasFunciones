//Utilizar Math.Pow para calcular potencias con funciones

using System;

try
{
    Console.Write("Ingrese el número base: ");
    double numeroBase = double.Parse(Console.ReadLine()!);

    Console.Write("Ingrese el exponente: ");
    double exponente = double.Parse(Console.ReadLine()!);

    double resultadoFinal = CalcularPotencia(numeroBase, exponente);

    Console.WriteLine($"El resultado de {numeroBase} elevado a la potencia de {exponente} es: {resultadoFinal}");
}
catch (FormatException)
{
    Console.WriteLine("Por favor, ingrese únicamente números válidos.");
}

double CalcularPotencia(double baseNum, double exp)
{
    double resultado = Math.Pow(baseNum, exp);
    return resultado;
}