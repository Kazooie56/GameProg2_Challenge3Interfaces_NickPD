using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg2_Challenge3Interfaces_NickPD
{
    internal class Program
    {
        static bool _gameRunning = true;

        private static AggressiveMoveStrategy _aggressive;
        private static PassiveMoveStrategy _passive;
        private static RandomMoveStrategy _random;

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            
            Player Nick = new Player(new Position { x = 0, y = 0,}, ConsoleColor.Blue);
            Enemy enemy = new Enemy(new Position { x = 1, y = 1,}, ConsoleColor.Red, _aggressive);

            _aggressive = new AggressiveMoveStrategy(Nick._position);
            _passive = new PassiveMoveStrategy(Nick._position);
            _random = new RandomMoveStrategy();

            enemy._moveStrategy = _random;

            while (_gameRunning == true)
            {
                Console.Clear();

                Nick.DrawPlayer();
                enemy.DrawEnemy();

                Console.SetCursorPosition(0, 21);
                Console.ResetColor();
                Console.WriteLine($"Enemy Strategy: {enemy._moveStrategy.GetType().Name}");
                Console.WriteLine("M: Next turn.");
                Console.WriteLine("I: Change strategy to Aggressive.");
                Console.WriteLine("O: Change strategy to Passive.");
                Console.WriteLine("P: Change strategy to Random.");

                ConsoleKey key = Console.ReadKey(true).Key;

                if(key == ConsoleKey.M)
                {
                    enemy._position = enemy._moveStrategy.Move(enemy._position);
                    continue;
                }
                if (key == ConsoleKey.I)
                {
                    enemy._moveStrategy = _aggressive;
                    continue;
                }
                if (key == ConsoleKey.O)
                {
                    enemy._moveStrategy = _passive;
                    continue;
                }
                if (key == ConsoleKey.P)
                {
                    enemy._moveStrategy = _random;
                    continue;
                }
            }
        }
    }

    struct Position
    {
        public int x;
        public int y;
    }

    interface IMoveStrategy
    {
        // this position is the enemy's position
        Position Move(Position position);
    }
}
