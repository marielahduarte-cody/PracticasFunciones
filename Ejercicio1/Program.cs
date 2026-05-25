//Crear una función que calcule el área de un triángulo.

int area(int basetriangulo, int altura)
{
    return (basetriangulo * altura) /2;
}

Console.WriteLine("Ingrese la base del triangulo: ");
int basetriangulo = int.Parse(Console.ReadLine()!);

Console.WriteLine("Ingrese la altura del triangulo: ");
int altura = int.Parse(Console.ReadLine()!);

Console.WriteLine($"El area del triangulo es: {area(basetriangulo, altura)}");