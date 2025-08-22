using System;
//namespace TourOfCsharp;

class Another_algoryhm
{
    public static void First()
    {
        Console.WriteLine("xin chao, tôi là Thạc Sáng !!");
        int a = int.Parse(Console.ReadLine()!);
        int b = int.Parse(Console.ReadLine()!);
        if (a == b) { Console.WriteLine("hai so bang nhau"); }
        else Console.WriteLine("Số đầu không bằng số cuối vui lòng thử lại sau !!.");
        int n = int.Parse(Console.ReadLine()!);
        int[] a1 = new int[n];

        for (int i = 0; i < n; i++)
        {
            a1[i] = int.Parse(Console.ReadLine()!);
        }
        int max = a1[0];
        for (int i = 0; i < n; i++)
        {
            if (max < a1[i]) max = a1[i];
        }
        Console.WriteLine($"result: {max}");
        int min = 0;
        Console.WriteLine("result : {0} {1} ", max,min);
    }
    
}