Console.WriteLine("========================================");
Console.WriteLine("============Calculadora en C#===========");
Console.WriteLine("========================================");

Console.WriteLine("Ingresa el primer numero:");
double num1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Ingresa el segundo numero:");
double num2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("seleciona una operacion matematica:");
Console.WriteLine("1. Suma");
Console.WriteLine("2. Resta");
Console.WriteLine("3. division");
Console.WriteLine("4. multiplicacion");
Console.WriteLine("5. Residuo");

Console.WriteLine("Seleccione una operacion:");
int opcion = Convert.ToInt32(Console.ReadLine());

double resultado = 0;

    switch (opcion)
    {
    case 1:
    resultado = num1 + num2;
    Console.WriteLine($"Resultado: {resultado}");
    break;

    case 2:
    resultado = num1 - num2;
    Console.WriteLine($"Resultado: {resultado}");
    break;

    case 3:
        if (num2 != 0)
        {
        resultado = num1 / num2;
        Console.WriteLine($"Resultado: {resultado}");
        }
            else
            {
            Console.WriteLine("Error: No se puede dividir entre cero.");
            }
            break;

    case 4:
    resultado = num1 * num2;
    Console.WriteLine($"Resultado: {resultado}");
    break;

    case 5:
    resultado = num1 % num2;
    Console.WriteLine($"Resultado: {resultado}");
    break;

    default:
    Console.WriteLine("Opcion invalida. Por favor seleccione otra operacion.");
    break;
}
Console.WriteLine();

Console.WriteLine("Preciona Enter para finalizar el programa...");

Console.ReadLine();