namespace Snake
{
    class Program
    {
        static void Main()
        {
            var board = new Board(width: 32, height: 16);
            var game = new SnakeGame(board);
            var renderer = new ConsoleRenderer(board);
            var input = new ConsoleInputHandler();
            var loop = new GameLoop(game, renderer, input);

            loop.Run();
        }
    }
}