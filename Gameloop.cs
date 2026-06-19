namespace Snake
{
    class GameLoop
    {
        private readonly SnakeGame _game;
        private readonly IRenderer _renderer;
        private readonly ConsoleInputHandler _input;

        public GameLoop(SnakeGame game, IRenderer renderer, ConsoleInputHandler input)
        {
            _game = game;
            _renderer = renderer;
            _input = input;
        }

        public void Run()
        {
            while (!_game.IsOver)
            {
                _renderer.Render(_game);
                var direction = _input.WaitForDirectionInput(_game.Snake.CurrentDirection);
                _game.ChangeDirection(direction);
                _game.Tick();
            }

            _renderer.ShowGameOver(_game.Score);
        }
    }
}