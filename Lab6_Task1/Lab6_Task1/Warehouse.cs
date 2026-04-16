using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Warehouse : TrioInt
{
    //Поля
    private string _productName;
    private string _category;

    //Конструкторы
    public Warehouse() : base()
    {
        _productName = "Darmoshark M3";
        _category = "Mouse";
    }

    public Warehouse (int quanity, int price, int good,
        string name, string category) : base(quanity, price, good)
    {
        _productName=name;
        _category=category;
    }

    public Warehouse(Warehouse other) : base(other)
    {
        if (other != null) 
        {
            _productName = other._productName;
            _category = other._category;
        }
    }

    //Свойства
    public string ProductName 
    {
        get {  return _productName; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                _productName = "Товар без имени";
            }
            else
            {
                _productName = value;
            }
        }
    }
    public string Category 
    {
        get{ return _category; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                _category = "Товар без категории";
            }
            else
            {
                _category = value;
            }
        }
    }

    //Методы
    public int GetTotal()
    {
        return First * Second;
    }
    public bool Restock() 
    {
        return First < Third;
    }

    private string TryString(string message) 
    {
        string input;
        bool invalid;
        while (true)
        {
            Console.WriteLine(message);
            input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input)) 
            {
                invalid = false;

                foreach (char c in input) 
                {
                    if (!char.IsLetter(c) && c != ' ' && c != '-') 
                    {
                        invalid = true;
                        break;
                    }
                }

                if (invalid) 
                {
                    Console.WriteLine("Ошибка: Содержание только из букв!");
                }
                else 
                {
                    return input;
                }
            }
            else 
            {
                Console.WriteLine("Ошибка: Поле не должно быть пустым");
            }
        }
    }
    private int TryInt(string message) 
    {
        int result;
        string input;
        while (true)
        {
            Console.WriteLine(message);
            input = Console.ReadLine();

            if(int.TryParse(input, out result)) 
            {
                return result;
            }
            Console.WriteLine("Ошибка: Введите целое число");
        }
    }
    public void InputProductData() 
    {
        ProductName = TryString("Введите названи товара: ");
        Category = TryString("Введите категорию товара: ");

        First = TryInt("Введите количество товара: ");
        Second = TryInt("Введите цену товара: ");
        Third = TryInt("Введите допустимый остаток на складе: ");
    }
    public override string ToString()
    {
        string status = "";
        if (Restock())
        {
            status = "Требуется закупка";
        }
        else 
        {
            status = "В наличии";
        }
        return string.Format("Товар: {0} [{1}] | Запас: {2} | Цена" +
            ": {3} | {4}", _productName, _category, First, Second,
            status);
    }
}
