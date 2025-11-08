using System;

class Program
{
    static void Main()
    {
        double a, b, c, d, x, y, z, r;

        Console.Write("Введіть a: ");
        a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введіть b: ");
        b = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введіть c: ");
        c = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введіть d: ");
        d = Convert.ToDouble(Console.ReadLine());

        x = (a+2*b-c+d)/(c*d)+(a+b)/(c-d)-(a*a)/(b*b);
        y = (5 * (a + b) * (c - d)) / (0.5 * c) + (d * d * (a * a - b * b)) / (b - a);
        z = (Math.Pow(x * x - 2 * x, 3) - 4 * (Math.Pow(x, 4) + 1)) * (1 - b) / (5 * a + 3 * b);
        r = ((0.5 * a + 0.75 * b - 7.0 / 5.0) / (3 * c + 1)) + (1.0 / (a - c));

        Console.WriteLine("\nРезультат обчислень:");
        Console.WriteLine($"x = {a}, y = {y}, z = {z}, r = {r}");
    }
}
