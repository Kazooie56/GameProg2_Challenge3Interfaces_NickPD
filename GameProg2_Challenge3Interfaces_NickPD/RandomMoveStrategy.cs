using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg2_Challenge3Interfaces_NickPD
{
    internal class RandomMoveStrategy : IMoveStrategy
    {
        private static Random _random = new Random();
        public Position Move(Position position)
        {
            int direction = _random.Next(4);

            switch (direction)
            {
                case 0:
                    if (position.x > 0)
                    position.x--;
                    return position;
                case 1:
                    if (position.x < 29)
                    position.x++;
                    return position;
                case 2:
                    if (position.y > 0)
                    position.y--;
                    return position;
                case 3:
                    if (position.y < 29)
                    position.y++;
                    return position;

                default:
                    return position;
            }
        }
        
    }
}
