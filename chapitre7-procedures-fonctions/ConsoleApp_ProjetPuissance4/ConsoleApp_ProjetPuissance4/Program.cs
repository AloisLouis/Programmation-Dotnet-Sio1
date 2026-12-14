namespace ConsoleApp_ProjetPuissance4
{
    internal class Program
    {
        // Initialise le plateau de jeu
        static void NewGame(int[,] tab)
        {
            int[,] gameTab = new int[6,7];
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    gameTab[i, j] = 0;
                }
            }
        }

        // Convertit un numéro de joueur en représentation du pion
        static char PlayerToChar(int player)
        {
            if (player == 1)
            {
                return 'O';
            }
            else if (player == 2)
            {
                return 'X';
            }
            else
            {
                return ' ';
            }
        }

        // Affiche le plateau de jeu
        static void DisplayGame(int[,] tab)
        {
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine("+---+---+---+---+---+---+---+");
                for (int j = 0; j < 7; j++)
                {
                    Console.Write("| ");
                    Console.Write(PlayerToChar(tab[i, j]) + " ");
                }
                Console.WriteLine("|");
            }
            Console.WriteLine("+---+---+---+---+---+---+---+");
            Console.WriteLine("  1   2   3   4   5   6   7");
        }

        // Passe au joueur suivant
        static int NextPlayer(int player)
        {
            if (player == 1)
            {
                return 2;
            }
            else
            {
                return 1;
            }
        }

        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            NewGame(gameTab);
            DisplayGame(gameTab);
        }
    }
}