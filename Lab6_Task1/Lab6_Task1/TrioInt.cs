using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class TrioInt
{
    //Поля
    private int _first;
    private int _second;
    private int _third;

    //Конструкторы
    public TrioInt() 
    {
        _first = 0;
        _second = 0;
        _third = 0;
    }

    public TrioInt(int first, int second, int third)
    {
        First = first;
        Second = second;
        Third = third;
    }

    public TrioInt(TrioInt other) 
    {
        _first = other._first;
        _second = other._second;
        _third = other._third;
    }

    //Свойства
    public int First 
    {
        get { return _first; }
        set 
        {
            if (value < 0) 
            {
                _first = 0;
            }
            else 
            {
                _first = value;
            }
        }
    }
    public int Second 
    {
        get { return _second; }
        set
        {
            if (value < 0)
            {
                _second = 0;
            }
            else
            {
                _second = value;
            }
        }
    }
    public int Third 
    {
        get { return _third; }
        set
        {
            if (value < 0)
            {
                _third = 0;
            }
            else
            {
                _third = value;
            }
        }
    }

    //Методы
    public int GetMaxLastDigit() 
    {
        int d1 = Math.Abs(_first) % 10;
        int d2 = Math.Abs(_second) % 10;
        int d3 = Math.Abs(_third) % 10;

        int max = d1;
        if (d2 > max) 
        {
            max = d2;
        }
        if (d3 > max) 
        {
            max = d3;
        }
        return max;
    }

    public override string ToString()
    {
        return string.Format("Поля: {0}, {1}, {2}",
            _first, _second, _third);
    }
}

