using System;

class Program
{
    static void Main()
    {
        Console.Write("n değerini girin: ");
        int n = Convert.ToInt32(Console.ReadLine());

        Yazdir(n);
    }

    static void Yazdir(int n)
    {
        
        if (n == 0)
            return;

        
        Yazdir(n - 1);

        
        Console.WriteLine(n);
    }
}