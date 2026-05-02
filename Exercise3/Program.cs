//1.Write a C# Sharp program that takes two numbers as input and performs an operation (+,-,*,x,/) on them and displays the result of that operation.
Console.Write("Input first number: ");
int n1 = int.Parse(Console.ReadLine());
Console.Write("Input operation (+, -, *, /): ");
char op = Console.ReadLine()[0];
Console.Write("Input second number: ");
int n2 = int.Parse(Console.ReadLine());

switch (op)
{
    case '+':
        Console.WriteLine("{0} + {1} = {2}", n1, n2, n1 + n2);
        break;
    case '-':
        Console.WriteLine("{0} - {1} = {2}", n1, n2, n1 - n2);
        break;
    case '*':
    case 'x':
        Console.WriteLine("{0} * {1} = {2}", n1, n2, n1 * n2);
        break;
    case '/':
        Console.WriteLine("{0} / {1} = {2}", n1, n2, (double)n1 / n2);
        break;
    default:
        Console.WriteLine("Phép tính không hợp lệ!");
        break;
}
//2.Write a C# Sharp program to display certain values of the function x = y2 + 2y + 1 (using integer numbers for y, ranging from -5 to +5).
Console.WriteLine("y\t x = y^2 + 2y + 1");
Console.WriteLine("-----------------------");
for (int y = -5; y <= 5; y++)
{
    int x = y * y + 2 * y + 1;
    Console.WriteLine("{0}\t {1}", y, x);
}
//3.Write a C# Sharp program that takes distance and time (hours, minutes, seconds) as input and displays speed in kilometers per hour (km/h) and miles per hour (miles/h).
Console.Write("Nhap khoang cach (meters): ");
float kcach = float.Parse(Console.ReadLine());
Console.Write("nhap thoi gian (hours): ");
float h = float.Parse(Console.ReadLine());
Console.Write("nhap thoi gian (minutes): ");
float m = float.Parse(Console.ReadLine());
Console.Write("nhap thoi gian (seconds): ");
float s = float.Parse(Console.ReadLine());

float tongtgian = h + (m / 60.0f) + (s / 3600.0f);
float kph = (kcach / 1000.0f) / tongtgian;
float mph = kph / 1.609f;

Console.WriteLine("toc do km/h: {0}", kph);
Console.WriteLine("toc do miles/h: {0}", mph);
//4.Write a C# Sharp program that takes the radius of a sphere as input and calculates and displays the surface and volume of the sphere.  V = 4/3*π*r3 
Console.Write("Input radius: ");
double r = double.Parse(Console.ReadLine());
double pi = Math.PI;

double surface = 4 * pi * r * r;
double volume = (4.0 / 3.0) * pi * Math.Pow(r, 3);

Console.WriteLine("Surface: {0}", surface);
Console.WriteLine("Volume: {0}", volume);
//5.Write a C# Sharp program that takes a character as input and checks if it is a vowel, a digit, or any other symbol.
Console.Write("Input a character: ");
char c = char.ToLower(Console.ReadLine()[0]);

if (c >= '0' && c <= '9')
{
    Console.WriteLine("It is a digit.");
}
else if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
{
    Console.WriteLine("It is a vowel.");
}
else
{
    Console.WriteLine("It is another symbol.");
}
