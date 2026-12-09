//*******************************************************************************************************************
//* Практическая_16                                                                                                 *
//* Выполнила: Абдурахманова Х.Р., группа 2ИСП                                                                      *
//* Задание: Политическая организация страны.                                                                       *
//*******************************************************************************************************************
using System;
using System.Runtime.Remoting.Messaging;
using System.Text.RegularExpressions;

namespace Pr_16
{
    internal class Program
    {
        
        class Politic //класс 
        {
            public string countryName { get; set; } = "Лалаленд";//название страны

            public string magazineName { get; set; } = "ПроПолитику";//название газеты

            public ushort publicationDate { get; set; } = 1990;//дата публикации материала
            public string group { get; set; } = "Дарки"; //партия

            public uint populationThen { get; set; } = 100; //количество последователей на момент публикации

            public uint populationNow { get; set; } = 35; //количество последователей сейчас

            public bool vote { get; set; } = true; //проголосуете ли вы за эту партию

            public Politic(string countryName, string magazineName, ushort publicationDate, string group, uint populationThen, uint populationNow, bool vote)
            {
                this.countryName = countryName;
                this.magazineName = magazineName;
                this.publicationDate = publicationDate;
                this.group = group;
                this.populationThen = populationThen;
                this.populationNow = populationNow;
                this.vote = vote;
            }

            uint Difference() //расчет разницы 
            {
                uint difference = populationThen - populationNow;
                return difference;
            }

            double DifferenceInPercentages() //расчет разницы в процентах
            {
                double differenceinpercentages = (populationNow * 100) / populationThen;
                return differenceinpercentages;
                    //Math.Round(differenceinpercentages, 5);
            }
            
            public void InputInfo(string nameOfCountry, string nameOfMagazine, ushort dateOfPublication, string groupName, uint firstPopulation, uint secondPopulation, bool yesOrNo) //метод для изменения данных
            {
                countryName = nameOfCountry;
                magazineName = nameOfMagazine;
                publicationDate = dateOfPublication;
                group = groupName;
                populationThen = firstPopulation;
                populationNow = secondPopulation;
                vote = yesOrNo;
            }

            public void PrintInfo() //метод для вывода информации
            {
                Console.WriteLine($"В {publicationDate} году в стране {countryName} в газете {magazineName} " +
                    $"была опубликована компрометирующая статья о партии {group}. Количество жителей страны, проголосовавших за эту партию в {publicationDate - 1} году " +
                    $"составляло {populationThen} человек. В этом году количество проголосовавших составляет {populationNow} человек. ");
                if (populationThen == 0 && populationNow == 0) 
                    Console.WriteLine("Видимо, и без статьи партия была никому неинтересна((");
                else (populationThen == 0 && populationNow != 0) Console.WriteLine("Кажись, статья им только помогла");
                //Что меньше, чем в { publicationDate - 1}
                на { Difference()}
                человек и составляет { DifferenceInPercentages()}
                процентов " +
                    $"от количества людей, проголосовавших в первый раз.");
            }
        }

        static void HandleError(Exception ex) //вывод сообщения об ошибке
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ошибка: " + ex.Message);
            Console.ForegroundColor = ConsoleColor.Blue;
        }
        static void FormatErrorMessage() //вывод сообщения об ошибке при вводе значения если формат значения не соответсвует требуемуму
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ошибка!");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Попробуйте еще раз: ");
        }

        static string StringInput(string str) //метод для корректного ввода строки 
        {
            while (String.IsNullOrWhiteSpace(str))  
            {
                FormatErrorMessage();
                str = Console.ReadLine();
            }
            return str;
        }
        static void Main(string[] args)
        {
            try
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Здравствуйте! ");
                string repeatAnswer = "да";
                ushort dateOfPublication;
                uint firstPopulation;
                uint secondPopulation;
                bool yesOrNo;
                do
                {
                    //пользователь вводит данные
                    Console.WriteLine("Пожалуйста, введите данные: ");
                    Console.Write("\tНазвание страны: ");
                    string nameOfCountry = StringInput(Console.ReadLine());
                    Console.Write("\tНазвание СМИ, в котором была опубликована статья: ");
                    string nameOfMagazine = StringInput(Console.ReadLine());
                    Console.Write("\tНазвание партии: ");
                    string groupName = StringInput(Console.ReadLine());
                    Console.Write("\tГод публикации: ");
                    while (!ushort.TryParse(Console.ReadLine(), out dateOfPublication) || dateOfPublication > 2026 || dateOfPublication < 1900)
                    {
                        FormatErrorMessage();
                    }
                    Console.Write("\tКоличество проголосовавших до публикации статьи: ");
                    while (!uint.TryParse(Console.ReadLine(), out firstPopulation))
                    {
                        FormatErrorMessage();
                    }
                    Console.Write("\tКоличество проголосовавших на последних выборах: ");
                    while (!uint.TryParse(Console.ReadLine(), out secondPopulation) || secondPopulation < firstPopulation)
                    {
                        FormatErrorMessage();
                        Console.WriteLine("Подсказка: статья была настолько ужасающей, что количество проголосовавших УМЕНЬШИЛОСЬ");
                    }
                    Console.Write("\tВы проголосовали за эту партию? Введите да/нет: ");
                    string voteInput = StringInput(Console.ReadLine());
                    voteInput = voteInput.ToLower();
                    while ((voteInput != "да") && (voteInput != "нет"))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Неподходящее значение!");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write("Попробуйте еще раз: ");
                        voteInput = StringInput(Console.ReadLine());
                        voteInput = voteInput.ToLower();
                    }
                    if (voteInput == "да")
                    {
                        yesOrNo = true;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\tПравильный выбор!");
                        Console.ForegroundColor = ConsoleColor.Blue;
                    }
                    else
                    {
                        yesOrNo = false;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\tАй-ай-ай!");
                        Console.ForegroundColor = ConsoleColor.Blue;
                    }

                    Politic firstTry = new Politic(nameOfCountry, nameOfMagazine, dateOfPublication, groupName, firstPopulation, secondPopulation, yesOrNo); 
                    firstTry.PrintInfo(); //вывод информации
                    Console.WriteLine("Введите 'да' если хотите повторить программу, иначе - 'нет'. "); //многократное выполнение программы
                    repeatAnswer = StringInput(Console.ReadLine());
                    repeatAnswer = repeatAnswer.ToLower();

                    while ((repeatAnswer != "да") && (repeatAnswer != "нет"))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Неподходящее значение!");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write("Попробуйте еще раз: ");
                        repeatAnswer = StringInput(Console.ReadLine());
                        repeatAnswer = repeatAnswer.ToLower();
                    }
                    if (repeatAnswer == "нет") Console.Write("До свидания! Нажмите любую клавишу, чтобы выйти из программы.");
                    else if (repeatAnswer == "да") Console.Clear();
                }
                while (repeatAnswer == "да");
                Console.ReadKey();
            }
            //ошибки
            catch (FormatException fex)
            {
                HandleError(fex);
            }
            catch (StackOverflowException sofex)
            {
                HandleError(sofex);
            }
            catch (IndexOutOfRangeException ioorex)
            {
                HandleError(ioorex);
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }
    }
}
