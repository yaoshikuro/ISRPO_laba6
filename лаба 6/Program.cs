////using System;

//int x = 5;
//int y = x / 0;
//Console.WriteLine($"Результат: {y}");
//Console.WriteLine("Конец программы");

//try
//{
//    int x = 5;
//    int y = x / 0;
//    Console.WriteLine(y);
//}
//catch
//{
//    Console.WriteLine("Возникло исключение!");
//}
//finally
//{
//    Console.WriteLine("Блок finally");
//}

//Console.WriteLine("Конец программы");

//try
//{
//    int x = Convert.ToInt32(Console.ReadLine());
//    int y = x / 0;
//    Console.WriteLine($"Результат: {y}");
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine($"Ошибка: {ex.Message}");
//}
//catch (FormatException ex)
//{
//    Console.WriteLine($"Ошибка: {ex.Message}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"Произошла ошибка: {ex.Message}");
//}

//Console.WriteLine("Конец программы");

//Console.Write("Введите первое число: ");
//double number1 = Convert.ToDouble(Console.ReadLine());

//Console.Write("Введите второе число: ");
//double number2 = Convert.ToDouble(Console.ReadLine());

//Console.Write("Введите операцию (+, -, *, /, ^):");
//string? op = Console.ReadLine();

//double result = 0;

//if (op == "+") result = number1 + number2;
//else if (op == "-") result = number1 - number2;
//else if (op == "*") result = number1 * number2;
//else if (op == "/") result = number1 / number2;
//else if (op == "^") result = Math.Pow (number1, number2);
//else Console.WriteLine("Неизвестная операция!");

//switch (op)
//{
//    case "+": result = number1 + number2; break;
//    case "-": result = number1 - number2; break;
//    case "*": result = number1 * number2; break;
//    case "/": result = number1 / number2; break;
//    case "^": result = Math.Pow(number1, number2); break;
//    default: Console.WriteLine("Неизвестная операция!"); return;
//}

