using System;

class Program
{
    static void Main(string[] args)
    {
        Operators operators = new Operators();
        OddOrEvenUsingTernaryOperator oddEvenChecker = new OddOrEvenUsingTernaryOperator();


        Console.WriteLine("Arithmetic Operations");
        operators.Add(15, 7);
        operators.Subtract(20, 8);
        operators.Multiply(5, 6);
        operators.Divide(20, 4);
        operators.Divide(10, 0); 
        
        Console.WriteLine("\nOdd/Even Check");
        oddEvenChecker.CheckOddOrEven(10);
        oddEvenChecker.CheckOddOrEven(15);
        oddEvenChecker.CheckOddOrEven(0);
        oddEvenChecker.CheckOddOrEven(-3);
        
        Console.WriteLine("\nUser Input Example");
        Console.Write("Enter first number for addition: ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        
        Console.Write("Enter second number for addition: ");
        int num2 = Convert.ToInt32(Console.ReadLine());
        
        operators.Add(num1, num2);
        
        Console.Write("Enter a number to check odd/even: ");
        int checkNumber = Convert.ToInt32(Console.ReadLine());
        oddEvenChecker.CheckOddOrEven(checkNumber);
    }
}