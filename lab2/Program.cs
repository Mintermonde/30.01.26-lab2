using System;

namespace CursorApp
{
    enum CursorDirection { Horizontal, Vertical }

    sealed class Cursor
    {
        private int x, y;
        private CursorDirection direction;
        private int size;

        public int X
        {
            get => x;
            set { if (value >= 0) x = value; }
        }
        public int Y
        {
            get => y;
            set { if (value >= 0) y = value; }
        }
        public CursorDirection Direction
        {
            get => direction;
            set => direction = value;
        }
        public int Size
        {
            get => size;
            set { if (value is >= 1 and <= 15) size = value; }
        }

        public Cursor(int x, int y, CursorDirection dir, int size)
        {
            X = x; Y = y; Direction = dir; Size = size;
        }

        public void Move(int dx, int dy)
        {
            X += dx; Y += dy;
        }
        public void ChangeDirection(CursorDirection newDir) => Direction = newDir;
        public void ChangeSize(int newSize) => Size = newSize;

        public void Hide() => Console.WriteLine("Курсор скрыт.");
        public void Show() => Console.WriteLine("Курсор видим.");

        public override string ToString() =>
            $"Курсор: ({X}, {Y}), вид={Direction}, размер={Size}";
    }

    internal static class Program
    {
        private static void Main()
        {
            Console.Write("Начальная координата X: ");
            int x = int.Parse(Console.ReadLine()!);
            Console.Write("Начальная координата Y: ");
            int y = int.Parse(Console.ReadLine()!);
            Console.Write("Вид (0 — Horizontal, 1 — Vertical): ");
            var dir = (CursorDirection)int.Parse(Console.ReadLine()!);
            Console.Write("Размер (1..15): ");
            int size = int.Parse(Console.ReadLine()!);

            Cursor c = new(x, y, dir, size);
            Console.WriteLine(c);

            Console.Write("Сместить на dx: ");
            int dx = int.Parse(Console.ReadLine()!);
            Console.Write("Сместить на dy: ");
            int dy = int.Parse(Console.ReadLine()!);
            c.Move(dx, dy);

            Console.WriteLine("Новое состояние: " + c);

            c.Hide();
            c.Show();
        }
    }
}