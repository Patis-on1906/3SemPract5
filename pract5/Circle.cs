using System.ComponentModel;

namespace pract5;

public class Circle : INotifyPropertyChanged
{
    private double _centerX;
    private double _centerY;
    private double _radius;

    public double Radius
    {
        get => _radius;
        set
        {
            if (value < 0)
                throw new ArgumentException("радиус не может быть отрицательным");
            
            _radius = value;
            OnPropertyChanged(nameof(Radius));
            OnPropertyChanged(nameof(Perimeter));
            OnPropertyChanged(nameof(Area));
        }
    }
    
    public double CenterX 
    { 
        get => _centerX;
        set
        {
            _centerX = value;
            OnPropertyChanged(nameof(CenterX));
        }
    }

    public double CenterY
    {
        get => _centerY;
        set
        {
            _centerY = value;
            OnPropertyChanged(nameof(CenterY));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    
    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    
    public Circle(double centerX, double centerY, double radius)
    {
        CenterX = centerX;
        CenterY = centerY;
        Radius = radius;
    }

    public double Perimeter => 2 * Math.PI * Radius;
    
    public double Area => Math.PI * Radius * Radius;
    
    public override string ToString() => $"Центр: ({CenterX}, {CenterY}); Радиус: {Radius:F3}.";
}