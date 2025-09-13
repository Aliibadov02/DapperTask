using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using Dapper;

namespace Product;

    class Program
    {
        static string connStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ProductDB;Integrated Security=True";

        static void Main()
        {
            CreateTableIfNotExists();

            string[] menu = { "Elave et", "Siyahi", "Axtaris", "TopluSil", "Cixis" };
            int secim = 0;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Secim edin\n");

                for (int i = 0; i < menu.Length; i++)
                {
                    if (i == secim)
                        Console.ForegroundColor = ConsoleColor.Green;
                    else
                        Console.ResetColor();

                    Console.WriteLine(menu[i]);
                }

                Console.ResetColor();
                var key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.UpArrow)
                {
                    secim--;
                    if (secim < 0) secim = menu.Length - 1;
                }
                else if (key.Key == ConsoleKey.DownArrow)
                {
                    secim++;
                    if (secim >= menu.Length) secim = 0;
                }
                else if (key.Key == ConsoleKey.Enter)
                {
                    Console.Clear();
                    if (menu[secim] == "Elave et") ElaveEt();
                    else if (menu[secim] == "Siyahi") Siyahi();
                    else if (menu[secim] == "Axtaris") Axtaris();
                    else if (menu[secim] == "TopluSil") TopluSil();
                    else if (menu[secim] == "Cixis") break;

                    Console.WriteLine("\nDavam etmek ucun bir duymeye basin...");
                    Console.ReadKey();
                }
            }
        }

        static IDbConnection GetConn() => new SqlConnection(connStr);

        static void CreateTableIfNotExists()
        {
            using (var conn = GetConn())
            {
                conn.Execute(@"IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
                               CREATE TABLE Products(
                                    Id INT IDENTITY(1,1) PRIMARY KEY,
                                    Name NVARCHAR(100),
                                    Country NVARCHAR(100),
                                    Cost DECIMAL(18,2)
                               )");
            }
        }

        static void ElaveEt()
        {
            Console.Write("Mehsul adi: ");
            string name = Console.ReadLine();
            Console.Write("Olke: ");
            string country = Console.ReadLine();
            Console.Write("Qiymet: ");
            decimal.TryParse(Console.ReadLine(), out decimal cost);

            using (var conn = GetConn())
            {
                conn.Execute("INSERT INTO Products (Name,Country,Cost) VALUES (@n,@c,@p)",
                    new { n = name, c = country, p = cost });
            }

            Console.WriteLine("Elave olundu");
        }

        static void Siyahi()
        {
            using (var conn = GetConn())
            {
                var list = conn.Query<Product>("SELECT * FROM Products").ToList();
                foreach (var p in list)
                    Console.WriteLine($"{p.Id}. {p.Name} - {p.Country} - {p.Cost} azn");
            }
        }

        static void Axtaris()
        {
            Console.Write("Axtaris sozu: ");
            string soz = Console.ReadLine();

            using (var conn = GetConn())
            {
                var netice = conn.Query<Product>(
                    "SELECT * FROM Products WHERE Name LIKE @s",
                    new { s = "%" + soz + "%" }).ToList();

                foreach (var p in netice)
                    Console.WriteLine($"{p.Id}. {p.Name} - {p.Country} - {p.Cost} azn");
            }
        }

        static void TopluSil()
        {
            Console.Write("Silinecek ad (Name): ");
            string ad = Console.ReadLine();

            using (var conn = GetConn())
            {
                conn.Execute("DELETE FROM Products WHERE Name LIKE @x",
                    new { x = "%" + ad + "%" });
            }

            Console.WriteLine("Silindi");
        }
    }



