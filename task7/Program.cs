using task7;





task7.Math math1 = new task7.Math();

//Console.WriteLine($"PI = {task7.math1.PI} and E = {math1.E}");

double d = -14.5;
Console.WriteLine($"{d} Abs {math1.Abs(d)}");

float f = -25;
Console.WriteLine($"{f} Abs {math1.Abs(f)}");

int i = -10;
Console.WriteLine($"{i} Abs {math1.Abs(i)}");

double x = 1.5;
double y = 2;
Console.WriteLine($"power of {x} by {y} is equal to {math1.Pow(x,y)}");

int s = 9801;
Console.WriteLine($"{s} -> {math1.Sqrt(s)}");
int max1 = 33;
int max2 = -10;
Console.WriteLine(math1.Max(max1,max2));

int min1 = -22;
int min2 = 55;
Console.WriteLine(math1.Min(min1,min2));