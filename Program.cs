//**********************************************************************
//* Практичсекая работа № 16                                           *
//* Выполнила: Трухина Е.Д., группа 2ИСП                               *
//* Задание: Разработка класса: объявление,создание экземпляров класса.*
//**********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR_16
{
    internal class Program
    {
        class FairytailCountry
        {
            string name;         
            double area;
            int villages;
            int villagers;
            bool visa;
            string currency;
            public string Name
            {
                get { return name; }
                set { name = value; }
            }
            public double Area
            {
                get { return area; }
                set { area = value; }
            }
            public int Villages
            {
                get { return villages; }
                set { villages = value; }
            }
            public int Villagers
            {
                get { return villagers; }
                set { villagers = value; }
            }
            public bool Visa
            {
                get { return visa; }
                set { visa = value; }
            }
            public string Currency
            {
                get { return currency; }
                set { currency = value; }
            }
            public FairytailCountry(string name, double area, int villages, int villagers, bool visa, string currency)
            {
                Name = name;
                Area = area;
                Villages = villages;
                Villagers = villagers;
                Visa = visa;
                Currency = currency;
            }
            public double Density()
            {
                double density = Math.Round((double)villagers / area, 3);
                return density;
            }
            public void InputInfo(string _name, double _area, int _villages, int _villagers, bool _visa, string _currency)
            {
                Name = _name;
                Area = _area;
                Villages = _villages;
                Villagers = _villagers;
                Visa = _visa;
                Currency = _currency;
            }
            public void PrintInfo()
            {
                Console.WriteLine($"Название: {Name}\nПлощадь: {Area}\nДеревни: {Villages}\nЖители: {Villagers}\nВиза: {Visa}\nВалюта: {Currency}");
            }
        }
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка: {ex.Message}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.Title = "Практическая работа 13";

            Console.WriteLine("Здравствуй!");

            bool continueProgram = true;
            while (continueProgram)
            {
                try
                {
                    Console.WriteLine("\nСоздание сказочной страны");
                    FairytailCountry country = new FairytailCountry("", 0, 0, 0, false, "");

                    Console.WriteLine("---Введите данные о стране---");

                    Console.Write("Название: ");
                    string name = Console.ReadLine();

                    Console.Write("Площадь: ");
                    double area = Double.Parse(Console.ReadLine());

                    Console.Write("Деревни: ");
                    int villages = Int32.Parse(Console.ReadLine());

                    Console.Write("Жители: ");
                    int villagers = Int32.Parse(Console.ReadLine());

                    Console.Write("Виза(true/false): ");
                    bool visa = Boolean.Parse(Console.ReadLine());
                    Console.Write("Валюта: ");
                    string currency = Console.ReadLine();

                    country.InputInfo(name, area, villages, villagers, visa, currency);

                    Console.WriteLine("\nИнформация о стране:");
                    country.PrintInfo();
                    Console.WriteLine($"Плотность населения: {country.Density()} чел./км^2");

                    bool answerA = false;

                    while (!answerA)
                    {
                        Console.Write("\nХотите создать еще одну страну? (да/нет): ");
                        string answer = Console.ReadLine();

                        if (answer == null) answer = "";

                        if (answer.ToLower() == "да")
                        {
                            answerA = true;
                            Console.Clear();
                        }
                        else if (answer.ToLower() == "нет")
                        {
                            answerA = true;
                            continueProgram = false;
                            Console.WriteLine("Выход из программы. До свидания!");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Ошибка: введите \"да\" или \"нет\".");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                    }
                }
                catch (FormatException ex)
                {
                    HandleError(ex);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Пожалуйста, проверьте формат введенных данных.\n");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch (DivideByZeroException ex)
                {
                    HandleError(ex);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Площадь страны не может быть равна нулю.\n");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
                Console.ReadKey();
            }
        }
    }
}
