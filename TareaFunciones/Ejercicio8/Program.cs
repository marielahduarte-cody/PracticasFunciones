// Convertir cadenas a mayúsculas y minúsculas utilizando funciones.
using System;

Console.Write("Ingrese un texto: ");

string textoOriginal = Console.ReadLine()!; 

string textoEnMayusculas = ConvertirAMayusculas(textoOriginal);
string textoEnMinusculas = ConvertirAMinusculas(textoOriginal);


Console.WriteLine("\n********** RESULTADOS :) **********");
Console.WriteLine($"Texto original: {textoOriginal}");
Console.WriteLine($"En mayúsculas: {textoEnMayusculas}");
Console.WriteLine($"En minúsculas: {textoEnMinusculas}");


//Definición de funciones

string ConvertirAMayusculas(string texto)
{
    return texto.ToUpper();
}

string ConvertirAMinusculas(string texto)
{
    return texto.ToLower();
}