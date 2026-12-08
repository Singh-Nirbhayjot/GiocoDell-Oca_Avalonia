using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace GiocoDell_Oca;

public partial class MainWindow : Window
{
    private Tabellone gioco;
    private Border[] caselleUI = new Border[64];

    public MainWindow()
    {
        InitializeComponent();
        gioco = new Tabellone();

        gioco.Messaggio += OnMessaggio;
        gioco.Fine += OnFine;
        gioco.TabelloneAggiornato += (s, e) => AggiornaUI();

        CreaGraficaTabellone();
        AggiornaUI();
    }

    private void CreaGraficaTabellone()
    {
        UniformTabellone.Children.Clear();

        for (int i = 1; i <= 63; i++)
        {
            var casellaLogica = gioco.Caselle[i - 1];

            IBrush bg = Brushes.WhiteSmoke;
            string extra = "";

            switch (casellaLogica.Azione)
            {
                case "Oca":
                case "Ponte":
                    bg = new SolidColorBrush(Color.Parse("#E8F5E9")); 
                    extra = "🪿 " + casellaLogica.Azione;
                    break;
                case "Casa":
                    bg = new SolidColorBrush(Color.Parse("#FFF3E0")); 
                    extra = "🏠 Casa";
                    break;
                case "Prigione":
                    bg = new SolidColorBrush(Color.Parse("#ECEFF1")); 
                    extra = "⛓️ Prigione";
                    break;
                case "Labirinto":
                    bg = new SolidColorBrush(Color.Parse("#F3E5F5")); 
                    extra = "🌀 Labirinto";
                    break;
                case "Scheletro":
                    bg = new SolidColorBrush(Color.Parse("#FFEBEE")); 
                    extra = "💀 Scheletro";
                    break;
            }

            if (i == 63)
            {
                bg = new SolidColorBrush(Color.Parse("#FFF9C4")); 
                extra = "🏆 ARRIVO";
            }

            Border brd = new Border
            {
                Background = bg,
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(4),
                Margin = new Thickness(2)
            };

            Grid g = new Grid
            {
                RowDefinitions = new RowDefinitions("Auto, *, Auto"),
                Margin = new Thickness(3)
            };

            TextBlock txtNum = new TextBlock
            {
                Text = i.ToString(),
                FontWeight = FontWeight.Bold,
                FontSize = 11,
                Foreground = Brushes.DarkSlateGray
            };
            Grid.SetRow(txtNum, 0);

            TextBlock txtTipo = new TextBlock
            {
                Text = extra,
                FontSize = 9,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetRow(txtTipo, 1);
            StackPanel pnlPedine = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Spacing = 4
            };
            Grid.SetRow(pnlPedine, 2);

            g.Children.Add(txtNum);
            g.Children.Add(txtTipo);
            g.Children.Add(pnlPedine);

            brd.Child = g;
            caselleUI[i] = brd;

            UniformTabellone.Children.Add(brd);
        }
    }

    private void AggiornaUI()
    {
        for (int i = 1; i <= 63; i++)
        {
            if (caselleUI[i]?.Child is Grid g && g.Children[2] is StackPanel pnl)
            {
                pnl.Children.Clear();
            }
        }

        int pos1 = gioco.Posizione[1];
        if (pos1 >= 1 && pos1 <= 63)
        {
            var pnl = (caselleUI[pos1].Child as Grid)!.Children[2] as StackPanel;
            pnl?.Children.Add(CreaPedina(Brushes.Red, "1"));
        }

        int pos2 = gioco.Posizione[2];
        if (pos2 >= 1 && pos2 <= 63)
        {
            var pnl = (caselleUI[pos2].Child as Grid)!.Children[2] as StackPanel;
            pnl?.Children.Add(CreaPedina(Brushes.Blue, "2"));
        }

        if (gioco.TurnoG1)
        {
            TxtTurno.Text = "TURNO: Giocatore 1 (Rosso)";
            TxtTurno.Foreground = Brushes.Red;
            BrdTurno.Background = new SolidColorBrush(Color.Parse("#FFEBEE"));
        }
        else
        {
            TxtTurno.Text = "TURNO: Giocatore 2 (Blu)";
            TxtTurno.Foreground = Brushes.Blue;
            BrdTurno.Background = new SolidColorBrush(Color.Parse("#E3F2FD"));
        }

        TxtPosizioni.Text = $"G1: Casella {gioco.Posizione[1]}  |  G2: Casella {gioco.Posizione[2]}";

        if (gioco.UltimoLancio > 0)
            TxtDadi.Text = $"Dadi: {gioco.Dado1} + {gioco.Dado2} = {gioco.UltimoLancio}";

        BtnLancia.IsEnabled = !gioco.Finito;
    }

    private Border CreaPedina(IBrush colore, string label)
    {
        return new Border
        {
            Width = 18,
            Height = 18,
            CornerRadius = new CornerRadius(9),
            Background = colore,
            Child = new TextBlock
            {
                Text = label,
                Foreground = Brushes.White,
                FontSize = 10,
                FontWeight = FontWeight.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
    }

    private void BtnLancia_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        gioco.Lancio();
    }

    private void BtnRiavvia_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PnlLog.Children.Clear();
        gioco.InizializzaPartita();
        TxtDadi.Text = "Dadi: - + - = -";
        AggiornaUI();
    }

    private void OnMessaggio(object? sender, string msg)
    {
        TextBlock t = new TextBlock
        {
            Text = msg,
            FontSize = 12,
            Margin = new Thickness(0, 2),
            TextWrapping = TextWrapping.Wrap
        };

        if (msg.Contains("Giocatore 1") || msg.Contains("G1"))
            t.Foreground = Brushes.DarkRed;
        else if (msg.Contains("Giocatore 2") || msg.Contains("G2"))
            t.Foreground = Brushes.DarkBlue;
        else
            t.Foreground = Brushes.Black;

        PnlLog.Children.Add(t);
        ScrollLog.ScrollToEnd();
    }

    private void OnFine(object? sender, string msgVittoria)
    {
        TextBlock t = new TextBlock
        {
            Text = "🎉 " + msgVittoria + " 🎉",
            FontSize = 14,
            FontWeight = FontWeight.Bold,
            Foreground = Brushes.Green,
            Margin = new Thickness(0, 6)
        };
        PnlLog.Children.Add(t);
        ScrollLog.ScrollToEnd();
    }
}