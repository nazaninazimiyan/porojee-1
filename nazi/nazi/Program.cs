using System;

namespace nazi
{
    class Program
    {
        static void Main(string[] args)
        {

            FootballPlayer player1 = new FootballPlayer();
            FootballPlayer player2 = new FootballPlayer("کریس", "مهاجم", 36, 780);
            player1.Name = "علی دایی";
            player1.Position = "مهاجم";
            player1.Age = 35;
            player1.ScoreGoal();
            Console.WriteLine("player1:" + player1.Name + "-" + player1.Position + "-" + player1.Age);
            Console.WriteLine(player2.Name);
           player1 = player2;
            Console.WriteLine("player1" + player1.Age+ "-" + player1.Age);
            Console.ReadKey();

         
            // استفاده از متدها
            player2.ScoreGoal();
            player2.Train();

        
            
         
        }
    }
}
