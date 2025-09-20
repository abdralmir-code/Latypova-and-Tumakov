using System;


namespace Tumakov
{

    class homework11
    {
        static void Main()
        {
            //ЗАДАНИЕ НОМЕР 1
            string question = "Как тебя зовут?";
            Console.WriteLine(question);
            string name = Console.ReadLine();
            string answer = "Привет" + " " + name + "!";
            Console.WriteLine(answer);

            //ЗАДАНИЕ НОМЕР 2
            double number1 = Convert.ToInt32(Console.ReadLine());
            double number2 = Convert.ToInt32(Console.ReadLine());
            try
            {
                Console.WriteLine(number1 / number2);
            }
            catch
            {
                Console.WriteLine("На ноль делить нельзя");
            }


            //ЗАДАНИЕ НОМЕР 3
            char word = Console.ReadKey().KeyChar;
            Console.WriteLine();
            char word1 = Convert.ToChar(word + 1);
            Console.Write(word1);

            //ЗАДАНИЕ НОМЕР 4
            double a = Convert.ToDouble(Console.ReadLine());
            double b = Convert.ToDouble(Console.ReadLine());
            double c = Convert.ToDouble(Console.ReadLine());
            double D = (b * b) - 4 * a * c;
            double pod = Math.Sqrt(D);
            double x1 = (-b + pod) / (2 * a);
            double x2 = (-b - pod) / (2 * a);
            double x0 = (-b) / (2 * a);
            if (D < 0)
            {
                Console.WriteLine("Нет вещественных корней");
            }
            else if (D > 0)
            {
                Console.WriteLine(x1);
                Console.WriteLine(x2);

            }
            else if (D == 0)
            {
                Console.WriteLine(x0);

            }








        }


    }
}
