// See https://aka.ms/new-console-template for more information
using Pong_Console_2.Pong;

Board board = new Board(22, 70, 3, 3);
board.Draw();
Paddle paddle = new Paddle(board);
List<Paddle> p = new List<Paddle>() { paddle };
Ball ball = new Ball(board,p);


paddle.Draw();
ball.Draw();
ball.Move();
ball.Draw();

Console.SetCursorPosition(5,25);
Console.WriteLine(ball.X);
Console.WriteLine(ball.Y);
Console.WriteLine($"{ball.Directions.X} : {ball.Directions.Y}" );

