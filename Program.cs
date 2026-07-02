Calculator calculator = new Calculator();

Console.WriteLine("Bem vindo à calculadora!");
Console.WriteLine("1. Adição (+)");
Console.WriteLine("2. Subtração (-)");
Console.WriteLine("3. Multiplicação (*)");
Console.WriteLine("4. Divisão (/)");

Console.Write("Escolha a operação desejada: ");
string operation = Console.ReadLine()!;
double GetNumber()
{
    Console.Write("Digite o número: ");
    return double.Parse(Console.ReadLine()!);

}
double num1 = GetNumber();
double num2 = GetNumber();


switch (operation)
{
    case "1":
        double result2 = calculator.Add(num1, num2);
        Console.WriteLine($"Resultado = {result2}");
        break;

    case "2":
        double result = calculator.Subtract(num1, num2);
        Console.WriteLine($"Resultado = {result}");
        break;
        
    case "3":
        double result3 = calculator.Multiply(num1, num2);
        Console.WriteLine($"Resultado = {result3}");
        break;

    case "4":
        double result4 = calculator.Divide(num1, num2);
        Console.WriteLine($"Resultado = {result4}");
        break;

    default:
        Console.WriteLine("Operação inválida, tente novamente.");
        break;
}


