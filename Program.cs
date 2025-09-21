namespace Laba3_Vahrusheva_ISP_233
{
    using System.IO.IsolatedStorage;
    internal class Program
    {
        //enum TrafficLight
        //{
        //    Red, Yellow, Green
        //}

        //enum OrderStatus {
        //    New, Processing, Shipped, Delivered
        //}


        static void Main(string[] args) {
            //#1
            //TrafficLight a = TrafficLight.Red;
            //a = a switch
            //{
            //    TrafficLight.Red => TrafficLight.Yellow,
            //    TrafficLight.Yellow => TrafficLight.Green,
            //    TrafficLight.Green => TrafficLight.Yellow,
            //    _ => TrafficLight.Red
            //};

            // #2
            //OrderStatus status1 = OrderStatus.New;
            //OrderStatus status2 = OrderStatus.Delivered;
            //Console.WriteLine($"Статус: {status1}, можно отменить? {status1 == OrderStatus.New}");
            //Console.WriteLine($"Статус: {status2}, можно отменить? {status2 == OrderStatus.New}");

            // #3
            //for (int i =10; i!=0; i-- ) {
            //Console.WriteLine(i);
            //}

            // #4
            //for (int i = 1; i < 11; i++) { 
            //Console.WriteLine($"5 * {i} = {5*i}");
            //}

            // #5
            //for (int i = 0; i < 10; i++) {
            //    Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
            //}

            // #6
            //Console.Write("Введите число: ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //for (int i = 0; i < n+1; i++) { 
            //Console.WriteLine($"Квадрат числа {i} равен {i*i}");
            //}

            // #7
            //Console.Write("Введите число повторений: ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите фразу: ");
            //string a = Console.ReadLine();
            //for (int i = 0; i < n; i++) { 
            //Console.WriteLine(a);
            //}

            // #8
            //int s = 0;
            //for (int i = 0; i < 10; i++)
            //{
            //    Console.Write("Введите число: ");
            //    int n = Convert.ToInt32(Console.ReadLine());
            //    if (n % 2 != 0)
            //    {
            //        s = 1;
            //        break;
            //    }
            //}
            // switch (s) {
            //    case 0:
            //        Console.WriteLine("YES");
            //        break;
            //    case 1:
            //        Console.WriteLine("NO");
            //        break;
            // }

            // #9
            //Console.WriteLine("Добро пожаловать на стрельбище!");
            //Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу.");

            //for (int i = 0; true; i++)
            //{
            //    Console.Write("Нажмите Enter для выстрела: ");
            //    if (Console.ReadLine().ToLower() == "стоп")
            //    {
            //        Console.WriteLine("Стрельба завершена");
            //        Console.WriteLine($"Израсходовано боеприпасов: {i}");
            //        break;
            //    }
            //    Console.WriteLine("Выстрел совершон.");

            //}
        }
    }
}
