using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong_Console_2.Pong
{
    internal class Player
    {
        public bool IsBot { get; set; }
        public string Name { get; set; }
        public int RoundsWon { get; set; }
        public int Score { get; set; }
        public Paddle Paddle { get; set; }
        public BotDifficultyEnum Difficulty { get; set; }

        public Player(Paddle paddle, string name = "", bool isBot = false, BotDifficultyEnum diff = 0)
        {
            if (name == "")
                Name = "Player";
            else
                Name = name;
            if (isBot && diff == 0)
                Difficulty = BotDifficultyEnum.Easy;
            else
                Difficulty = diff;
            RoundsWon = 0;
            Score = 0;
            Paddle = paddle;
        }

        public Player(Paddle paddle)
        {
            Paddle = paddle;
            this.IsBot = false;
            RoundsWon = 0;
            Score = 0;
            Difficulty = BotDifficultyEnum.None;
            Name = "Player"
        }
    }
}
