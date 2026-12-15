using System;

namespace ПрактическаяРабота5.Classes
{
    public class Pawn : Figure
    {
        public Pawn(MainWindow board, int x, int y, bool black)
            : base(board, x, y, black) { }

        protected override bool LegalMove(int x, int y)
        {
            int step = Black ? 1 : -1;
            if (Board.At(x, y) != null)
                return Math.Abs(x - X) == 1 && y == Y + step;

            if (x != X) return false;
            if (y == Y + step) return true;
            return Y == (Black ? 1 : 6) && y == Y + 2 * step
                && Board.At(X, Y + step) == null;
        }
    }
}
