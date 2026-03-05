using System;

namespace Ravshanov
{
    internal class Program
    {
        /// <summary>
        /// Настраивает цвет и обводку текста в консоли, принемает сгенерированное число, запускает программу
        /// </summary>
        /// <param name="secretNumber"> Загаданное число которое нужно угадать (от 1 до 100) </param>
        /// <returns> Сообщение с запросом о вводе числа в определенном диапазоне </returns>
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.WriteLine("Введите число от 1 до 100");
            int secretNumber = GenRndNum();
            BigLitWin(secretNumber);

        }

        /// <summary>
        /// Генерируется случайное число от 1 доо 101   
        /// </summary>
        /// <returns> Случайное число в диапазоне от 1 до 101 </returns>
        static int GenRndNum()
        {
            Random rnd = new Random();
            return rnd.Next(1, 101);
        }
        /// <summary>
        /// Проверяет правильность набранных чисел
        /// </summary>
        /// <param name="userNum"> Число набранное с клавиатуры в диапазоне от 1 до 100 </param>
        /// <returns> В случае неправельнного ввода данных сообщение об некорректном вводе числа </returns>
        static int CheckNum(int userNum)
        {
            for (int i = 0; i < 3; i++)
            {
                if (!int.TryParse(Console.ReadLine(), out userNum) || userNum > 100 || userNum < -1)
                    Console.WriteLine("Некорректный ввод числа");

                else break;
                if (i == 2)
                {
                    Console.WriteLine("Ты тупой");
                    Environment.Exit(0);
                }

            }
            return userNum;
        }
        /// <summary>
        /// Сравнивает введенное с клавиатуры число со случайно сгенерированным
        /// </summary>
        /// <param name="secretNumber">Случайно сгенерированное число</param>
        /// <param name="checkNum">Проверенное число введенное с клавиатуры</param>
        /// <returns>Сообщение что введеное число больше/меньше либо о том что вы угадали</returns>
        static int BigLitWin(int secretNumber)
        {

            while (true)
            {

                int check = CheckNum(secretNumber);



                if (check < secretNumber)
                    Console.WriteLine("Ваша цифра больше");
                else if (check > secretNumber)
                    Console.WriteLine("Ваша цифра меньше");
                else
                {
                    Console.WriteLine("Вы победили");
                    break;
                }

            }
            return secretNumber;
        }
    }
}