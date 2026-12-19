
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using MinecraftWpf.Engine;

namespace MinecraftWpf;

public partial class MainWindow : Window
{
    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int x, int y);

    private readonly GameEngine _engine;

    private bool _mouseCaptured;
    private bool _ignoreNextMove;

    public MainWindow()
    {
        InitializeComponent();

        _engine = new GameEngine(
            GameViewport,
            message => StatusText.Text = message);

        Loaded += (_, _) =>
        {
            GameViewport.Focus();
            _engine.Start();
        };

        Closed += (_, _) => _engine.Dispose();
    }

    private void GameViewport_MouseDown(
        object sender,
        MouseButtonEventArgs e)
    {
        CaptureMouse();
        GameViewport.Focus();
    }

    private void CaptureMouse()
    {
        if (_mouseCaptured)
            return;

        _mouseCaptured = true;

        Mouse.Capture(GameViewport);
        Cursor = Cursors.None;

        CenterMouse();
    }

    private void ReleaseMouse()
    {
        _mouseCaptured = false;

        Mouse.Capture(null);
        Cursor = Cursors.Arrow;

        StatusText.Text =
            "Mouse released. Click to resume";
    }

    private void CenterMouse()
    {
        if (!IsLoaded ||
            GameViewport.ActualWidth <= 0 ||
            GameViewport.ActualHeight <= 0)
            return;

        Point screen = GameViewport.PointToScreen(
            new Point(
                GameViewport.ActualWidth / 2,
                GameViewport.ActualHeight / 2));

        _ignoreNextMove = true;

        SetCursorPos(
            (int)screen.X,
            (int)screen.Y);
    }

    private void GameViewport_MouseMove(
        object sender,
        MouseEventArgs e)
    {
        if (!_mouseCaptured)
            return;

        if (_ignoreNextMove)
        {
            _ignoreNextMove = false;
            return;
        }

        Point position = e.GetPosition(GameViewport);

        double dx =
            position.X - GameViewport.ActualWidth / 2;

        double dy =
            position.Y - GameViewport.ActualHeight / 2;

        if (Math.Abs(dx) > 0.01 ||
            Math.Abs(dy) > 0.01)
        {
            _engine.Look(dx, dy);
            CenterMouse();
        }
    }

    private void Window_KeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            if (_mouseCaptured)
                ReleaseMouse();
            else
                CaptureMouse();

            e.Handled = true;
            return;
        }

        _engine.SetKey(e.Key, true);
        e.Handled = true;
    }

    private void Window_KeyUp(
        object sender,
        KeyEventArgs e)
    {
        _engine.SetKey(e.Key, false);
        e.Handled = true;
    }
}
