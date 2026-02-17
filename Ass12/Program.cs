Console.Write("Enter the value for X: ");
int x = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the value for Y: ");
int y = Convert.ToInt32(Console.ReadLine());


int c = x^2 + y^2;

if(c <= 25)
{
          Console.WriteLine("The point is within a circle. ");
}
else
{
       Console.WriteLine("The point isnt within a circle. ");   
}
