using System;
namespace console_algoryhm;

class Two_array_Compare
{
    public static int n = 0;
    private static void InputArray(int[] aA, int nA)
    {
        for (int i = 0; i < nA; i++)
        {
            aA[i] = int.Parse(Console.ReadLine()!);
        }
    }
    public static bool Equal()
    {
        Console.WriteLine("nhập vào giá trị của mảng một: ");
        n = int.Parse(Console.ReadLine()!);
        int[] a = new int[n];
        InputArray(a, n);
        Console.WriteLine("nhập vào giá trị của mảng hai: ");
        n = int.Parse(Console.ReadLine()!);
        int[] b = new int[n];
        InputArray(b, n);
        if (a.Length != b.Length)
        {
            Console.WriteLine("không đủ điều kiện!!");
            return false;
        }
        else
        {
            for (int i = 0; i < n; i++)
            {
                if (a[i] != b[i])
                {
                    Console.WriteLine("không đủ điều kiện!!");
                    return false;
                }
            }
            return true;
        }
    }
}