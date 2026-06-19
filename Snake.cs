using System;
using System.Collections.Generic;

namespace Snake
{
    class Snake
    {
        private readonly Queue<Position> _segments;
        private int _maxLength;

        public Position Head { get; private set; }
        public IEnumerable<Position> Segments => _segments;
        public Direction CurrentDirection { get; private set; }

        public Snake(Position startPosition, int initialLength)
        {
            Head = startPosition;
            _segments = new Queue<Position>();
            _maxLength = initialLength;
            CurrentDirection = Direction.Right;
        }

        public void Move()
        {
            _segments.Enqueue(Head);
            Head = ComputeNextHeadPosition();
            TrimTail();
        }

        public void Grow() => _maxLength++;

        public void TryChangeDirection(Direction requested)
        {
            if (!CurrentDirection.IsOppositeTo(requested))
                CurrentDirection = requested;
        }

        public bool CollidesWithOwnBody()
        {
            foreach (var segment in _segments)
                if (segment.Equals(Head))
                    return true;
            return false;
        }

        private Position ComputeNextHeadPosition() => CurrentDirection switch
        {
            Direction.Up    => new Position(Head.X,     Head.Y - 1),
            Direction.Down  => new Position(Head.X,     Head.Y + 1),
            Direction.Left  => new Position(Head.X - 1, Head.Y),
            Direction.Right => new Position(Head.X + 1, Head.Y),
            _               => throw new InvalidOperationException("Unknown direction.")
        };

        private void TrimTail()
        {
            while (_segments.Count > _maxLength)
                _segments.Dequeue();
        }
    }
}