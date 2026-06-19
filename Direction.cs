namespace Snake
{
    enum Direction { Up, Down, Left, Right }

    static class DirectionExtension
    {
        public static bool IsOppositeTo(this Direction a, Direction b) =>
        (a == Direction.Up    && b == Direction.Down)  ||
        (a == Direction.Down  && b == Direction.Up)    ||
        (a == Direction.Left  && b == Direction.Right) ||
        (a == Direction.Right && b == Direction.Left);
    }
}