using System;

namespace C_feleves
{
    class Program
    {
        static void Main()
        {
            LogManager manager = new LogManager();

            string[] rawLogs = new string[]
            {
                "192.168.1.1 - [2024-01-01] \"GET\" 200",
                "192.168.1.2 - [2024-01-02] \"POST\" 404",
                "192.168.1.3 - [2024-01-03] \"GET\" 500",
                "192.168.1.4 - [2024-01-04] \"POST\" 200",
                "192.168.1.5 - [2024-01-05] \"GET\" 403",
                "192.168.1.6 - [2024-01-06] \"GET\" 200",
                "192.168.1.7 - [2024-01-07] \"POST\" 201",
                "192.168.1.8 - [2024-01-08] \"GET\" 500",
                "192.168.1.9 - [2024-01-09] \"POST\" 200",
                "192.168.1.10 - [2024-01-10] \"GET\" 404",
                "192.168.1.11 - [2024-01-11] \"GET\" 200",
                "192.168.1.12 - [2024-01-12] \"POST\" 500",
                "192.168.1.13 - [2024-01-13] \"GET\" 200",
                "192.168.1.14 - [2024-01-14] \"POST\" 403",
                "192.168.1.15 - [2024-01-15] \"GET\" 200",
                "192.168.1.16 - [2024-01-16] \"POST\" 200",
                "192.168.1.17 - [2024-01-17] \"GET\" 500",
                "192.168.1.18 - [2024-01-18] \"POST\" 200",
                "192.168.1.19 - [2024-01-19] \"GET\" 404",
                "192.168.1.20 - [2024-01-20] \"POST\" 200"
            };

            foreach (var raw in rawLogs)
            {
                manager.AddFromRaw(raw);
            }

            Console.WriteLine("Összes log: " + manager.CountLogs());

            Console.WriteLine("\nHibás logok:");
            foreach (var log in manager.GetErrors())
            {
                Console.WriteLine(log);
            }

            Console.WriteLine("\nGET kérések:");
            foreach (var log in manager.GetByMethod("GET"))
            {
                Console.WriteLine(log);
            }

            Console.WriteLine("\nVan ilyen IP? " + manager.ContainsIP("192.168.1.5"));

            Console.WriteLine("\nElső log:");
            Console.WriteLine(manager.FirstLog());

            Console.WriteLine("\nHibák törlése...");
            manager.RemoveErrors();

            Console.WriteLine("\nMaradék logok:");
            manager.PrintAll();
        }
    }
}