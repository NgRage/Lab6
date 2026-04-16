class Program
{
    private static void Main(string[] args)
    {
        Warehouse laptop = new Warehouse(10, 55000, 3, "Asus TUF A15", "Электроника");
        Console.WriteLine(laptop);

        Warehouse laptopCopy = new Warehouse(laptop);
        Console.WriteLine("Копия: " + laptopCopy);

        Warehouse userItem = new Warehouse();
        userItem.InputProductData();

        Console.WriteLine(userItem.ToString());
        Console.WriteLine("Стоимость всего товара: " + 
            userItem.GetTotal());
        Console.WriteLine("Максимальная последняя цифра из характеристик: " +
            userItem.GetMaxLastDigit());
    }
}