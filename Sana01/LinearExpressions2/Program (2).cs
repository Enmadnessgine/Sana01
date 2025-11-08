using System;

class Program
{
    static void Main()
    {
        double m, n, z1, z2, y, a, b, x;

        Console.Write("Введіть m: ");
        m = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введіть n: ");
        n = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введіть a: ");
        a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введіть b: ");
        b = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введіть x: ");
        x = Convert.ToDouble(Console.ReadLine());

        z1 = ((m - 1) * Math.Sqrt(m) - (n - 1) * Math.Sqrt(n)) / (Math.Sqrt(m * m * m * n) + n * m + m * m - m);
        z2 = (Math.Sqrt(m) - Math.Sqrt(n)) / m;
        y = 2.4 * Math.Abs((x * x + b) / a) + (a - b) * Math.Pow(Math.Sin(a - b), 2) + Math.Pow(10, -2) * (x - b);

        Console.WriteLine("\nРезультат обчислень:");
        Console.WriteLine($"x = {z1}, y = {z2}, z = {y}");
    }
}
