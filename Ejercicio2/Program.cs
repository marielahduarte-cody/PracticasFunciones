//Elaborar un procedimiento que muestre un menú.

Console.Clear();
Console.BackgroundColor = ConsoleColor.Magenta;
Console.ForegroundColor = ConsoleColor.White;
int opcion;
do
{
    Console.WriteLine("===========Menu============");
    
    Console.WriteLine("Opcion 1: Hola");
    Console.WriteLine("Opcion 2: Hello");
    Console.WriteLine("OPcion 3: Bonjour");
    Console.WriteLine("Opcion 4: Ciao");
    Console.WriteLine("Opcion 0: Salir");
    Console.Write("Seleccione una opcion: ");
    opcion = int.Parse(Console.ReadLine()!);

}
while (opcion != 0);
Console.ResetColor();