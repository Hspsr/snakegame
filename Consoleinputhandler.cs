using System;
using System.Diagnostics;

namespace Snake
{
    class ConsoleInputHandler
    {
        private static readonly int TickDurationMs = 250;

        public Direction WaitForDirectionInput(Direction currentDirection)
        {
            var pending = currentDirection;
            var timer = Stopwatch.StartNew();

            while (timer.ElapsedMilliseconds <= TickDurationMs)
            {
                if (!Console.KeyAvailable) continue;

                var key = Console.ReadKey(true).Key;
                var requested = MapKeyToDirection(key);

                if (requested.HasValue && !pending.IsOppositeTo(requested.Value))
                    pending = requested.Value;
            }

            return pending;
        }

        private static Direction? MapKeyToDirection(ConsoleKey key) => key switch
        {
            ConsoleKey.UpArrow    => Direction.Up,
            ConsoleKey.DownArrow  => Direction.Down,
            ConsoleKey.LeftArrow  => Direction.Left,
            ConsoleKey.RightArrow => Direction.Right,
            _                     => (Direction?)null
        };
    }
}