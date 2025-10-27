using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DraftForLab2
{
    class Program
    {
        static void DoBlock_1_1()
        {
            // Дана послідовність з n цілих чисел. Визначити, яких чисел в цій послідовності більше:додатних чи від’ємних.
            int n = int.Parse(Console.ReadLine());
            int dodat=0;
            int videm = 0;
            for (int i = 0; i < n; i++)
            {
                int chislo = int.Parse(Console.ReadLine());
                if (chislo >0)
                {
                    dodat++;
                }
                if (chislo <0)
                {
                    videm++;
                }
            }
            string result = dodat > videm ? "Додатніх більше" : "Від'ємних більше";
            if (dodat == videm)
                result = "Кількість додатніх та від'ємних однакова";
            Console.WriteLine(result);
        }

        static void DoBlock_1_2()
        {
            // Дана послідовність з n цілих чисел. Визначити, яких чисел в цій послідовності більше:додатних чи від’ємних.
            int n = int.Parse(Console.ReadLine());
            int dodat = 0;
            int videm = 0;
            int i = 0;
            while (i<n)
            {
                int chislo = int.Parse(Console.ReadLine());
                if (chislo > 0)
                {
                    dodat++;
                }
                if (chislo <0)
                {
                    videm++;
                }
                i++;
            }
            string result = dodat > videm ? "Додатніх більше" : "Від'ємних більше";
            if (dodat == videm)
                result = "Кількість додатніх та від'ємних однакова";
            Console.WriteLine(result);
        }

        static void DoBlock_1_3()
        {
            // Дана послідовність з n цілих чисел. Визначити, яких чисел в цій послідовності більше:додатних чи від’ємних.
            int n = int.Parse(Console.ReadLine());
            int dodat = 0;
            int videm = 0;
            int i = 0;
            if (n == 0)
            { }
            else
            {
                do
                {
                    int chislo = int.Parse(Console.ReadLine());
                    if (chislo > 0)
                    {
                        dodat++;
                    }
                    if (chislo < 0)
                    {
                        videm++;
                    }
                    i++;
                } while (i < n);
            }            
            string result = dodat > videm ? "Додатніх більше" : "Від'ємних більше";
            if (dodat == videm)
                result = "Кількість додатніх та від'ємних однакова";
            Console.WriteLine(result);
        }

        static void DoBlock_2_1()
        {
            //Дана послідовність цілих чисел, за якою слідує 0. Знайти суму елементів з парними номерами з цієї послідовності.
            int result = 0;
            /*int perevirkinec = int.Parse(Console.ReadLine());

            for (int i = 0; perevirkinec != 0;)
            {
                perevirkinec = int.Parse(Console.ReadLine());
                if (i % 2 == 0)
                {
                    result += perevirkinec;
                }
                i++;
            }*/
            for (int i = 1; ; i++)
            {
                int chislo = int.Parse(Console.ReadLine());
                if (chislo == 0)
                {
                    break;
                }
                if (i % 2 == 0)
                {  
                    result+=chislo; 
                }
            }

            Console.WriteLine("Сума елементів з парними номерами з цієї послідовності: " + result);
        }

        static void DoBlock_2_2()
        {
            //Дана послідовність цілих чисел, за якою слідує 0. Знайти суму елементів з парними номерами з цієї послідовності.
            int perevirkinec =int.Parse(Console.ReadLine());
            int i = 1;
            int result = 0;
            while (perevirkinec != 0)
            {
                perevirkinec = int.Parse(Console.ReadLine());
                if (i % 2 == 0)
                {
                    result += perevirkinec;
                }
                i++;
            }
            Console.WriteLine("Сума елементів з парними номерами з цієї послідовності: "+result);            
        }
        static void DoBlock_2_3()
        {
            //Дана послідовність цілих чисел, за якою слідує 0. Знайти суму елементів з парними номерами з цієї послідовності.            
            int perevirkinec1;
            int result = 0;
            int i = 1;
            do {
                perevirkinec1 = int.Parse(Console.ReadLine());
                if (i % 2 == 0)
                {
                    result += perevirkinec1;
                }
                i++;
            } while (perevirkinec1 != 0);
            Console.WriteLine("Сума елементів з парними номерами з цієї послідовності: " + result);
        }

        static void DoBlock_3_1()
        {
            //P = a ⋅(a + 1)⋅.....⋅(a + n − 1).
            int n=int.Parse(Console.ReadLine());
            int a=int.Parse(Console.ReadLine());
            int result = 1;
            for (int i = 0; i < n; i++)
                {
                    result *= (a+i);
                }
            Console.WriteLine(result);
        }

        static void DoBlock_3_2()
        {
            //P = a ⋅(a + 1)⋅.....⋅(a + n − 1) .
            int n = int.Parse(Console.ReadLine());
            int a = int.Parse(Console.ReadLine());
            int result = 1;
            int i = 0;
            while (i<n)
                {
                    result *= (a+i);
                    i++;
                }
            Console.WriteLine(result);
        }
        static void DoBlock_3_3()
        {
            //P = a ⋅(a + 1)⋅.....⋅(a + n − 1) .
            int n = int.Parse(Console.ReadLine());
            int a = int.Parse(Console.ReadLine());
            int result = 1;
            int i = 0;
            do
                {
                    result *= (a+i);
                    i++;
                } while (i < n);
            Console.WriteLine(result);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string choice;
            do
            {
                Console.WriteLine("Для виконання блоку 1 (варіант ..., for) введіть 1_1");
                Console.WriteLine("Для виконання блоку 1 (варіант ..., while) введіть 1_2");
                Console.WriteLine("Для виконання блоку 1 (варіант ..., do while) введіть 1_3");
                Console.WriteLine("Для виконання блоку 2 (варіант ..., for) введіть 2_1");
                Console.WriteLine("Для виконання блоку 2 (варіант ..., while) введіть 2_2");
                Console.WriteLine("Для виконання блоку 2 (варіант ..., do while) введіть 2_3");
                Console.WriteLine("Для виконання блоку 3 (варіант ..., for) введіть 3_1");
                Console.WriteLine("Для виконання блоку 3 (варіант ..., while) введіть 3_2");
                Console.WriteLine("Для виконання блоку 3 (варіант ..., do while) введіть 3_3");
                Console.WriteLine("Для виходу з програми введіть 0");
                choice =Console.ReadLine();
                switch (choice)
                {
                    case "1_1":
                        Console.WriteLine("Виконую блок 1_1");
                        DoBlock_1_1();
                        break;
                    case "1_2":
                        Console.WriteLine("Виконую блок 1_2");
                        DoBlock_1_2();
                        break;
                    case "1_3":
                        Console.WriteLine("Виконую блок 1_3");
                        DoBlock_1_3();
                        break;
                    case "2_1":
                        Console.WriteLine("Виконую блок 2_1");
                        DoBlock_2_1();
                        break;
                    case "2_2":
                        Console.WriteLine("Виконую блок 2_2");
                        DoBlock_2_2();
                        break;
                    case "2_3":
                        Console.WriteLine("Виконую блок 2_3");
                        DoBlock_2_3();
                        break;
                    case "3_1":
                        Console.WriteLine("Виконую блок 3_1");
                        DoBlock_3_1();
                        break;
                    case "3_2":
                        Console.WriteLine("Виконую блок 3_2");
                        DoBlock_3_2();
                        break;
                    case "3_3":
                        Console.WriteLine("Виконую блок 3_3");
                        DoBlock_3_3();
                        break;
                    case "0":
                        Console.WriteLine("Зараз завершимо, тільки натисніть будь ласка ще раз Enter");
                        Console.ReadLine();
                        break;
                    default:
                        Console.WriteLine("Команда ``{0}'' не розпізнана. Зробіть, будь ласка, вибір із 1_1, 1_2, 1_3, 2_1, 2_2, 2_3, 3_1, 3_2, 3_3, 0.", choice);
                        break;
                }
            } while (choice != "0");
        }
    }
}
