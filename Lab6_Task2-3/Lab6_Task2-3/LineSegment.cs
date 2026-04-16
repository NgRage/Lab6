using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class LineSegment
{
    //Поля
    double _x;
    double _y;

    //Конструкторы
    public LineSegment()
    {
        _x = 0;
        _y = 0;
    }

    public LineSegment(double x, double y)
    {
        X = x;
        Y = y;
    }

    public LineSegment(LineSegment other)
    {
        if (other != null)
        {
            _x = other._x;
            _y = other._y;
        }
    }

    //Свойства
    public double X
    {
        get { return _x; }
        set { _x = value; }
    }

    public double Y
    {
        get { return _y; }
        set
        {
            if (value < _x) 
            {
                double temp = _x;
                _x = value;
                _y = temp;
            }
            else 
            {
                _y = value;
            }
        }
    }

    //Методы
    public static double operator !(LineSegment segment)
    {
        return Math.Abs(segment._y - segment._x);
    }

    public static LineSegment operator ++(LineSegment segment)
    {
        segment._x = segment._x + 1;
        segment._y = segment._y + 1;
        return segment;
    }

    public static explicit operator int(LineSegment segment)
    {
        return (int)segment._x;
    }

    public static implicit operator double(LineSegment segment)
    {
        return segment._y;
    }

    public static LineSegment operator +(LineSegment segment, int d)
    {
        return new LineSegment(segment._x + d, segment._y + d);
    }

    public static LineSegment operator +(int d, LineSegment segment)
    {
        return new LineSegment(segment._x + d, segment._y + d);
    }

    public static bool operator <(LineSegment segment, int number)
    {
        double start = segment._x;
        double end = segment._y;

        if (start > end)
        {
            start = segment._y;
            end = segment._x;
        }

        return number >= start && number <= end;
    }
    public static bool operator >(LineSegment segment, int number)
    {
        return !(segment < number);
    }

    private double TryDouble(string message)
    {
        double result;
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            if (double.TryParse(input, out result))
            {
                return result;
            }
            Console.WriteLine("Ошибка: введите корректное число.");
        }
    }

    public void InputData()
    {
        X = TryDouble("Введите координату начала (X): ");
        Y = TryDouble("Введите координату конца (Y): ");
    }

    public override string ToString()
    {
        return string.Format("[{0}; {1}]", _x, _y);
    }
}

