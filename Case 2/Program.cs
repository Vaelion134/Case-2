using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        string username = "";
        string password = "";

    START:

        Console.Clear();
        Console.WriteLine("=== СИСТЕМА РЕГИСТРАЦИИ ===");

        Console.Write("Придумайте логин: ");
        username = Console.ReadLine();

        Console.Write("Придумайте пароль: ");
        password = Console.ReadLine();

        if (username == "" || password == "")
        {
            Console.WriteLine("\nОшибка: логин и пароль не могут быть пустыми!");
            Console.WriteLine("Нажмите Enter для повторной регистрации...");
            Console.ReadLine();
            goto START;
        }

        Console.WriteLine("\nРегистрация успешна!");
        Console.WriteLine("Нажмите Enter для перехода к авторизации...");
        Console.ReadLine();


        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== АВТОРИЗАЦИЯ ===");

            Console.Write("Введите логин: ");
            string loginInput = Console.ReadLine();

            Console.Write("Введите пароль: ");
            string passwordInput = Console.ReadLine();

            if (loginInput == username && passwordInput == password)
            {
                Console.WriteLine("\nДобро пожаловать, системный администратор!");
                break;
            }
            else
            {
                Console.WriteLine("\nОшибка: неверный логин или пароль!");

                Console.WriteLine("\n1 - Попробовать снова");
                Console.WriteLine("2 - Вернуться к регистрации");

                string choice = Console.ReadLine();

                if (choice == "2")
                {
                    goto START;
                }
            }
        }

        Console.WriteLine("\nНажмите Enter для выхода...");
        Console.ReadLine();
    }
}
