using GameProg2_Challenge3Interfaces_NickPD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg2_Challenge3Interfaces_NickPD
{
    internal class PassiveMoveStrategy : IMoveStrategy
    {
        private Position _playerPosition;
        private int _rightEdge = 34;
        private int _bottomEdge = 20;

        public PassiveMoveStrategy(Position playerPosition)
        {
            _playerPosition = playerPosition;
        }

        public Position Move(Position position)
        {
            if (position.x < _playerPosition.x && position.x > 0) // fix boundaries later, also may be pointless
            {
                position.x--;
            }
            else if (position.x > _playerPosition.x && position.x < _rightEdge)
            {
                position.x++;
            }

            else if (position.y < _playerPosition.y && position.y > 0)
            {
                position.y--;
            }
            else if (position.y > _playerPosition.y && position.y < _bottomEdge)
            {
                position.y++;
            }
            else if (position.y == _playerPosition.y && position.x == _playerPosition.x) 
            {
                position.y++;
            }

                return position;
        }
    }
}

//if (_position.x < player._position.x && _position.x > 0)
//{
//    _position.x--;
//    return;
//}
//if (_position.x > player._position.x && _position.x < 29)
//{
//    _position.x++;
//    return;
//}
//if (_position.y < player._position.y && _position.y > 0)
//{
//    _position.y--;
//    return;
//}
//if (_position.y > player._position.y && _position.y < 29)
//{
//    _position.y++;
//    return;
//}
