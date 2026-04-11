using System;

namespace permier_programme
{
    internal class Program
    {
        static string DemanderNom(int numeroPersonne)
        {
            string nom = "";

            while (nom == "")
            {
                Console.Write("Ecris ton Nom :");
                nom = Console.ReadLine(); // cette fonction Console.ReadLine() permet de demander a l'utilisateur des infos
                nom = nom.Trim(); //Trim permet de retirer les espaces devant et derriere le nom

                if (nom == "")
                {
                    Console.WriteLine("Erreur : Il n'y a rien d'ajouté");
                }
            }
            Console.WriteLine("Ok " + nom);
            return nom;
        }

        static int DemanderAge(string nom)
        {
            int age_num = 0;

            //Boucle While-> Tant que; l'age est égale à zéro
            while (age_num <= 0)
            {
                try //Permet de créer une classe de test
                {
                    //Demande l'age du User
                    Console.Write( "Peux tu me donner ton age? :");
                    string age_str = Console.ReadLine();
                    age_num = int.Parse(age_str);//Change le string en integer

                    if (age_num < 0)
                    {
                        Console.WriteLine("Erreur : l'age doit etre positif");
                    }

                    if (age_num == 0)
                    {
                        Console.WriteLine("Erreur : l'age doit etre plus grand que 0");
                    }
                }

                catch //Si le test n'est pas concluant alors il affiche cette classe
                {
                    Console.WriteLine("Erreur : Tu n'as pas bien écrit ton Age!");
                    Console.WriteLine("l'age que tu obtiens est = " + age_num);
                }
            }
            return age_num;
        }

        static void AffichageInfo(int age, string nom)
        {
            Console.WriteLine();
            Console.WriteLine("ok " + nom + " tu as " + age + " ans");
            Console.WriteLine("Donc l'année prochainne tu auras " + (age + 1));

            if (age == 18)
            {
                Console.WriteLine("Vous etes tout juste majeur");
            }
            else if (age == 17)
            {
                Console.WriteLine("Encore un an pour la majoritée ;)");
            }
            else if ((age == 1) || (age == 2) || (age == 3))
            {
                Console.WriteLine("Vous etes un bébé");
            }
            else if ((age >= 12) && (age <=16))
            {
                Console.WriteLine("Tu es un adoléchiant");
            }
            else if (age >= 65)
            {
                Console.WriteLine("Vous etes senior");
            }
            else if (age >= 18)
            {
                Console.WriteLine("Vous etes majeur");
            }
            else if (age <= 10)
            {
                Console.WriteLine("Vous un etes un enfant");
            }
            else
            {
                Console.WriteLine("Vous etes mineur");
            }
        }

        static void Main(string[] args)
        {
            Console.Write("Peux tu me donner le nombre de personnes : ");
            string str_nb_personnes = Console.ReadLine();
            int nb_personnes = int.Parse(str_nb_personnes);

            for (int i = 0; i < nb_personnes; i++)
            {
                string nom = "Personne n°" + (i+1);
                int age = DemanderAge(nom);
                string numeroPersonne = DemanderNom(age);
                AffichageInfo(age, nom);
                Console.WriteLine();
                Console.WriteLine("----");
                Console.WriteLine();
            }


            //string nom1 = DemanderNom(1);
            //int age1 = DemanderAge(nom1);

            //Console.WriteLine();
            //string nom2 = DemanderNom(2);
            //int age2 = DemanderAge(nom2);

            //AffichageInfo(age1, nom1);
            //AffichageInfo(age2, nom2);
        }
    }
}

