using System;

public abstract class Beverage
{
    public void PrepareBeverage()
    {
        BoilWater();
        Brew();
        PourInCup();
        if (CustomerWantsCondiments())
        {
            AddCondiments();
        }
    }

    protected abstract void Brew();
    protected abstract void AddCondiments();

    private void BoilWater()
    {
        Console.WriteLine("Кипятим воду");
    }

    private void PourInCup()
    {
        Console.WriteLine("Наливаем в чашку");
    }

    protected virtual bool CustomerWantsCondiments()
    {
        return true;
    }
}

public class Tea : Beverage
{
    protected override void Brew()
    {
        Console.WriteLine("Завариваем чай");
    }

    protected override void AddCondiments()
    {
        Console.WriteLine("Добавляем лимон");
    }
}

public class Coffee : Beverage
{
    protected override void Brew()
    {
        Console.WriteLine("Завариваем кофе");
    }

    protected override void AddCondiments()
    {
        Console.WriteLine("Добавляем сахар и молоко");
    }

    protected override bool CustomerWantsCondiments()
    {
        while (true)
        {
            Console.Write("Хотите добавить сахар и молоко? (yes/no): ");
            string answer = Console.ReadLine()?.ToLower();
            if (answer == "yes")
            {
                return true;
            }
            if (answer == "no")
            {
                return false;
            }
            Console.WriteLine("Некорректный ввод. Пожалуйста, введите 'yes' или 'no'.");
        }
    }
}

public class HotChocolate : Beverage
{
    protected override void Brew()
    {
        Console.WriteLine("Растапливаем шоколад в молоке");
    }

    protected override void AddCondiments()
    {
        Console.WriteLine("Добавляем зефир");
    }
}

public class BeverageDemo
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Готовим чай ---");
        Beverage tea = new Tea();
        tea.PrepareBeverage();

        Console.WriteLine("\n--- Готовим кофе ---");
        Beverage coffee = new Coffee();
        coffee.PrepareBeverage();

        Console.WriteLine("\n--- Готовим горячий шоколад ---");
        Beverage hotChocolate = new HotChocolate();
        hotChocolate.PrepareBeverage();
    }
}