namespace Snake
{
    interface IRenderer
    {
        void Render(SnakeGame game);
        void ShowGameOver(int score);
    }
}