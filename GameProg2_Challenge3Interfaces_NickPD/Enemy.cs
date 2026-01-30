using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg2_Challenge3Interfaces_NickPD
{
    internal class Enemy
    {
        public Position _position;
        public ConsoleColor _color;
        public IMoveStrategy _moveStrategy;

        public Enemy(Position position, ConsoleColor color, IMoveStrategy moveStrategy)
        {
            _position = position;
            _color = color;
            _moveStrategy = moveStrategy;
        }
        public void DrawEnemy()
        {
            Console.SetCursorPosition(_position.x, _position.y);

            Console.BackgroundColor = _color;
            Console.Write(" ");
            Console.ResetColor();
        }
    }
}
