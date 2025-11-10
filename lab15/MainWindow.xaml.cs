using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace lab15
{
    public partial class MainWindow : Window
    {
        private const int TotalPairs = 10;
        private readonly List<string> _originalEmojis = new List<string>()
            {
                "😺","😺",
                "🐵","🐵",
                "🦁","🦁",
                "🐰","🐰",
                "🐷","🐷",
                "🐸","🐸",
                "🐼","🐼",
                "🐔","🐔",
                "🐭","🐭",
                "🦊","🦊"
            };
        private readonly DispatcherTimer _timer = new();
        private int _tenthOfSeconds;
        private int _matchesFound;
        private readonly Random _random = new();
        private TextBlock _lastTextBlockClicked;
        private bool _findingMatch = false;
        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            SetUpGame();
        }

        private void InitializeTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(.1);
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _tenthOfSeconds++;
            timerText.Text = $"{_tenthOfSeconds / 10F:0.0s}";
            if (_matchesFound==TotalPairs)
            {
                _timer.Stop();
                timerText.Text += " - Play again?";
            }
        }
        private void AssignRandomEmojis()
        {
            var emojis = new List<string>(_originalEmojis);
            foreach (var textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBlock.Name != "timerText")
                {
                    textBlock.Visibility = Visibility.Visible;
                    int index = _random.Next(emojis.Count);
                    string nextEmoji = emojis[index];
                    textBlock.Text = nextEmoji;
                    emojis.RemoveAt(index);
                }
            }
        }
        private void SetUpGame()
        {
            AssignRandomEmojis();
            _timer.Start();
            _tenthOfSeconds = 0;
            _matchesFound = 0;
        }

        private void TextBlock(object sender, MouseButtonEventArgs e)
        {
            if (!(sender is TextBlock clickedTextBlock && clickedTextBlock.Visibility == Visibility.Visible))
                return;
            if (!_findingMatch)
            {
                clickedTextBlock.Visibility = Visibility.Hidden;
                _lastTextBlockClicked = clickedTextBlock;
                _findingMatch = true;
                return;
            }
            if (clickedTextBlock == _lastTextBlockClicked)
                return;
            if (clickedTextBlock.Text == _lastTextBlockClicked.Text)
            {
                clickedTextBlock.Visibility = Visibility.Hidden;
                _matchesFound++;
            }
            else
            {
                _lastTextBlockClicked.Visibility = Visibility.Visible;
            }
            _findingMatch = false;
        }
        private void Timer_Click(object sender, MouseButtonEventArgs e)
        {
            if (_matchesFound==TotalPairs)
            {
                SetUpGame();
            }
        }
    }
}