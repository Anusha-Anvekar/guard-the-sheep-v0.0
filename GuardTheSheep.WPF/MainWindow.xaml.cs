using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using GuardTheSheep.Application.Services;
using GuardTheSheep.Domain.Entities;
using GuardTheSheep.Domain.Enum;
using GuardTheSheep.Domain.Helper;

namespace GuardTheSheep.WPF;

public partial class MainWindow : Window
{
    private readonly GameEngine _engine = new();
    private const int Rows = 7, Cols = 7;

    public MainWindow()
    {
        InitializeComponent();
        StartNewGame();
    }

    private void NewGame_Click(object sender, RoutedEventArgs e) => StartNewGame();

    private void StartNewGame()
    {
        _engine.StartNewGame(Rows, Cols);
        DrawBoard();
    }

    private void DrawBoard()
    {
        BoardGrid.Children.Clear();
        BoardGrid.Rows = Rows;
        BoardGrid.Columns = Cols;

        var game = _engine.CurrentGame;
        var sheepPosition = game.Sheep.CurrentPosition;

        for (int x = 0; x < Rows; x++)
        {
            for (int y = 0; y < Cols; y++)
            {
                var position = new GridPosition(x, y);
                var patch = game.Meadow.GetPatch(position);

                var cell = new Border
                {
                    BorderBrush = SystemColors.ActiveBorderBrush,
                    BorderThickness = new Thickness(1),
                    Background = patch != null && patch.Type == MeadowPatchType.Escape
                        ? Brushes.DarkGreen
                        : Brushes.ForestGreen
                };

                if(patch!=null && patch.IsBlocked())
                {
                    cell.Background = Brushes.SaddleBrown;
                    cell.Child = new TextBlock
                    {
                        Background = Brushes.Transparent,
                        Text = "🚧",
                        FontSize = 32,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                    };
                }  

                // Only empty patches are interactive
                if (patch != null && patch.Type != MeadowPatchType.Blocked && !position.IsGridPositionEqual(sheepPosition))
                {
                    cell.Tag = position;
                    cell.MouseLeftButtonDown += Cell_Click;
                }
                else
                {
                    // Blocked or sheep patch
                    cell.MouseLeftButtonDown += Cell_InvalidClick;
                }

                if (x == sheepPosition.X && y == sheepPosition.Y)
                {
                    cell.Child = new TextBlock
                    {
                        Background = Brushes.Transparent,
                        Text = "🐑",
                        FontSize = 28,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };
                }
                BoardGrid.Children.Add(cell);                
            }
        }
    }

    private void Cell_Click(object sender, MouseButtonEventArgs e)
    {        
        if(_engine.GetGameState()!=GameState.InProgress)
        {
            MessageBox.Show("Game Over. Click on New Game.", "Game Over",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }        
        var position = (GridPosition)((Border)sender).Tag;
        _engine.PlaceBlockade(position);

        DrawBoard();
        if (_engine.GetGameState() == GameState.Won)
        {
            MessageBox.Show("You trapped the sheep. You win!", "Game Over",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else if (_engine.GetGameState() == GameState.Lost)
        {
            MessageBox.Show("The sheep escaped. You lose!", "Game Over",
                MessageBoxButton.OK, MessageBoxImage.Exclamation);
        }
        
    }

    private async void Cell_InvalidClick(object sender, MouseButtonEventArgs e)
    {
        var cell = (Border)sender;
        var original = cell.Background;
        cell.Background = Brushes.DarkRed;
        await Task.Delay(200);
        cell.Background = original;
    }
}