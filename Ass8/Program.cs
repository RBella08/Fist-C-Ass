Console.Write("Enter Number: ");
int number = Convert.ToInt32(Console.ReadLine());

if (number % 5 == 0 && number % 7 == 0)
{
          Console.WriteLine(true);
}
else
{
          Console.WriteLine(false);
}