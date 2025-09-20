using System;
using System.Threading; //Для задания номер 19

namespace HomeWorksLatypova1
{


    class HomeWorksLatypova1
    {
        static void Main()
        {
            //ЗАДАНИЕ НОМЕР 1
            double e = Math.E;
            double answer = Math.Round(e, 1);
            Console.WriteLine(answer);

            //ЗАДАНИЕ НОМЕР 2
            Console.WriteLine(50);
            Console.Write(10);

            //ЗАДАНИЕ НОМЕР 3
            double number1 = Convert.ToDouble(Console.ReadLine());
            double number2 = Convert.ToDouble(Console.ReadLine());
            double number3 = Convert.ToDouble(Console.ReadLine());
            double number4 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine(number1);
            Console.WriteLine(number2);
            Console.WriteLine(number3);
            Console.Write(number4);

            //ЗАДАНИЕ НОМЕР 4

            double number = Convert.ToDouble(Console.ReadLine());
            Console.Write(number + 10);

            //ЗАДАНИЕ НОМЕР 5

            double x = Convert.ToDouble(Console.ReadLine()); // x измеряется в радианах
            double y = Math.Cos(x);
            Console.WriteLine(y);

            //ЗАДАНИЕ НОМЕР 6

            Console.Write("Введи большее основание: ");
            double osnova1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введи меньшее основание: ");
            double osnova2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введи высоту: ");
            double vysota = Convert.ToDouble(Console.ReadLine());
            double X = (vysota * vysota) + ((osnova1 / 4) * (osnova1 / 4)); //Боковая сторона
            Console.Write(osnova1 + osnova2 + (2 * X));

            //ЗАДАНИЕ НОМЕР 7

            Console.WriteLine("Мир" + " " + "Труд" + " " + "Май");
            Console.WriteLine("Мир");
            Console.WriteLine("\t" + "Труд");
            Console.WriteLine("\t" + "\t" + "Май");

            //ЗАДАНИЕ НОМЕР 8

            Console.Write("Введи первое число: ");
            double number1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введи второе число: ");
            double number2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine(number2);
            Console.Write(number1);

            //ЗАДАНИЕ НОМЕР 9

            Console.Write("Вы ввели число ");
            double chislo = Convert.ToDouble(Console.ReadLine());

            //ЗАДАНИЕ НОМЕР 10

            double a = Convert.ToDouble(Console.ReadLine());
            double b = Convert.ToDouble(Console.ReadLine());
            double c = Convert.ToDouble(Console.ReadLine());
            double D = (b * b) - (4 * a * c);
            double pod = Math.Sqrt(D);
            double X1 = (-b + pod) / (2 * a);
            double X2 = (-b - pod) / (2 * a);
            double X0 = (-b) / (2 * a);
            if (D > 0)
            {
                Console.WriteLine(X1);
                Console.WriteLine(X2);
            }

            if (D == 0)
            {
                Console.WriteLine(X0);
            }

            if (D < 0)
            {
                Console.WriteLine("Нет вещественных корней");
            }

            //ЗАДАНИЕ НОМЕР 11
            int number1 = Convert.ToInt32(Console.ReadLine());
            int number2 = Convert.ToInt32(Console.ReadLine());
            double a = (number1 + number2) / 2;
            double b = Math.Sqrt((number1 * number2));
            Console.WriteLine(a);
            Console.WriteLine(b);

            //ЗАДАНИЕ НОМЕР 12
            double X1 = Convert.ToDouble(Console.ReadLine());
            double Y1 = Convert.ToDouble(Console.ReadLine());
            double X2 = Convert.ToDouble(Console.ReadLine());
            double Y2 = Convert.ToDouble(Console.ReadLine());
            double answer1 = ((X2 - X1) * (X2 - X1)) + ((Y2 - Y1) * (Y2 - Y1));
            double answer2 = Math.Sqrt(answer1);
            Console.WriteLine(answer2);

            //ЗАДАНИЕ НОМЕР 13
            double a = Convert.ToDouble(Console.ReadLine());
            double b = Convert.ToDouble(Console.ReadLine());
            double c = Convert.ToDouble(Console.ReadLine());
            (b, a, c) = (c, b, a); //Под буквой а
            (b, c, a) = (a, b, c); //Под буквой б
            Console.WriteLine((b, a, c) = (c, b, a));
            Console.Write((b, c, a) = (a, b, c));

            //ЗАДАНИЕ НОМЕР 14

            int n = Convert.ToInt32(Console.ReadLine());
            int hour = n / 3600; // Количество часов
            Console.WriteLine(hour);
            int minute = (n % 3600) / 60; //Количество минут
            Console.WriteLine(minute);
            int second = n % 60; //Количество секунд
            Console.WriteLine(second);

            //ЗАДАНИЕ НОМРЕ 15

            int shirina = 543;
            int dlina = 130;
            int S1 = shirina * dlina; //Площадь прямоугольника
            int S2 = dlina * dlina; //Площадь квадрата
            int number = S1 / S2;
            Console.WriteLine(number);

            //ЗАДАНИЕ НОМЕР 16

            Console.Write("Введи трёхзначное число: ");
            int number = Convert.ToInt32(Console.ReadLine());
            int number3 = number % 10; // Выводим последнюю цифру
            int new_number = number / 10; // Выводим две первые цифры
            int result = number3 * 100 + new_number;
            Console.Write(result);

            //ЗАДАНИЕ НОМЕР 17

            Console.Write("Введи число n > 999: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int number_a = (n % 1000) / 100;
            int number_b = n / 1000;
            Console.WriteLine(number_a);
            Console.Write(number_b);

            //ЗАДАНИЕ НОМЕР 18

            Console.Write("Как тебя зовут? ");
            string name1 = Console.ReadLine();
            Console.Write(name1); // а)


            Console.Write("Как тебя зовут ? ");
            string name2 = Console.ReadLine();
            Console.Write("Привет" + " " + name2 + "!");//б)

            //ЗАДАНИЕ НОМЕР 19

            string hi = Console.ReadLine();
            Console.WriteLine("Как тебя зовут? ");
            string name = Console.ReadLine();
            Console.WriteLine("Привет" + " " + name + "!");
            string question1 = Console.ReadLine();// Знает ли консоль о тайной комнате?
            Console.WriteLine("Да");
            string question2 = Console.ReadLine(); // Может ли консоль рассказать?
            Console.WriteLine("Нет");
            Thread.Sleep(5000);
            Console.Write("но могу показать");
            Random run = new Random();
            Array colors = Enum.GetValues(typeof(ConsoleColor));
            Console.ForegroundColor = (ConsoleColor)colors.GetValue(run.Next(colors.Length));


            //ЗАДАНИЕ НОМЕР 20


            //a
            Random random_generator = new Random();
            string code = "";

            for (int i = 0; i < 12; i++)
            {
                code = code + random_generator.Next(0, 10);
            }

            Console.WriteLine("Сгенерированный код: " + code);

            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                int number2 = code[i] - '0';
                if (i % 2 == 0)
                    sum = sum + number2;
                else
                    sum = sum + number2 * 3;
            }

            int number1 = (10 - (sum % 10)) % 10;
            Console.Write("Контрольная цифра: " + number1);

            //b
            Console.Write("Введите 12 цифр: ");
            string code = Console.ReadLine();

            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                int number2 = code[i] - '0';
                if (i % 2 == 0)
                    sum = sum + number2;
                else
                    sum = sum + number2 * 3;
            }

            int number1 = (10 - (sum % 10)) % 10;
            Console.Write("Контрольная цифра: " + number1);













































        }




    }
}
