//Crear una función que determine si un número es par.

int numero;

Console.Clear();
Console.WriteLine("Ingrese un numero");
numero = Convert.ToInt32(Console.ReadLine()!);

if (numero % 2 == 0)
{
    Console.WriteLine("El numero es par");
}
else
{
    Console.WriteLine("El numero es impar");
}