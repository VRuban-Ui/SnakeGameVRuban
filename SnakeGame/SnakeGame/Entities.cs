namespace SnakeGame;

public interface IDrawable
{
    void Draw(char[,] board);
}

public interface IUpdatable
{
    bool Update(Board board, out bool ateFood);
    Point Head { get; }
}

public abstract class GameEntity : IDrawable
{
    // Виртуальное свойство — можно переопределить
    public virtual Point Position { get; protected set; } = default!;
    protected char Symbol { get; }

    protected GameEntity(Point position, char symbol)
    {
        Position = position;
        Symbol = symbol;
    }

    public virtual void Draw(char[,] board)
    {
        if (Position.X > 0 && Position.X < board.GetLength(0) - 1 &&
            Position.Y > 0 && Position.Y < board.GetLength(1) - 1)
        {
            board[Position.X, Position.Y] = Symbol;
        }
    }
}

public class Food : GameEntity
{
    public Food(Point position) : base(position, '*') { }
}

public class Snake : GameEntity, IUpdatable
{
    private readonly List<Point> _body;
    private Point _direction;

    public IReadOnlyList<Point> Body => _body;
    public override Point Position => _body[0]; // Правильное переопределение
    public Point Head => _body[0];

    public Snake(int x, int y) : base(new Point(x, y), '&')
    {
        _body = new List<Point>
        {
            new Point(x, y),
            new Point(x - 1, y),
            new Point(x - 2, y)
        };
        _direction = new Point(1, 0);
    }

    public void ChangeDirection(ConsoleKey key)
    {
        _direction = key switch
        {
            ConsoleKey.W when _direction.Y != 1 => new Point(0, -1),
            ConsoleKey.S when _direction.Y != -1 => new Point(0, 1),
            ConsoleKey.A when _direction.X != 1 => new Point(-1, 0),
            ConsoleKey.D when _direction.X != -1 => new Point(1, 0),
            _ => _direction
        };
    }

    public bool Update(Board board, out bool ateFood)
    {
        ateFood = false;
        var newHead = Head.Move(_direction.X, _direction.Y);

        // Телепортация
        if (newHead.X < 1) newHead = newHead.WithX(board.Width - 2);
        else if (newHead.X >= board.Width - 1) newHead = newHead.WithX(1);

        if (newHead.Y < 1) newHead = newHead.WithY(board.Height - 2);
        else if (newHead.Y >= board.Height - 1) newHead = newHead.WithY(1);

        if (_body.Contains(newHead))
            return false;

        _body.Insert(0, newHead);

        if (board.TryEatFood(newHead, out ateFood))
            return true;

        _body.RemoveAt(_body.Count - 1);
        return true;
    }

    public override void Draw(char[,] board)
    {
        foreach (var segment in _body)
        {
            if (segment.X > 0 && segment.X < board.GetLength(0) - 1 &&
                segment.Y > 0 && segment.Y < board.GetLength(1) - 1)
            {
                board[segment.X, segment.Y] = '&';
            }
        }
    }
}