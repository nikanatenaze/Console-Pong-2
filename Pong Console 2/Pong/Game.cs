using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong_Console_2.Pong
{
    internal class Game
    {
        public Pong Pong { get; set; }
        public Board Board { get; set; }
        public Ball Ball { get; set; }
        public Player Player1 { get; set; }
        public Player Player2 { get; set; }

        public Game() { 
            Board = new Board();
            Player1 = new Player(new Paddle(Board));
            Player1 = new Player(new Paddle(Board));
        }

        public void CreateGame()
        {
            Board = new Board();
            Player1.Paddle = new Paddle(Board);
            Player2.Paddle = new Paddle(Board);
            Ball = new Ball(Board);
            Pong = new Pong(Board, Ball, Player1, Player2);
        }

        public bool Run()
        {
            Console.CursorVisible = false;
            CreateGame();
            while (true) {
                Pong.Board.Draw();
                Pong.Player1.Paddle.Draw();
                Pong.Player2.Paddle.Draw();
            }
            return true;
        }
    }
}
