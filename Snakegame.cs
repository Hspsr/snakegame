using System;

namespace Snake
{
    class SnakeGame
    {
        private static readonly int InitialSnakeLength = 5;

        private readonly Board _board;
        private readonly Random _random;

        public Snake Snake { get; }
        public Position Berry { get; private set; }
        public int Score { get; private set; }
        public bool IsOver { get; private set; }

        public SnakeGame(Board board)
        {
            _board = board;
            _random = new Random();
            Snake = new Snake(new Position(_board.Width / 2, _board.Height / 2), InitialSnakeLength);
            Berry = _board.RandomInteriorPosition(_random);
        }

        public void Tick()
        {
            Snake.Move();
            CheckBerryEaten();
            CheckCollisions();
        }

        public void ChangeDirection(Direction direction) =>
            Snake.TryChangeDirection(direction);

        private void CheckBerryEaten()
        {
            if (!Snake.Head.Equals(Berry)) return;

            Score++;
            Snake.Grow();
            Berry = _board.RandomInteriorPosition(_random);
        }

        private void CheckCollisions()
        {
            IsOver = _board.IsOutOfBounds(Snake.Head) || Snake.CollidesWithOwnBody();
        }
    }
}