using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong_Console_2.Pong
{
    internal class Ball
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Board Board { get; set; }
        public (int X, int Y) Directions { get; set; }

        public Ball(Board board) {
            Board = board;
            X = Board.Width / 2 + Board.PosX;
            Y = Board.Height / 2 + Board.PosY;
            RandomDirections();
        }

        private void RandomDirections()
        {
            Random random = new Random();
            int rand = random.Next(0, 1);
            if(rand == 0)
                Directions = (-10, 0);
            else
                Directions = (10, 0);
        }

        public void Move()
        {
            X = X + Directions.X;
            Y = Y + Directions.Y;
        }

        public void Draw()
        {
            Console.SetCursorPosition(X, Y);
            Console.WriteLine("+");
        }
    }
}
