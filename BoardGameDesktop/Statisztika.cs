using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGameDesktop
{
    internal class Statisztika
    {
        static List<BoardGame> boardGames = new List<BoardGame>();

        public static void Run()
        {
            boardGames = Database.GetAllBoardGames();
            try
            {
                Console.WriteLine("Társasjátékok száma: " + GetTotalBoardGames());
                LegtobbJatekos();
                LegalabbNegyJatekos();
                KeresesKategoriaAlapjan();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba történt a statisztika futtatása közben: " + ex.Message);
                Environment.Exit(1);
            }
        }

        private static int GetTotalBoardGames()
        {
            return boardGames.Count;
        }

        private static void LegtobbJatekos()
        {
            int max = boardGames.Max(b => b.Players);
            var boardGame = boardGames.First(boardGame => boardGame.Players == max);
            Console.WriteLine($"A legtöbb játékost játszható társasjáték: {boardGame.Name}");
            Console.WriteLine($"Kategória: {boardGame.Category}");
            Console.WriteLine($"Játékosok száma: {boardGame.Players}");
        }

        private static void LegalabbNegyJatekos()
        {
            int db = boardGames.Count(b => b.Players >= 4);
            Console.WriteLine($"A legalább 4 játékossal játszható társasjátékok száma: {db}");
        }
        private static void KeresesKategoriaAlapjan()
        {
            Console.Write("Add meg a keresett kategóriát: ");
            string kategoria = Console.ReadLine() ?? "";
            var boardGamesInCategory = boardGames.Where(b => b.Category == kategoria).ToList();
            if (boardGamesInCategory.Count > 0)
            {
                Console.WriteLine($"A(z) {kategoria} kategóriába tartozó társasjátékok:");
                foreach (var boardGame in boardGamesInCategory)
                {
                    Console.WriteLine($"{boardGame.Name} - {boardGame.Players} játékos");
                }
            }
            else
            {
                Console.WriteLine($"Nincs ilyen kategóriájú társasjáték.");
            }
        }
    }
}
