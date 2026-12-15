using System;

namespace ПрактическаяРабота5.Classes
{
    public class Bishop : Figure
    {
        public Bishop(MainWindow board, int x, int y, bool black)
            : base(board, x, y, black) { }

        protected override bool LegalMove(int x, int y)
        {
            int distance = Math.Abs(x - X);
            if (distance == 0 || distance != Math.Abs(y - Y)) return false;

            // Проверяем каждую клетку до цели, исключая саму цель.
            int dx = Math.Sign(x - X);
            int dy = Math.Sign(y - Y);
            for (int i = 1; i < distance; i++)
                if (Board.At(X + i * dx, Y + i * dy) != null) return false;
            return true;
        }
    }
}
