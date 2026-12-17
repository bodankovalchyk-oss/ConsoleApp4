
using System;

class Program
{
    static void Main()
    {
        Freezer[] freezers = new Freezer[5];

        freezers[0] = new Freezer();
        freezers[1] = new Freezer("Samsung", 300, -18);
        freezers[2] = new Freezer("LG", 250, -20, true);
        freezers[3] = new Freezer("Bosch", 350, -22, true, 15000);
        freezers[4] = new Freezer("Beko", 200, -18, false, 10000);

        foreach (Freezer freezer in freezers)
        {
            Console.WriteLine(freezer);
            Console.WriteLine("-------------------------");
        }
    }
}

public partial class Freezer
{
    private string name;
    private int volume;
    private int temperature;
    private bool noFrost;
    private double price;

    private static int count;
    private static string type;

    static Freezer()
    {
        count = 0;
        type = "Морозильна камера";
    }

    public Freezer()
    {
        name = "Samsung";
        volume = 200;
        temperature = -18;
        noFrost = false;
        price = 10000;
        count++;
    }

    public Freezer(string name, int volume, int temperature)
        : this(name, volume, temperature, false, 10000)
    {
    }

    public Freezer(string name, int volume, int temperature, bool noFrost)
        : this(name, volume, temperature, noFrost, 12000)
    {
    }

    public Freezer(string name, int volume, int temperature, bool noFrost, double price)
    {
        this.name = name;
        this.volume = volume;
        this.temperature = temperature;
        this.noFrost = noFrost;
        this.price = price;
        count++;
    }
}

public partial class Freezer
{
    public override string ToString()
    {
        return "Тип: " + type +
               "\nВиробник: " + name +
               "\nОб'єм: " + volume + " л" +
               "\nТемпература: " + temperature + " °C" +
               "\nNo Frost: " + (noFrost ? "Так" : "Ні") +
               "\nЦіна: " + price + " грн" +
               "\nСтворено об'єктів: " + count;
    }
}
