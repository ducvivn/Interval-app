using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.WriteLine("Interval-app");

        Console.Write("Skriv inn antall runder: ");
        int runder = int.Parse(Console.ReadLine());

        Console.Write("Skriv inn aktiv tid: ");
        int aktivTid = int.Parse(Console.ReadLine());

        Console.Write("Skriv inn hvile tid: ");
        int hvileTid = int.Parse(Console.ReadLine());

        for (int i = 1; i <= runder; i++)
        {
            Console.WriteLine("Start");
            NedTeller(aktivTid);

            if (i < runder)
            {
                Console.WriteLine("Hvile");
                NedTeller(hvileTid);
            }
        }
    }

    static void NedTeller(int sekunder)
    {
        for (int i = sekunder; i > 0; i--)
        {
            Console.WriteLine(i);
            Thread.Sleep(1000);
        }
    }  
    
}