//try
//{
//    switch (op)
//    {
//        case "+": result = number1 + number2; break;
//        case "-": result = number1 - number2; break;
//        case "*": result = number1 * number2; break;
//        case "/":
//            if (number2 == 0)
//                throw new DivideByZeroException("Нельзя делить на ноль!");
//            result = number1 / number2;
//            break;
//        case "^": result = Math.Pow(number1, number2); break;
//        default: Console.WriteLine("Неизвестная операция!"); return;
//    }
//}
//catch (FormatException)
//{
//    Console.WriteLine("Ошибка ввода! Введите корректные числа.");
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine($"Ошибка: {ex.Message}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
//}
//finally
//{
//    Console.WriteLine("Работа калькулятора завершена.");
//}

//int number = 12;
//Console.WriteLine(number.ToString());
//bool boolean = true;
//Console.WriteLine(boolean.ToString());
//DateTime now = DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.ToString());

//int age = int.Parse("27");
//DateTime birthday = DateTime.Parse("4 July 1980");
//Console.WriteLine($"I was born {age} years ago.");
//Console.WriteLine($"My birthday is {birthday}.");
//Console.WriteLine($"My birthday is {birthday:D}.");

//int count = int.Parse("abc");

//Console.Write("Какой максимальный балл по дисциплинам? ");
//string? input = Console.ReadLine();
//if (int.TryParse(input, out int count))
//{
//    Console.WriteLine($"Это {count} баллов.");
//}
//else
//{
//    Console.WriteLine("Некорректный ввод.");
//}

//Console.Write("Введите сумму: ");
//string? amount = Console.ReadLine();
//try
//{
//    decimal amountValue = decimal.Parse(amount);
//}
//catch (FormatException) when (amount.Contains("$"))
//{
//    Console.WriteLine("В суммах нельзя использовать знак доллара!");
//}
//catch (FormatException)
//{
//    Console.WriteLine("Суммы должны содержать только цифры!");
//}

//int x = int.MaxValue - 1;
//Console.WriteLine($"Initial value: {x}");
//x++;
//Console.WriteLine($"After incrementing: {x}");
//x++;
//Console.WriteLine($"After incrementing: {x}");
//x++;
//Console.WriteLine($"After incrementing: {x}");

//checked
//{
//    int x = int.MaxValue - 1;
//    Console.WriteLine($"Initial value: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//}

//try
//{
//    checked
//    {
//        int x = int.MaxValue - 1;
//        Console.WriteLine($"Initial value: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//    }
//}
//catch (OverflowException)
//{
//    Console.WriteLine("The code overflowed but I caught the exception.");
//}

//static double Add(double a, double b)
//{
//    return a * b;
//}

//double a = 4.5;
//double b = 2.5;
//double answer = Add(a, b);
//Console.WriteLine($"{a} + {b} = {answer}");
//Console.WriteLine("Нажмите ENTER чтобы продолжить.");
//Console.ReadLine();

//zadanie 1
//int n = 0;
//do
//{
//    Console.Write("Если хотите выйти напишите 'exit' или нажмите Enter для продолжения: ");
//    string exit = Console.ReadLine();
//    if (exit == "exit")
//    {
//        n++;
//        break;
//    }

//    Console.Write("Введите первое число: ");
//    double number1 = Convert.ToDouble(Console.ReadLine());

//    Console.Write("Введите второе число: ");
//    double number2 = Convert.ToDouble(Console.ReadLine());

//    Console.Write("Введите операцию (+, -, *, /, ^):");
//    string? op = Console.ReadLine();

//    double result = 0;
//    static double plus(double a, double b)
//    {
//        return a + b;
//    }
//    static double minus(double a, double b)
//    {
//        return a - b;
//    }
//    static double del(double a, double b)
//    {
//        if (b == 0)
//        {
//            throw new DivideByZeroException("Нельзя делить на ноль!");
//        }
//        return a / b;
//    }
//    static double umn(double a, double b)
//    {
//        return a * b;
//    }
//    static double step(double a, double b)
//    {
//        return Math.Pow(a, b);
//    }

//    try
//    {
//        switch (op)
//        {
//            case "+": result = plus(number1,number2); break;
//            case "-": result = minus(number1,number2); break;
//            case "^": result = step(number1, number2); break; 
//            case "/": result = del(number1,number2); break;
//            default: Console.WriteLine("Неизвестная операция!"); return;
//        }
//    }
//    catch (FormatException)
//    {
//        Console.WriteLine("Ошибка ввода! Введите корректные числа.");
//    }
//    catch (DivideByZeroException ex)
//    {
//        Console.WriteLine($"Ошибка: {ex.Message}");
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
//    }
//    finally
//    {
//        Console.WriteLine("Работа калькулятора завершена.");
//    }
//    Console.WriteLine(result);
//} while (n < 1);

//zadanie 3
//Console.Write("Введите делимое: ");
//double delimoe = Convert.ToDouble(Console.ReadLine());
//int f = 0;
//Console.Write("Введите делитель: ");
//double delitel = Convert.ToDouble(Console.ReadLine());
//if (delitel == 0)
//{
//    do
//    {
//        Console.Write("На ноль делить нельзя. Повторите ввод делителя: ");
//        int rt = Convert.ToInt32(Console.ReadLine());
//        if (rt > 0)
//        {
//            f++;
//            Console.WriteLine(delimoe / rt);
//        }
//    } while (f < 1);
//}

//zadanie 4 
//while (true)
//{
//    try
//    {
//        Console.Write("введите первое целое число: ");
//        int n = Convert.ToInt32(Console.ReadLine());
//        Console.Write("введите второе целое число: ");
//        int c = Convert.ToInt32(Console.ReadLine());
//        Console.WriteLine("успех!!!");
//        break;
        
//    }
//    catch 
//    {
//        Console.WriteLine("Введи число, целое!!");
//    }
//}

//zaaddanie 5









