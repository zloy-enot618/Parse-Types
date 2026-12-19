using System.Collections;

namespace TypesAndMainHouse;



class Program
{
    static void Main()
    {
        Types types = new Types();
        //first
        Console.WriteLine($"Пробую перевести '{types.first}' в {types.first}.");
        bool first = int.TryParse(types.first, out int first_parsed);
        if (first == true)
        {
            Console.WriteLine($"Удалось! Результат: {first}, получилось {first_parsed}");
        }
        else if (first == false)
        {
            throw new Exception("Unknown Error: Error.");
        }
        //second
        Console.WriteLine($"Пробую перевести '{types.second}' в {types.second}.");
        bool second = double.TryParse(types.second, out double second_parsed);
        if (second == true)
        {
            Console.WriteLine($"Удалось! Результат: {second}, получилось {second_parsed}");
        }
        else if (second == false)
        {
            throw new Exception("InvalidSymbol: Error.");
        }
        //third
        Console.WriteLine($"Пробую перевести '{types.third}' в {types.third}.");
        bool third = bool.TryParse(types.third, out bool third_parsed);
        if (third == true)
        {
            Console.WriteLine($"Удалось! Результат: {third}, получилось {third_parsed}");
        }
        else if (third != true) //если парсинг не удался а не значение переменной!
        {
            Console.WriteLine("NotFindBooleanAtString: Error.");
        }
    }
}