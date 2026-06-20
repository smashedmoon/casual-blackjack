using System.Media;

namespace sounds
{
    class Program
    {
        static void Main(string[] args)
        {
            SoundPlayer sfx1 = new SoundPlayer(@"sfx\Bumper.wav");
            SoundPlayer sfx2 = new SoundPlayer(@"sfx\Continue.wav");
            SoundPlayer sfx3 = new SoundPlayer(@"sfx\Death.wav");
            
            int player = 0;
            int opponent = 0;
            int rounds = 0;

            Random rng = new Random();
            
            Console.WriteLine("у вас " + player);
            Console.WriteLine("у опонента " + opponent);
            Console.WriteLine("введи `y` або `n`");

            while (rounds <= 10)
            {
                string input = Console.ReadLine();
                switch (input)
                {
                    case "y":
                        Console.WriteLine("----");
                        player += rng.Next(1, 10);
                        Console.WriteLine("у вас " + player);
                        opponent += rng.Next(1, 10);
                        Console.WriteLine("у дилера  " + opponent);
                        break;
                    case "n":
                        Console.WriteLine("----");
                        opponent += rng.Next(1, 10);
                        Console.WriteLine("у дилера  " + opponent);
                        Console.WriteLine("у вас  " + player);
                        break;
                    default:
                            Console.WriteLine("ти уебище лесное, напиши у або n");
                            continue;
                            
                }
                rounds++;
            }

                if (rounds >= 10 && player < opponent)
                {
                    sfx3.Play();
                    Console.WriteLine("----");
                    Console.WriteLine("ви програли, у вас мало очков "+player);
                    Console.WriteLine("у опонента "+opponent);
                } else if (rounds >= 10 && player > opponent)
                {
                    sfx2.Play();
                    Console.WriteLine("----");
                    Console.WriteLine("ви виграли, вас багато очков " + player);
                    Console.WriteLine("у опонента " + opponent);
                } else if (rounds >= 10 && player == opponent)
                {
                    sfx1.Play();
                    Console.WriteLine("----");
                    Console.WriteLine("ничья, у вас " + player);
                    Console.WriteLine("у опонента " + opponent);
                }
                
            Console.ReadLine();
        }
    }
}