using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaApplication8;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        int limit = int.Parse(TextBoxLimit.Text);
        TextBlockResult.Text = "";
        var progress = new Progress<int>(num =>
        {
            TextBlockResult.Text += ($"{num.ToString()} ");
        });
        
        await Task.Run(() => DoHeavyWork(progress, limit));
    }

    private void DoHeavyWork(IProgress<int> progress, int limit)
    {
        int a = 0, b = 1;

        while (a <= limit)
        {
            progress.Report(a);
            (a, b) = (b, a + b);
        }
    }
}