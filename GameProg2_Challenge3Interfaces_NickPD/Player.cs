using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg2_Challenge3Interfaces_NickPD
{
    internal class Player
    {
        public Position _position;
        public ConsoleColor _color;

        public Player(Position position, ConsoleColor color)
        {
            _position = position;
            _color = color;
        }

        public void DrawPlayer()
        {
            Console.SetCursorPosition(_position.x, _position.y);

            Console.BackgroundColor = _color;
            Console.Write(" ");
            Console.ResetColor();
        }
    }
}
