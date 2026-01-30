using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg2_Challenge3Interfaces_NickPD
{
    internal class AggressiveMoveStrategy : IMoveStrategy
    {
        private Position _playerPosition;
        private int _rightEdge = 34;
        private int _bottomEdge = 20;

        public AggressiveMoveStrategy(Position playerPosition)
        {
            _playerPosition = playerPosition;
        }

        public Position Move(Position position)
        {
            if (position.x < _playerPosition.x && position.x < _rightEdge) // fix boundaries later, also may be pointless
            {
                position.x++;
            }
            else if (position.x > _playerPosition.x && position.x > 0)
            {
                position.x--;
            }

            else if (position.y < _playerPosition.y && position.y < _bottomEdge)
            {
                position.y++;
            }
            else if (position.y > _playerPosition.y && position.y > 0)
            {
                position.y--;
            }

            return position;
        }
    }
}
