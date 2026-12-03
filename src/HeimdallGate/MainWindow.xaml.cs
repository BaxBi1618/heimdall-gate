using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using HeimdallGate.Models;

namespace HeimdallGate;

public partial class MainWindow : Window
{
    private readonly List<ProfileItem> _profiles;
    private readonly Action<ProfileItem> _onProfileSelected;
    private readonly Action _onCancel;
    private readonly List<Border> _cards = [];
    private readonly DispatcherTimer? _timer;
    private readonly int _initialTimeoutSeconds;

    private int _selectedIndex;
    private int _remainingSeconds;

    public MainWindow(HeimdallConfig config, Action<ProfileItem> onProfileSelected, Action onCancel)
    {
        InitializeComponent();

        _profiles = config.Profiles;
        _onProfileSelected = onProfileSelected;
        _onCancel = onCancel;
        _initialTimeoutSeconds = config.TimeoutSeconds;
        _remainingSeconds = _initialTimeoutSeconds;

        BuildProfileCards();
        UpdateSelection(0);

        KeyDown += OnWindowKeyDown;

        if (_remainingSeconds > 0)
        {
            UpdateTimerText();
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += OnTimerTick;
            _timer.Start();
        }
    }

    private void BuildProfileCards()
    {
        for (int i = 0; i < _profiles.Count; i++)
        {
            int index = i;
            ProfileItem profile = _profiles[i];

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock
            {
                Text = $"[{index + 1}]",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(96, 165, 250))
            });

            stack.Children.Add(new TextBlock
            {
                Text = profile.Name,
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 8, 0, 6),
                TextWrapping = TextWrapping.Wrap
            });

            if (!string.IsNullOrWhiteSpace(profile.Description))
            {
                stack.Children.Add(new TextBlock
                {
                    Text = profile.Description,
                    FontSize = 14,
                    Foreground = new SolidColorBrush(Color.FromRgb(156, 163, 175)),
                    Margin = new Thickness(0, 0, 0, 12),
                    TextWrapping = TextWrapping.Wrap
                });
            }

            foreach (var app in profile.Apps)
            {
                stack.Children.Add(new TextBlock
                {
                    Text = $"• {app.Name}",
                    FontSize = 13,
                    Foreground = new SolidColorBrush(Color.FromRgb(209, 213, 219)),
                    Margin = new Thickness(0, 2, 0, 0)
                });
            }

            var card = new Border
            {
                Width = 280,
                MinHeight = 200,
                Margin = new Thickness(12),
                Padding = new Thickness(24),
                CornerRadius = new CornerRadius(12),
                Background = new SolidColorBrush(Color.FromRgb(24, 28, 38)),
                BorderThickness = new Thickness(2),
                Cursor = Cursors.Hand,
                Child = stack
            };

            card.MouseEnter += (_, _) => UpdateSelection(index);
            card.MouseLeftButtonUp += (_, _) => SelectProfile(index);

            _cards.Add(card);
            ProfilesPanel.Children.Add(card);
        }
    }

    private void UpdateSelection(int newIndex)
    {
        if (_cards.Count == 0) return;

        _selectedIndex = (newIndex + _cards.Count) % _cards.Count;

        for (int i = 0; i < _cards.Count; i++)
        {
            bool isSelected = i == _selectedIndex;
            _cards[i].BorderBrush = isSelected
                ? new SolidColorBrush(Color.FromRgb(96, 165, 250))
                : new SolidColorBrush(Color.FromRgb(42, 48, 64));
        }
    }

    private void OnWindowKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Cancel();
            return;
        }

        if (e.Key == Key.Left)
        {
            ResetTimer();
            UpdateSelection(_selectedIndex - 1);
            return;
        }

        if (e.Key == Key.Right)
        {
            ResetTimer();
            UpdateSelection(_selectedIndex + 1);
            return;
        }

        if (e.Key == Key.Enter)
        {
            SelectProfile(_selectedIndex);
            return;
        }

        int numberIndex = e.Key switch
        {
            >= Key.D1 and <= Key.D9 => e.Key - Key.D1,
            >= Key.NumPad1 and <= Key.NumPad9 => e.Key - Key.NumPad1,
            _ => -1
        };

        if (numberIndex >= 0 && numberIndex < _profiles.Count)
        {
            SelectProfile(numberIndex);
        }
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _remainingSeconds--;
        if (_remainingSeconds <= 0)
        {
            Cancel();
            return;
        }

        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        TimerText.Text = $"Pulpit za {_remainingSeconds} s";
    }

    private void ResetTimer()
    {
        if (_timer is null || _initialTimeoutSeconds <= 0) return;

        _timer.Stop();
        _remainingSeconds = _initialTimeoutSeconds;
        UpdateTimerText();
        _timer.Start();
    }

    private void StopTimer()
    {
        _timer?.Stop();
        TimerText.Text = string.Empty;
    }

    private void SelectProfile(int index)
    {
        StopTimer();
        _onProfileSelected(_profiles[index]);
    }

    private void Cancel()
    {
        StopTimer();
        _onCancel();
    }
}