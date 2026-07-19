class Program
{
    static void Main(String[] args)
    {
        Console.WriteLine("Enter First Number: ");
        String num1 = Console.ReadLine();

        Console.WriteLine("Enter Second Number: ");
        String num2 = Console.ReadLine();

        try
        {
            Console.WriteLine($"Division is: {(int)num1 / (int)num2}");
        } catch(FormatException e)
        {
            Console.WriteLine("One or both of these numbers are not integers");
        }
        catch(DivideByZeroException e)
        {
            Console.WriteLine("Divide by zero exception!!!!");
        }
        catch(Exception e)
        {
            Console.WriteLine("Unexpected error!!!!");
        }
    }
}