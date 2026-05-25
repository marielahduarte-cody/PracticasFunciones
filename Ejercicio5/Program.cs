// Crear funciones para suma, resta, multiplicación y división.

int opcion;
double numero = 0;
double numero2 = 0;

Console.Clear();
Console.WriteLine("=============Menu==========");
Console.WriteLine("Opcion 1: Suma");
Console.WriteLine("Opcion 2: Resta");
Console.WriteLine("Opcion 3: Multiplicacion");
Console.WriteLine("Opcion 4: Division");
Console.WriteLine("Opcion 0: Salir");

opcion = Convert.ToInt32(Console.ReadLine()!);

Console.WriteLine("Ingrese un numero: ");
numero = Convert.ToDouble(Console.ReadLine()!);

Console.WriteLine("Ingrese otro numero: ");
numero2 = Convert.ToDouble(Console.ReadLine()!);

switch (opcion)
{
    case 1:
        {
            Console.WriteLine($"El resultado de la suma es : {numero + numero2}");
            break;
        }  
    case 2: 
        {
            Console.WriteLine($"El resultado de la resta es : {numero - numero2}");
            break;
        }
    case 3: 
        {
            Console.WriteLine($"El resultado de la multiplicacion es : {numero * numero2}");
            break;
        }
    case 4: 
        {
            Console.WriteLine($"El resultado de la division es : {numero / numero2}");
            break;
        }
    case 0: 
        {
            Console.WriteLine("Saliendo del programa...");
            break;
        }
    default: 
        {
            Console.WriteLine("Opcion no valida");
            break;
        }
}


