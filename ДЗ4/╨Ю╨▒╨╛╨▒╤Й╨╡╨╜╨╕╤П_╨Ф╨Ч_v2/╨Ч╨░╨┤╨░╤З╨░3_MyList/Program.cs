namespace Задача3;

internal class Program
{
    private static void Print(MyList<int> list)
    {
        for (int i = 0; i < list.Size; i++)
            Console.Write(list[i] + " ");

        Console.WriteLine($"(Size = {list.Size}, Capacity = {list.Capacity})");
    }

    private static void Main()
    {
        var list = new MyList<int>();
        Print(list);

        for (int i = 1; i <= 6; i++)
            list.Add(i * 10);

        Print(list);

        list.Erase(0);
        Print(list);

        list.Capacity = 20;
        Print(list);

        list[1] = 777;
        Print(list);
    }
}
