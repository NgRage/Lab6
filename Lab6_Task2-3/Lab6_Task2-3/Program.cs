internal class Program
{
    private static void Main(string[] args)
    {
        LineSegment segment = new LineSegment();
        segment.InputData();

        Console.WriteLine("\nИсходный отрезок: "
            + segment.ToString());

        int num;
        string input;
        bool isIn;
        while (true) 
        {
            Console.WriteLine("Введите целое число: ");
            input = Console.ReadLine();

            if (int.TryParse(input, out num))
            {
                break;
            }
            Console.WriteLine("Ошибка: Введите целое число ");
        }

        isIn = segment < num;
        if (isIn) 
        {
            Console.WriteLine(string.Format("Число {0} попадает в отрезок " +
                "{1}.", num, segment.ToString()));
        }
        else 
        {
            Console.WriteLine(string.Format("Число {0} не попадает в отрезок " +
                "{1}.", num, segment.ToString()));
        }

        double lenght = !segment;
        Console.WriteLine("Длина отрезка(!): " + lenght);

        segment++;
        Console.WriteLine("Отрезок после ++: " + segment.ToString());

        int intX = (int)segment; 
        double doubleY = segment;
        Console.WriteLine("Явное приведение: " + intX);
        Console.WriteLine("Неявное приведение: " + doubleY);

        LineSegment addRight = segment + 5;
        LineSegment addLeft = 10 + segment;
        Console.WriteLine("Отрезок + 5: " + addRight.ToString());
        Console.WriteLine("10 + Отрезок: " + addLeft.ToString());
    }
}