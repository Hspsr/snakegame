using System;
using System.Collections.Generic;

namespace Snake
{
    class ConsoleRenderer : IRenderer
    {
        private readonly Board _board;

        public ConsoleRenderer(Board board)
        {
            _board = board;
            if (OperatingSystem.IsWindows())
            {
                Console.WindowHeight = board.Height;
                Console.WindowWidth = board.Width;
            }
        }

        public void Render(SnakeGame game)
        {
            Console.Clear();
            DrawBorder();
            DrawSnakeBody(game.Snake.Segments);
            DrawSnakeHead(game.Snake.Head);
            DrawBerry(game.Berry);
        }

        public void ShowGameOver(int score)
        {
            Console.SetCursorPosition(_board.Width / 5, _board.Height / 2);
            Console.WriteLine($"Game over, Score: {score}");
            Console.SetCursorPosition(_board.Width / 5, _board.Height / 2 + 1);
            Console.ReadKey();
        }

        private void DrawBorder()
        {
            for (int x = 0; x < _board.Width; x++)
            {
                DrawTileAt(x, 0);
                DrawTileAt(x, _board.Height - 1);
            }
            for (int y = 0; y < _board.Height; y++)
            {
                DrawTileAt(0, y);
                DrawTileAt(_board.Width - 1, y);
            }
        }

        private void DrawSnakeBody(IEnumerable<Position> segments)
        {
            foreach (var segment in segments)
                DrawTileAt(segment.X, segment.Y, ConsoleColor.Green);
        }

        private void DrawSnakeHead(Position head) =>
            DrawTileAt(head.X, head.Y, ConsoleColor.Red);

        private void DrawBerry(Position berry) =>
            DrawTileAt(berry.X, berry.Y, ConsoleColor.Cyan);

        private void DrawTileAt(int x, int y, ConsoleColor color = ConsoleColor.White)
        {
            Console.SetCursorPosition(x, y);
            Console.ForegroundColor = color;
            Console.Write("■");
            Console.SetCursorPosition(0, 0);
        }
    }
}