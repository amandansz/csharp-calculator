Calculator calculator = new Calculator();

Console.WriteLine("Bem vindo à calculadora!");
Console.WriteLine("1. Adição (+)");
Console.WriteLine("2. Subtração (-)");
Console.WriteLine("3. Multiplicação (*)");
Console.WriteLine("4. Divisão (/)");

Console.Write("Escolha a operação desejada: ");
string operation = Console.ReadLine()!;

Console.Write("Digite o primeiro número: ");
double num1 = double.Parse(Console.ReadLine()!);

Console.Write("Digite o segundo número: ");
double num2 = double.Parse(Console.ReadLine()!);

switch (operation)
{
    case "-":
        double result = calculator.Subtract(num1, num2);
        Console.WriteLine($"Resultado = {result}");
        break;

    case "+":
        double result2 = calculator.Add(num1, num2);
        Console.WriteLine($"Resultado = {result2}");
        break;

    case "*":
        double result3 = calculator.Multiply(num1, num2);
        Console.WriteLine($"Resultado = {result3}");
        break;

    case "/":
        double result4 = calculator.Divide(num1, num2);
        Console.WriteLine($"Resultado = {result4}");
        break;

    default:
        Console.WriteLine("Operação inválida, tente novamente.");
        break;
}


