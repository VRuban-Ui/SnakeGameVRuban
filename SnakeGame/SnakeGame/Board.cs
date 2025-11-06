using System.Buffers;
using System.Collections.Generic;
using System.Linq;

namespace SnakeGame;

public class Board
{
    private readonly char[,] _grid;
    private readonly int _width, _height;
    private readonly char[] _buffer;
    private readonly List<Food> _foods;
    private readonly Random _rnd;
    private readonly int _maxScore;

    public int Width => _width;
    public int Height => _height;
    public IReadOnlyList<Food> Foods => _foods;
    public int MaxScore => _maxScore;

    public Board(int width, int height, Snake snake)
    {
        _width = width; _height = height;
        _grid = new char[width, height];
        _buffer = ArrayPool<char>.Shared.Rent(width * (height + 1) + 50);
        _foods = new List<Food>();
        _rnd = new Random();
        _maxScore = (width - 2) * (height - 2) - 3;

        Initialize();
        PlaceInitialFoods(snake);
    }

    private void Initialize()
    {
        for (int x = 0; x < _width; x++)
            for (int y = 0; y < _height; y++)
                _grid[x, y] = (x == 0 || x == _width - 1 || y == 0 || y == _height - 1) ? '#' : '.';
    }

    private void PlaceInitialFoods(Snake snake)
    {
        for (int i = 0; i < 5; i++) SpawnFood(snake);
    }

    public void SpawnFood(Snake snake)
    {
        var free = GetFreeCells(snake);
        if (!free.Any()) return;

        var head = snake.Head;
        var near = free.Where(p => p.ManhattanDistance(head) is >= 4 and <= 5).ToList();
        var pos = near.Any()
            ? near[_rnd.Next(near.Count)]
            : free.OrderByDescending(p => p.ManhattanDistance(head)).First();

        _foods.Add(new Food(pos));
    }

    private List<Point> GetFreeCells(Snake snake)
    {
        var free = new List<Point>();
        for (int x = 1; x < _width - 1; x++)
            for (int y = 1; y < _height - 1; y++)
            {
                var p = new Point(x, y);
                if (!snake.Body.Contains(p) && !_foods.Any(f => f.Position == p))
                    free.Add(p);
            }
        return free;
    }

    public bool TryEatFood(Point pos, out bool ate)
    {
        ate = false;
        var food = _foods.FirstOrDefault(f => f.Position == pos);
        if (food == null) return false;

        _foods.Remove(food);
        ate = true;
        return true;
    }

    public void DrawEntities(IEnumerable<IDrawable> entities)
    {
        for (int x = 1; x < _width - 1; x++)
            for (int y = 1; y < _height - 1; y++)
                _grid[x, y] = '.';

        foreach (var e in entities)
            e.Draw(_grid);
    }

    public void Render(int score)
    {
        int i = 0;
        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
                _buffer[i++] = _grid[x, y];
            _buffer[i++] = '\n';
        }

        Console.SetCursorPosition(0, 0);
        Console.Write(_buffer, 0, i);
        Console.SetCursorPosition(0, _height);
        Console.Write($"Счёт: {score}   ");
    }

    public void ShowGameOver(int score, bool win)
    {
        Console.Clear();
        Console.WriteLine(win
            ? $"Победа! Счёт: {score}. Нажмите любую клавишу..."
            : $"Игра окончена! Счёт: {score}. Нажмите любую клавишу...");
    }
}