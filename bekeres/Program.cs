namespace adat
{
	internal class Program
	{
		static void F01()
		{

			Console.Write("Hello, mi a neved? ");
			string nev = Console.ReadLine();

			Console.WriteLine($"Hello, {nev} \n Üdvözöllek a programban!");

			Console.Write("Hány éves vagy? ");

			int eletkor = Convert.ToInt32(Console.ReadLine());

			Console.WriteLine("A születési éved: " + (2025 - eletkor) + " ");
			Console.WriteLine();
			Console.Write("Mennyi az IQ-d? ");

			int iq = int.Parse(Console.ReadLine());

			if (iq > 120)
			{
				Console.WriteLine("IQ-bajnok");
			}
			else
			{
				Console.WriteLine("Butak");
			}

			Console.Write("Magasság: ");
			double magassag = Convert.ToDouble(Console.ReadLine());

			Console.Write("Lábméret: ");
			double labMeret = double.Parse(Console.ReadLine());

			Console.WriteLine($"maggaságod: {magassag}, lábméreted: {labMeret}");

		}

		static void F02()
		{
			int x = 10;
			int y = 3;

			Console.WriteLine($"x  =\t {x}");
			Console.WriteLine($"y  =\t {y}");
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

		static void F03()
		{
			/*	Console.Write("Kérem adjon meg egy valós számot: ");
				double valos = Convert.ToDouble(Console.ReadLine());
				Console.WriteLine($"A szám matematikailag kerekítve: {Math.Round(valos)}");
				Console.WriteLine($"A szám matematikailag kerekítve 2 tizedesjegyre: {Math.Round(valos, 2)}");
				Console.WriteLine($"A szám felső egész része:  {Math.Ceiling(valos)}");
				Console.WriteLine($"A szám alsó egész része:  {Math.Floor(valos)}");

				Console.WriteLine($"A szám négyzetgyöke: {Math.Sqrt(valos)}");
				Console.WriteLine($"A szám második hatványa: {Math.Pow(valos, 2)}");
				Console.WriteLine($"2 a tizedik hatványon: {Math.Pow(2, 10)}");

				Console.WriteLine($"A nagyobbik szám: {Math.Max(valos, 15)}");
				Console.WriteLine($"A kisebb szám: {Math.Min(valos, 15)}"); */

			Console.WriteLine("\n 1. feladat \n");

			Console.Write("x = ");
			int x = Convert.ToInt32(Console.ReadLine());
			Console.Write("y = ");
			int y = Convert.ToInt32(Console.ReadLine());

			Console.WriteLine($"Összegük: {x + y}");
			Console.WriteLine($"Hányadosuk: {x / y}");

			Console.WriteLine("\n 2. feladat \n");

			Console.Write("Kérem adjon meg egy pozitív egész számot: ");
			int szam2 = Convert.ToInt32(Console.ReadLine());

			Console.WriteLine(szam2 % 2);
			Console.WriteLine(szam2 % 3);

			Console.WriteLine("\n 3. feladat \n");

			Console.Write("Kérem adjon meg egy páros számot: ");
			int szam3 = Convert.ToInt32(Console.ReadLine());

			Console.WriteLine(szam3 / 2);

			Console.WriteLine("\n 4. feladat \n");

			Console.Write("Kérem adjon meg egy valós számot: ");
			double szam4 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine(szam4 / 3);

			Console.WriteLine("\n 5. feladat \n");

			Console.Write("Kérem adja meg a medence átmérőjét: ");
			int szam5_1 = Convert.ToInt32(Console.ReadLine());

			Console.Write("Kérem adja meg a medence mélységét: ");
			int szam5_2 = Convert.ToInt32(Console.ReadLine());

			Console.WriteLine($"A medencébe {Math.PI * (szam5_1 / 2) * szam5_2} m^3 víz fér");

			Console.WriteLine("\n 6. feladat \n");

			Console.Write("A = ");
			double A = Convert.ToInt32(Console.ReadLine());
			Console.Write("B = ");
			double B = Convert.ToInt32(Console.ReadLine());

			Console.WriteLine($"Ha {A}x + {B} = 0, akkor x = {-B / A}");

			Console.WriteLine("\n 7. feladat \n");

			Console.Write("Hány literes a tank? ");
			double szam7_1 = Convert.ToDouble(Console.ReadLine());
			Console.Write("Hány km-t ment? ");
			double szam7_2 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine("Az autó fogyasztása " + (szam7_1 / szam7_2));

			Console.WriteLine("\n 8. feladat \n");

			Console.Write("Mennyibe kerül egy kg krumpli? ");
			double szam8_1 = Convert.ToDouble(Console.ReadLine());

			Console.Write("Mennyi kg-ot szeretne vásárolni? ");
			double szam8_2 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine(szam8_1 * szam8_2 + "ft-ot kell vinnie magával.");

			Console.WriteLine("\n 9. feladat \n");

			Console.Write("Mennyi most a fizetése? ");
			double szam9_1 = Convert.ToDouble(Console.ReadLine());

			Console.Write("Hány %-os emelést kap?");
			double szam9_2 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine("Az új fizetése: " + (szam9_1 * (szam9_2 / 100) + 1));

			Console.Write("Mennyi pénzt tud félrerakni? ");
			double szam10_1 = Convert.ToDouble(Console.ReadLine());

			Console.Write("Mennyi az új laptop? ");
			double szam10_2 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine(Math.Ceiling(szam10_2 / szam10_1));


			Console.WriteLine("\n 11. feladat \n");

			Console.Write("Mennyi a kölcsön? ");
			double szam11_1 = Convert.ToDouble(Console.ReadLine());

			Console.Write("Futamidő (év): ");
			double szam11_2 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine(szam11_1 / (szam11_2 / 12));

			Console.WriteLine("\n 12. feladat \n");

			Console.Write("Milyen magas a szoba (cm)? ");
			double szam12_1 = Convert.ToDouble(Console.ReadLine());

			Console.Write("Milyen széles a szoba (cm)? ");
			double szam12_2 = Convert.ToDouble(Console.ReadLine());

			double szam12_3 = szam12_1 / 20;
			double szam12_4 = szam12_2 / 20;

			Console.WriteLine($"{(szam12_3 * szam12_4) * 1.1}db csempe kell");

			Console.WriteLine("\n 13. feladat \n");

			Console.Write("..");

			Console.WriteLine("\n 14. feladat \n");

			Console.WriteLine("Kérem adja meg először hogy mennyi 5, aztán 2, aztán 1 koronása van");

			double szam14_1 = Convert.ToDouble(Console.ReadLine());
			double szam14_2 = Convert.ToDouble(Console.ReadLine());
			double szam14_3 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine((szam14_1 * 5) + (szam14_2 * 2) + (szam14_3) + "koronása van.");

			Console.WriteLine("\n 15. feladat  \n");

			Console.Write("Mennyi dinnye van? ");
			double szam15_1 = Convert.ToDouble(Console.ReadLine());

			Console.Write("Mekkora az átmérője? ");
			double szam15_2 = Convert.ToDouble(Console.ReadLine());
			
			Console.WriteLine(((szam15_2 * Math.PI) * 2 + 60) * szam15_1);


		}

		static void Main(string[] args)
		{
			// F01();
			// F02();
			F03();
		}

	}
}