using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Ribbon;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Squares
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Kleur variabele, standaard ingesteld op blauw
        Color c = Colors.Blue;

        // Constructor voor MainWindow
        public MainWindow()
        {
            InitializeComponent();
            DrawFigures(); 
        }
        public void DrawFigures()
        {
            // Begin kolom en rij
            int firstColumn = 0;
            int firstRow = 0;

            // Aantal vierkanten
            int Aantal = 0;

            // Eind kolom en rij, gebaseerd op de grid
            int endColumn = MainGrid.ColumnDefinitions.Count;
            int endRow = MainGrid.RowDefinitions.Count;

            // Loop door de kolommen
            while (Aantal < endColumn)
            {
                int AantalID = 0;
                // Loop door de rijen
                while (AantalID < endRow)
                {
                    // Maak een nieuw vierkant
                    Rectangle r = DrawRectangle();
                    // Zet het vierkant in de juiste kolom en rij
                    Grid.SetColumn(r, Aantal);
                    Grid.SetRow(r, AantalID);
                    // Voeg het vierkant toe aan de grid
                    MainGrid.Children.Add(r);

                    AantalID++;
                }
                Aantal++;
            }
        }
        private Rectangle DrawRectangle()
        {
            // Maak een nieuw vierkant
            Rectangle rect = new Rectangle();
            rect.Stroke = Brushes.White;  // Stel de randkleur in op wit
            rect.StrokeThickness = 2;  // Stel de dikte van de rand in
            rect.HorizontalAlignment = HorizontalAlignment.Stretch; // Horizontale uitlijning
            rect.VerticalAlignment = VerticalAlignment.Stretch; // Verticale uitlijning

            // Wissel de kleur van het vierkant
            if (c == Colors.Blue)
            { c = Colors.Yellow; }
            else if (c == Colors.Green)
            { c = Colors.Blue; }
            else if (c == Colors.Yellow)
            { c = Colors.Green; }

            // Maak een nieuwe SolidColorBrush met de kleur
            SolidColorBrush color = new SolidColorBrush(c);
            rect.Fill = color; // Vul het vierkant met de kleur
            return rect; // Geef het vierkant terug
        }
    }
}