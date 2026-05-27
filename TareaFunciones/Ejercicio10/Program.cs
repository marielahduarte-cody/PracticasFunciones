// Validar entradas numéricas usando TryParse.
using System;

Console.WriteLine("--- Validador de Números Seguros ---");

int edadValida = PedirNumeroEntero("Por favor, ingrese su edad: ");
Console.WriteLine($"\nLa edad es válida: {edadValida}");

int PedirNumeroEntero(string mensaje)
{
    int numero = 0;
    bool esValido = false;

    while (esValido == false)
    {
        Console.Write(mensaje);
        string entrada = Console.ReadLine()!;

        esValido = int.TryParse(entrada, out numero);

        if (esValido == false)
        {
            Console.WriteLine("ERROR: PARÁMETROS NO VÁLIDOS\n");
        }
    }
    return numero;
}