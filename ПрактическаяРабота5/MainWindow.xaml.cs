using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ПрактическаяРабота5.Classes;

namespace ПрактическаяРабота5
{
    public partial class MainWindow : Window
    {
        private readonly List<Figure> figures = new List<Figure>();
        private Figure selected;
        private bool blackTurn;
        private readonly System.Windows.Threading.DispatcherTimer computerTimer =
            new System.Windows.Threading.DispatcherTimer { Interval = System.TimeSpan.FromMilliseconds(700) };
        private readonly System.Random random = new System.Random();

        public MainWindow()
        {
            InitializeComponent();
            foreach (bool black in new[] { false, true })
            {
                for (int x = 0; x < 8; x++)
                    CreateFigure(new Pawn(this, x, black ? 1 : 6, black));
                foreach (int x in new[] { 2, 5 })
                    CreateFigure(new Bishop(this, x, black ? 0 : 7, black));
            }
            computerTimer.Tick += (sender, e) =>
            {
                computerTimer.Stop();
                ComputerMove();
            };
            Loaded += (sender, e) => computerTimer.Start();
            Closed += (sender, e) => computerTimer.Stop();
        }

        public Figure At(int x, int y)
        {
            return figures.Find(f => f.X == x && f.Y == y);
        }

        public void RemoveFigure(Figure figure)
        {
            figures.Remove(figure);
            gameBoard.Children.Remove(figure.View);
        }

        private void CreateFigure(Figure figure)
        {
            figures.Add(figure);
            Grid view = new Grid { Background = Brushes.Transparent };
            figure.View = view;
            if (figure is Pawn)
                view.Background = PawnImage(figure, false);
            else
            {
                AddBishop(view, "♝", figure.Black ? Brushes.Black : Brushes.White);
                if (!figure.Black) AddBishop(view, "♗", Brushes.Black);
            }
            Grid.SetColumn(view, figure.X);
            Grid.SetRow(view, figure.Y);
            view.MouseDown += figure.SelectFigure;
            gameBoard.Children.Add(view);
        }

        private static ImageBrush PawnImage(Figure figure, bool selected)
        {
            string file = selected ? "Pawn(select)" : figure.Black ? "Pawn(black)" : "Pawn";
            var uri = new System.Uri("pack://application:,,,/images/" + file + ".png");
            return new ImageBrush(new BitmapImage(uri));
        }

        private static void AddBishop(Grid view, string symbol, Brush color)
        {
            view.Children.Add(new TextBlock {
                Text = symbol, FontFamily = new FontFamily("Segoe UI Symbol"),
                FontSize = 37, HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center, Foreground = color
            });
        }

        public void OnSelect(Figure figure)
        {
            if (selected != null && selected.Black != figure.Black)
            {
                TryMove(figure.X, figure.Y);
                return;
            }
            if (!blackTurn || !figure.Black) return;
            bool cancel = selected == figure;
            ClearSelection();
            if (cancel) return;
            selected = figure;
            selected.View.Background = selected is Pawn ? (Brush)PawnImage(selected, true) : Brushes.Gold;
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    if (figure.CanMove(x, y)) DrawDot(x, y, At(x, y) != null);
        }

        private void SelectTile(object sender, MouseButtonEventArgs e)
        {
            Grid tile = (Grid)sender;
            TryMove(Grid.GetColumn(tile), Grid.GetRow(tile));
        }

        private void TryMove(int x, int y)
        {
            if (selected == null || !selected.CanMove(x, y)) return;
            selected.Transform(x, y);
            blackTurn = !blackTurn;
            ClearSelection();
            if (!blackTurn) computerTimer.Start();
        }

        private void ComputerMove()
        {
            // Сначала выбираем взятие, при равном счёте предпочитаем центр.
            var moves = from piece in figures
                        where !piece.Black
                        from x in Enumerable.Range(0, 8)
                        from y in Enumerable.Range(0, 8)
                        where piece.CanMove(x, y)
                        let target = At(x, y)
                        let score = (target is Bishop ? 30 : target != null ? 10 : 0)
                            - System.Math.Abs(3.5 - x) - System.Math.Abs(3.5 - y)
                        orderby score descending, random.Next()
                        select new { piece, x, y };
            var move = moves.FirstOrDefault();
            if (move == null) return;
            ClearSelection();
            selected = move.piece;
            TryMove(move.x, move.y);
        }

        private void ClearSelection()
        {
            if (selected != null)
                selected.View.Background = selected is Pawn ? (Brush)PawnImage(selected, false) : Brushes.Transparent;
            selected = null;
            foreach (var dot in gameBoard.Children.OfType<Ellipse>().ToList())
                gameBoard.Children.Remove(dot);
        }

        private void DrawDot(int x, int y, bool enemy)
        {
            var dot = new Ellipse {
                Width = enemy ? 46 : 17, Height = enemy ? 46 : 17,
                Stroke = enemy ? Brushes.Red : Brushes.Green, StrokeThickness = enemy ? 4 : 1,
                Fill = enemy ? Brushes.Transparent : Brushes.LimeGreen, IsHitTestVisible = false
            };
            Grid.SetColumn(dot, x);
            Grid.SetRow(dot, y);
            gameBoard.Children.Add(dot);
        }
    }
}
