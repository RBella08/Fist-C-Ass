Console.Write("Enter Length: ");
double length = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter Breadth: ");
double breadth = Convert.ToDouble(Console.ReadLine());

double area =  length * breadth;
double  ab = length +  breadth;
double perimeter = 2 *(ab); 

Console.WriteLine($"The Area of the rectangle {area} \nThe perimeter of the rectangle is {perimeter}");