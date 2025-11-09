using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;
using System.Xml.Linq;

namespace pract5;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private ObservableCollection<Circle> _circles = new ObservableCollection<Circle>();
    
    public MainWindow()
    {
        InitializeComponent();
        CirclesListView.ItemsSource = _circles;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            double x = double.Parse(CenterXBox.Text);
            double y = double.Parse(CenterYBox.Text);
            double r = double.Parse(RadiusBox.Text);
            
            _circles.Add(new Circle(x,y,r));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}");
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            XElement xml = new XElement("Circles",
                from c in _circles
                select new XElement("Circle", 
                    new XElement("CenterX", c.CenterX),
                    new XElement("CenterY", c.CenterY),
                    new XElement("Radius", c.Radius)));
            
            xml.Save("Circles.xml");
            MessageBox.Show("Файл сохранен.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения: {ex.Message}");
        }
    }

    private void LoadButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            XElement xml = XElement.Load("Circles.xml");
            _circles.Clear();

            foreach (var c in xml.Elements("Circle"))
            {
                _circles.Add(new Circle(
                    (double)c.Element("CenterX"), 
                    (double)c.Element("CenterY"), 
                    (double)c.Element("Radius")));
            }

            MessageBox.Show("Данные загружены");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки: {ex.Message}");
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (CirclesListView.SelectedItem is Circle circle)
        {
            _circles.Remove(circle);
            MessageBox.Show("Выбранный объект удален");
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (CirclesListView.SelectedItem is Circle circle)
            {
                circle.CenterX = double.Parse(CenterXBox.Text);
                circle.CenterY = double.Parse(CenterYBox.Text);
                circle.Radius = double.Parse(RadiusBox.Text);

                MessageBox.Show("Выбранный объект изменен");
            }
        }
        catch (Exception exception)
        {
            MessageBox.Show($"Ошибка редактирования объекта: {exception.Message}");
        }
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        string xText = CenterXBox.Text.Trim();
        string yText = CenterYBox.Text.Trim();
        string rText = RadiusBox.Text.Trim();
        
        double? x = double.TryParse(xText, out double x1) ? x1 : null;
        double? y = double.TryParse(yText, out double y1) ? y1 : null;
        double? r = double.TryParse(rText, out double r1) ? r1 : null;
        
        var result =  _circles.Where(
            c => (!x.HasValue || Math.Abs(c.CenterX - x.Value) < 0.0001) && 
                 (!y.HasValue || Math.Abs(c.CenterY - y.Value) < 0.0001) && 
                (!r.HasValue || Math.Abs(c.Radius - r.Value) < 0.0001)).ToList();

        if (result.Count == 0)
        {
            MessageBox.Show("Совпадений не найдено");
            return;
        }
        
        CirclesListView.ItemsSource = result;
    }

    private void ResetSearchButton_Click(object sender, RoutedEventArgs e)
    {
        CirclesListView.ItemsSource = _circles;
    }
}