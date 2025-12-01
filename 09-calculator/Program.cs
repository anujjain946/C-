Console.Write("Enter first number: ");
double a = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter second number: ");
double b = Convert.ToDouble(Console.ReadLine());

Console.Write("Choose (+ - * /): ");
char op = Console.ReadLine()[0];

double result = 0;

switch (op)
{
    case '+': result = a + b; break;
    case '-': result = a - b; break;
    case '*': result = a * b; break;
    case '/': result = a / b; break;
    default: Console.WriteLine("Invalid Operator"); return;
}

Console.WriteLine("Result = " + result);

