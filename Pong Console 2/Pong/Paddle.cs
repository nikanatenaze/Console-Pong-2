using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong_Console_2.Pong
{
    internal class Paddle
    {
        public int PosX { get; set; }
        public int PosY { get; set; }
        public int Length { get; set; }
        public Board Board { get; set; }

        public Paddle(int x, int y, int length,Board board)
        {
            Length = length;
            PosX = x + board.PosX + 1;
            PosY = y + board.PosY + 1;
            Board = board;
        }

        public Paddle(Board board) {
            Length = 5;
            Board = board;
            PosX = board.PosX + 2 + 1;
            PosY = board.PosY + (board.Height / 2) - (Length / 2);
        }

        public void Up()
        {
            if(PosY - 1 > Board.PosY)
            {
                PosY--;
            }
        }

        public void Down()
        {
            if (!(PosY + Length > Board.Height)) { 
                PosY++;
            }
        }

        public void Draw()
        {
            for (int i = 0; i < Length; i++)
            {
                Console.SetCursorPosition(PosX, i + PosY);
                Console.WriteLine("|");
            }
        }
    }
}
