public class OddOrEvenUsingTernaryOperator
{
    public void CheckOddOrEven(int number)
    {
        string result = (number % 2 == 0) ? "Even" : "Odd";
        Console.WriteLine($"{number} is {result}");
    }
}