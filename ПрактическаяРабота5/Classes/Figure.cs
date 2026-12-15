using System.Windows.Controls;
using System.Windows.Input;

namespace ПрактическаяРабота5.Classes
{
    public abstract class Figure
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public bool Black { get; private set; }
        public Grid View { get; set; }
        protected MainWindow Board;

        protected Figure(MainWindow board, int x, int y, bool black)
        {
            Board = board;
            X = x;
            Y = y;
            Black = black;
        }

        public void SelectFigure(object sender, MouseButtonEventArgs e)
        {
            Board.OnSelect(this);
        }

        public bool CanMove(int x, int y)
        {
            if (x < 0 || x > 7 || y < 0 || y > 7) return false;
            Figure target = Board.At(x, y);
            return (target == null || target.Black != Black) && LegalMove(x, y);
        }

        protected abstract bool LegalMove(int x, int y);

        public void Transform(int x, int y)
        {
            if (!CanMove(x, y)) return;
            Figure target = Board.At(x, y);
            if (target != null) Board.RemoveFigure(target);
            X = x;
            Y = y;
            Grid.SetColumn(View, X);
            Grid.SetRow(View, Y);
        }
    }
}
