using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong_Console_2.Pong
{
    internal class Pong
    {
        public Board Board { get; set; }
        public Ball Ball { get; set; }
        public Player Player1 { get; set; }
        public Player Player2 { get; set; }

        public Pong(Board board, Ball ball, Player player1, Player player2) {
            Board = board;
            Ball = ball;
            Player1 = player1;
            Player2 = player2;
        }
    }
}
