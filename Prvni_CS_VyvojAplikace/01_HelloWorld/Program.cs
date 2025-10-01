namespace _01_HelloWorld
{
    using System;
    using System.Diagnostics;

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== MATEMATICKÝ TEST ===\n");
            Console.WriteLine("Vyřeš příklad a odměnou bude video!");
            Console.WriteLine("\nJaký je výsledek: 2 + 2 = ?");

            string odpoved = Console.ReadLine();

            if (odpoved == "4")
            {
                Console.WriteLine("\n✓ Správně! Otevírám video jako odměnu...\n");

                string url = "https://www.youtube.com/watch?reload=9&v=E4WlUXrJgy4&msockid=f72c38f99ea011f08f3c2e17db2fd318";

                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });

                    Console.WriteLine("Video otevřeno v prohlížeči! 🎉");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Chyba při otevírání: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("\n✗ Špatně! Video se neotevře. 😢");
                Console.WriteLine("Správná odpověď byla: 4");
            }

            Console.WriteLine("\nStiskni libovolnou klávesu pro ukončení...");
            Console.ReadKey();
        }
    }
}
