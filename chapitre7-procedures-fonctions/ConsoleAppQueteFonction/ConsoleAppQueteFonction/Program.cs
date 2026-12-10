namespace ConsoleAppQueteFonction
{
    internal class Program
    {
        //static int ExperienceRequise(int niveau)
        //{
        //int xp = (20 * (niveau * niveau)) + (30 * niveau) + 50;
        //return xp;
        //}

        //static string TagJoueur(string pseudo, string classe, string serveur)
        //{
        //return $"Votre tag est {pseudo}.{classe}@{serveur}";
        //}

        static void AfficherBlason(string prenom, string nom)
        {
            char prenomMaj = prenom[0];
            char nomMaj = nom[0];
            Console.WriteLine($"{prenomMaj}.{nomMaj}");
        }


        static void Main(string[] args)
        {
            //Console.WriteLine("Quel niveau voulez-vous atteindre?");
            //int niveau = int.Parse(Console.ReadLine());
            //int xpRequise = ExperienceRequise(niveau);
            //Console.WriteLine("Pour atteindre le niveau {0} il faut {1} XP.", niveau, xpRequise);

            //Console.WriteLine("Veuillez entrer votre pseudo :");
            //string pseudo = Console.ReadLine();
            //Console.WriteLine("Veuillez entrer votre classe de personnage :");
            //string classe = Console.ReadLine();
            //Console.WriteLine("Veuillez entrer votre serveur :");
            //string serveur = Console.ReadLine();
            //Console.WriteLine(TagJoueur(pseudo, classe, serveur));

            Console.WriteLine("Veuillez entrer votre prénom :");
            string prenom = Console.ReadLine();
            Console.WriteLine("Veuillez entrer votre nom :");
            string nom = Console.ReadLine();
            Console.Write("Blason du héros : "); 
            AfficherBlason(prenom, nom);

        }
    }
}
