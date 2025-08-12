using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace PlayerApp
{
    public class Player
    {
        public int JerseyNo;

        public int Age;

        public string Name;

        public int PlayerRuns;

        public static int TotalScore;

        public int Fifties;

        public int Centuries;


        public static List<Player> PlayerList = new List<Player>();

        public Player(int jerseyNo, int age, string name)
        {
            JerseyNo = jerseyNo;
            Age = age;
            Name = name;
        }

        public static void AddPlayer()
        {
            Console.WriteLine("Enter Jersey Number");
            int jerseyNo = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Age");
            int age = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Name");
            string name = Console.ReadLine();

            Player obj1 = new Player(jerseyNo, age, name);

            PlayerList.Add(obj1);

        }

        public static void DisplayPlayer()
        {
            foreach (Player p in PlayerList)
            {
                Console.WriteLine($"Jersey Number: {p.JerseyNo}, Player Name: {p.Name}, Player Age: {p.Age},Runs:{p.PlayerRuns}, Centuries: {p.Centuries}, Fifties: {p.Fifties}");

            }
        }

        public static void PlayMatch()
        {


            Random rnd = new Random();
            int RunsTeam1 = rnd.Next(200, 300);
            int RunsTeam2 = RunsTeam1 + 1;


            Console.WriteLine("Let's Play Match!");
            Console.WriteLine("Team 1 Score :" + RunsTeam1);
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Team 2 Score:" + RunsTeam2);
            int flag = 0;
            foreach (Player player in PlayerList)
            {
                int runs = rnd.Next(0, 125);

                Player.TotalScore += runs;

                int RunsNeeded = RunsTeam2 - TotalScore;
                if (TotalScore < RunsTeam2)
                {

                    player.PlayerRuns += runs;
                    Console.WriteLine("Batting Started");
                    Console.WriteLine(player.Name + "Has made " + runs);
                    Console.WriteLine("Updated Run Count Needed:" + RunsNeeded);
                    if (runs > 50)
                    {
                        player.Fifties++;
                    }
                    if (runs > 100)
                    {
                        player.Centuries++;
                    }



                }
                else
                {
                    flag = 1;
                    Console.WriteLine("Team 2 won the match");
                    break;
                }







            }
            if (flag == 0)
            {
                Console.WriteLine("Team 1 Won the Game");


            }

            //SerializationDeserialization.SerializeData(PlayerList);

        }








    }
}
