using System;
using System.Collections.Generic;
using System.Threading;

namespace SnakeGame;

public class Game
{
    private const int Width = 40;
    private const int Height = 20;

    public void Run()
    {
        while (true)
        {
            if (ShowMenu() == ConsoleKey.S)
                Play();
            else
                break;
        }
    }

    private ConsoleKey ShowMenu()
    {
        Console.Clear();
        Console.WriteLine("=== ЗМЕЙКА ===");
        Console.WriteLine("S — Начать");
        Console.WriteLine("Q — Выйти");
        Console.Write("Выбор: ");
        return Console.ReadKey(true).Key;
    }

    private void Play()
    {
        var snake = new Snake(Width / 2, Height / 2);
        var board = new Board(Width, Height, snake);
        int score = 0;

        for (int i = 3; i > 0; i--)
        {
            Console.Clear();
            Console.SetCursorPosition(Width / 2 - 6, Height / 2);
            Console.Write($"Старт через {i}...");
            Thread.Sleep(1000);
        }

        Console.CursorVisible = false;

        while (score < board.MaxScore)
        {
            if (Console.KeyAvailable)
                snake.ChangeDirection(Console.ReadKey(true).Key);

            if (!snake.Update(board, out bool ate)) break;
            if (ate)
            {
                score++;
                board.SpawnFood(snake);
            }

            var entities = new List<IDrawable> { snake };
            entities.AddRange(board.Foods);

            board.DrawEntities(entities);
            board.Render(score);

            Thread.Sleep(100);
        }

        board.ShowGameOver(score, score >= board.MaxScore);
        Console.ReadKey(true);
    }
}