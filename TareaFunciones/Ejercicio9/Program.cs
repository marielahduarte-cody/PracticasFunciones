// Crear un sistema modular para calcular promedio estudiantil.
using System;

Console.WriteLine("*** Calculadora de Promedio Estudiantil ***");

double notaMatematicas = ObtenerNota("Matemáticas");
double notaCiencias = ObtenerNota("Ciencias");
double notaHistoria = ObtenerNota("Historia");

double promedioFinal = CalcularPromedio(notaMatematicas, notaCiencias, notaHistoria);

string estadoDeAprobacion = EvaluarPromedio(promedioFinal);

MostrarResultados(promedioFinal, estadoDeAprobacion);

double ObtenerNota(string materia)
{
    Console.Write($"Ingrese la nota de {materia}: ");
    return double.Parse(Console.ReadLine()!);
}

double CalcularPromedio(double n1, double n2, double n3)
{
    double suma = n1 + n2 + n3;
    return suma / 3;
}

string EvaluarPromedio(double promedio)
{
    if (promedio >= 70)
    {
        return "Aprobado";
    }
    else
    {
        return "Reprobado";
    }
}

void MostrarResultados(double promedio, string estado)
{
    Console.WriteLine("\nReporte de Calificaciones");
    Console.WriteLine($"Promedio Final: {promedio:N2}"); 
    Console.WriteLine($"Estado: {estado}");
}