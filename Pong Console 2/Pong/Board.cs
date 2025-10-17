using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong_Console_2.Pong
{
    internal class Board
    {
        public int Height { get; set; }
        public int Width { get; set; }
        public int PosX { get; set; }
        public int PosY { get; set; }

        public Board(int height, int width, int posX, int posY)
        {
            Height = height;
            Width = width;
            PosX = posX;
            PosY = posY;
        }

        public Board()
        {
            PosX = 0;
            PosY = 0;
            Width = 70;
            Height = 21;
        }

        public void Draw()
        {
            // Top border
            for (int i = 0; i <= Width; i++)
            {
                Console.SetCursorPosition(i + PosX, 0 + PosY);
                Console.WriteLine("▄");
            }
            // Bottom border
            for (int i = 0; i <= Width; i++) {
                Console.SetCursorPosition(i + PosX, Height + PosY);
                Console.WriteLine("▀");
            }
            // Left border
            for (int i = 0; i <= Height; i++)
            {
                Console.SetCursorPosition(0 + PosX, i + PosY);
                Console.WriteLine("█");
            }
            // Right border
            for (int i = 0; i <= Height; i++)
            {
                Console.SetCursorPosition(Width + PosX, i + PosY);
                Console.WriteLine("█");
            }
            // Borders
            Console.SetCursorPosition(0 + PosX, 0 + PosY);
            Console.WriteLine("▄");
            Console.SetCursorPosition(Width + PosX, 0 + PosY);
            Console.WriteLine("▄");
            Console.SetCursorPosition(0 + PosX, Height + PosY);
            Console.WriteLine("▀");
            Console.SetCursorPosition(Width + PosX, Height + PosY);
            Console.WriteLine("▀");

        }
    }
}
