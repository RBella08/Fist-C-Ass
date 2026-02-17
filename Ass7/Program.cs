Console.Write("Enter Number: ");
// string firsNumber = Console.ReadLine()!;
int firstNumber = Convert.ToInt32(Console.ReadLine());

if (firstNumber % 2 == 1)
{
          Console.WriteLine("Number is an odd number");
}
else if(firstNumber % 2 == 0)
{
          Console.WriteLine("Number is an Even Number");
}