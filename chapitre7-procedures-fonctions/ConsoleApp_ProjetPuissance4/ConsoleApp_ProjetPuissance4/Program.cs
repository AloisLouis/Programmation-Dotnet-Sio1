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

        // Renvoie vrai si une colonne est pleine
        static bool IsFull(int[,] tab, int colonne)
        {
            for (int i = 0; i< 6; i++)
                {
                    if (tab[i, colonne] == 0)
                    {
                        return false;
                    }
                }
            return true; 
        }

        // Ajoute un pion du joueur -player- dans la colonne -colonne- du jeu
        static void PlayColumn(int[,] tab, int colonne, int player)
        {
            for (int i = 5; i >= 0; i--)
            {
                if (tab[i, colonne] == 0)
                {
                    tab[i, colonne] = player;
                    break;
                }
            }
        }

        // Renvoie vrai si 4 pions sont alignés verticalement
        static bool VerticalAlign(int[,] gameTab)
        {
            for (int i = 0; i< 6; i++) 
            {
                for (int j = 0; j< 7; j++) 
                {
                    if (gameTab[i, j] != 0) 
                    {
                        int player = gameTab[i, j];
                        int count = 1;
                        for (int k = i + 1; k< 6 && gameTab[k, j] == player; k++) 
                        {
                            count++;
                        }
                        if (count >= 4) 
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // Renvoie vrai si 4 pions sont alignés horizontalement
        static bool HorizontalAlign(int[,] gameTab)
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if (gameTab[i, j] != 0)
                    {
                        int player = gameTab[i, j];
                        int count = 1;
                        for (int k = j + 1; k < 7 && gameTab[i, k] == player; k++)
                        {
                            count++;
                        }
                        if (count >= 4)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // Renvoie vrai si 4 pions sont alignés en diagonale montante vers la droite
        static bool DiagonaleDroiteAlign(int[,] gameTab)
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if (gameTab[i, j] != 0)
                    {
                        int player = gameTab[i, j];
                        int count = 1;
                        for (int k = 1; k < 4 && i + k < 6 && j - k >= 0 && gameTab[i + k, j - k] == player; k++)
                        {
                            count++;
                        }
                        if (count >= 4)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }


        // Renvoie vrai si 4 pions sont alignés en diagonale montante vers la gauche
        static bool DiagonaleGaucheAlign(int[,] gameTab)
        {
            for (int i = 0; i< 6; i++)
            {
                for (int j = 0; j< 7; j++)
                {
                    if (gameTab[i, j] != 0)
                    {
                        int player = gameTab[i, j];
                        int count = 1;
                        for (int k = 1; k< 4 && i + k< 6 && j + k < 7 && gameTab[i + k, j + k] == player; k++)
                        {
                            count++;
                        }
                        if (count >= 4)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // Renvoie vrai si le joueur en cours a gagné
        static bool Win(int[,] gameTab)
        {
            if (VerticalAlign(gameTab) || HorizontalAlign(gameTab) || DiagonaleDroiteAlign(gameTab) || DiagonaleGaucheAlign(gameTab))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static bool IsGridFull(int[,] gameTab)
        {
            if (IsFull(gameTab, 0) && IsFull(gameTab, 1) && IsFull(gameTab, 2) && IsFull(gameTab, 3) && IsFull(gameTab, 4) && IsFull(gameTab, 5) && IsFull(gameTab, 6))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            int player = 1;
            NewGame(gameTab);
            do
            {
                Console.Clear();
                DisplayGame(gameTab);
                Console.WriteLine("Joueur {0} : colonne ?", player);
                int colonne = int.Parse(Console.ReadLine()) - 1;
                while (colonne < 0 || colonne > 6 || IsFull(gameTab, colonne))
                {
                    Console.WriteLine("Colonne impossible");
                    colonne = int.Parse(Console.ReadLine()) - 1;
                }
                PlayColumn(gameTab, colonne, player);
                player = NextPlayer(player);
            } while (Win(gameTab) is false && IsGridFull(gameTab) is false);
            if (IsGridFull(gameTab))
            {
                Console.Clear();
                DisplayGame(gameTab);
                Console.WriteLine("Match nul !");
            }
            else
            {
                Console.Clear();
                DisplayGame(gameTab);
                Console.WriteLine("Félicitations, joueur {0}", NextPlayer(player));
            }
        }
    }
}