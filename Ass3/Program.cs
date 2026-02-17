Console.Write("A: ");
double a = 0.1 + 0.2;
double b = 0.4;

double sub = a-b;
double comp = 0.000001;

if(sub <= comp)
{
          Console.WriteLine("A == B");
}
else if (sub > comp)
{
          Console.WriteLine("B is greater than A");
}
else
{
          Console.WriteLine("A is less than B");
}
