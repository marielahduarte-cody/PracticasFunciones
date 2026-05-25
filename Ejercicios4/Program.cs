//Modularizar un programa de cálculo de salario.

int horas;
double salario;

double CalcularSalario(int horas, double salario)
{
    return horas * salario;
}

Console.Clear();
Console.WriteLine("Ingrese las horas trabajadas: ");
horas = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Ingrese el salario por hora: ");
salario = Convert.ToDouble(Console.ReadLine()!);

double salarioTotal = CalcularSalario(horas, salario);
Console.WriteLine("El salario total es: " + salarioTotal);
