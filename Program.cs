namespace iskola_asztalialkalmazasok;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("7. feladat \n");

        string keret = "*****************";
        
        Console.WriteLine(keret);
        Console.WriteLine("* Fébert András *");
        Console.WriteLine(keret);

        Console.WriteLine("\n 8. feladat \n");

        int a = 5;
        int b = 10;

        Console.WriteLine($"a = {a},  b = {b * 2}");

        a = a * 2;
        b = b * 2;
        
        Console.WriteLine($"a = {a},  b = {b}");

        a++;
        b--;

        Console.WriteLine($"a = {a},  b = {b}");
        
        a = 9;

        int osszeg = a + b;

        Console.WriteLine(osszeg);

        Console.WriteLine("\n 9. feladat \n");

        int aa = 1;
        int bb = 7;
        int cc = -3;

        Console.WriteLine($"({aa} - {bb} )/ {cc} = {(aa - bb) / cc}");

        Console.WriteLine($"({aa} + {bb}) * (2 * {aa} - {cc}) = {(aa + bb) * (2 * aa - cc)}");

        Console.WriteLine($"(3 * {aa} - 3 * {bb}) / 3 * {cc} = {(3 * aa - 3 * bb) / 3 * cc}");

        Console.WriteLine($" 2 * {aa} * {cc} + 4 * {bb} = {2 * aa * bb + 4 * bb}");

        Console.WriteLine("\n 10. feladat \n");

        int x = 10;
        int y = 3;

        Console.WriteLine("x  =\t 10");
        Console.WriteLine("y  =\t 3");
        Console.WriteLine("------------");
        Console.WriteLine($"x+y=\t {x + y}");
        Console.WriteLine($"x-y=\t {x - y}");
        Console.WriteLine($"x*y=\t {x * y}");
        Console.WriteLine($"x/y=\t {x / y}");
        Console.WriteLine($"(double)x/y={(double)x / y}");
        Console.WriteLine($"x%y=\t {x % y}");
        Console.WriteLine($"x**2 {Math.Pow(x, 2)}");
        Console.WriteLine($"x**3 {Math.Pow(x, 3)}");
    }
}

