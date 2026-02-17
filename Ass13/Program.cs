Console.Write("Enter a 4 digit Number: ");
int number = Convert.ToInt32(Console.ReadLine());

int a = number % 10;
// Console.WriteLine(a);
int b = (number / 10) % 10;
// Console.WriteLine(b);
int c = (number / 100) % 10;
// Console.WriteLine(c);
int d = (number / 1000) % 10;
// Console.WriteLine(d);

int sum = a + b + c+ d;
Console.WriteLine(sum);
Console.WriteLine($"{d}{c}{b}{a}");
Console.WriteLine($"{d}{a}{b}{c}");