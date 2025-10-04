namespace Antonova_Lab3_dz
{
    internal class Program
    {
        enum TrafficLight {Red, Yellow, Green}
        enum OrderStatus { New, Processing, Shipped, Delivered }
        static void Main(string[] args)
        {
            //#1
            TrafficLight trafic = TrafficLight.Green;
            switch (trafic)
            {
                case TrafficLight.Red:
                    Console.WriteLine("Yellow");
                    break;
                case TrafficLight.Green:
                    Console.WriteLine("Red");
                    break;
                case TrafficLight.Yellow:
                    Console.WriteLine("Green");
                    break;
            }
            //#2
            OrderStatus status = OrderStatus.New;
            switch (status)
            {
                case OrderStatus.New or OrderStatus.Processing:
                    Console.WriteLine("Заказ можно отменить");
                    break;
                default:
                    Console.WriteLine("Заказ нельзя отменить");
                    break;
            }
            //#3
            for (int i = 10; i > 0; i--)
            {
                Console.WriteLine(i);
            }
            //#4
            for (int i = 5; ;)
            {
                for (int j = 1; j < 11; j++)
                {
                    Console.WriteLine($"{i} x {j} = {i * j}");
                }
                break;
            }
            //#5
            for (int i = 1; i < 11; i++)
            {
                Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
            }
            //#6
            Console.Write("Введите число n: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i <= n; i++)
            {
                Console.WriteLine($"Квадрат числа {i} равен {Math.Pow(i, 2)}");
            }
            //#7
            Console.Write("Введите предложение: ");
            string text = Console.ReadLine();
            Console.Write("Введите количество повторений: ");
            int a = int.Parse(Console.ReadLine());
            for (int i = 1; i <= a; i++)
            {
                Console.WriteLine(text);
            }
            //#8
            Console.Write("Введите 10 целых чисел:");
            int s = 0;
            for (int i = 1; i < 11; i++)
            {
                int k = int.Parse(Console.ReadLine());
                if (k % 2 == 0)
                {
                    s += 1;
                }
            }
            if (s == 10)
            {
                Console.WriteLine("YES");
            }
            else
            {
                Console.WriteLine("NO");
            }
            //#9
            Console.WriteLine("Добро пожаловать на стрельбище!");
            Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу.");
            for (int i = 0; ; i++)
            {
                Console.Write("Нажмите Enter для выстрела: ");
                string l = Console.ReadLine().ToLower();
                if (l == "стоп")
                {
                    Console.WriteLine("Стрельба завершена.");
                    Console.WriteLine($"Израсходавано боеприпасов: {i}");
                    break;
                }
                else
                {
                    Console.WriteLine("Выстрел совершен.");
                }
            }
        }
    }
}
