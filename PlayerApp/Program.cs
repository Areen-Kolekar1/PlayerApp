using System.Security.Principal;

namespace PlayerApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player.PlayerList = SerializationDeserialization.DeserializeData();

            Console.WriteLine("Hello, World!Welcome to Player App");
            int choice;

            do
            {
                Console.WriteLine("Enter Your Choice \n 1.Add Player\n 2.Display Player\n 3.Play Match\n 4.Exit");
                choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:

                        Player.AddPlayer();

                        break;
                    case 2:
                        Player.DisplayPlayer();

                        break;
                    case 3:
                        Player.PlayMatch();

                        break;

                   
                }
                SerializationDeserialization.SerializeData(Player.PlayerList);
            }
            while (choice != 4);




        }
    }
}
