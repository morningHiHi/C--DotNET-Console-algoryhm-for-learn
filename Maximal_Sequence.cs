using System;
namespace console_algoryhm;

class Maximal_Sequence
{
    public static int n = 0;
    private static void InputArray(int[] aA, int nA)
    {
        for (int i = 0; i < nA; i++)
        {
            Console.WriteLine($"nhap vao phan thu {i}");
            aA[i] = int.Parse(Console.ReadLine()!);
        }
    }
    public static void FindMaximal()
    {
        Console.WriteLine("Nhập vào kích tước của mảng! ");
        n = int.Parse(Console.ReadLine()!);
        int[] a = new int[n];
        InputArray(a, n);
        //int[] aSub = new int[n - 1];
        int subLen = 0;
        int start = 0;
        int end = 0;
        int startM = 0;
        int endM = 0;
        for (int i = 0; i < n-1; i++)
        {
            //if (i == n - 1) break;
            if (a[i] == a[i + 1])
            {
                start = i;
                int j = i;
                int temp = a[j];
                while (a[j] == temp )
                {
                    j++;
                    if (j == n - 1) break;
                }
                end = j;
                i = j;
                subLen = end - start + 1;
                if (subLen > (endM - startM + 1))
                {
                    startM = start;
                    endM = end;
                }
                continue;
            }
            //else continue;
        }

        for (int i = startM; i <= endM; i++)
        {
            Console.WriteLine($"{a[i]}");
        }
    }
}