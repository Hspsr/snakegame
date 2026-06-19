using System;

namespace Snake
{
    class Board
    {
        public int Width { get; }
        public int Height { get; }

        public Board(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public bool IsOutOfBounds(Position position) =>
            position.X <= 0 || position.X >= Width - 1 ||
            position.Y <= 0 || position.Y >= Height - 1;

        public Position RandomInteriorPosition(Random random) =>
            new Position(random.Next(1, Width - 2), random.Next(1, Height - 2));
    }
}