using System;
namespace console_algoryhm;

class Lexicographic_Order_Array
{
    public static int n = 0;
    private static void InputArray(char[] aC, int aN)
    {
        Console.WriteLine("nhập vào từng chữ cái một!!");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"nhập phần tử thứ{i} : ");
            aC[i] = char.Parse(Console.ReadLine()!);
        }
    }
    public static void CheckArrayChar()
    {
        n = int.Parse(Console.ReadLine()!);
        Console.WriteLine("nhập vào kích thước của mảng ký tự đầu tiên ");
        char[] aCh = new char[n];
        InputArray(aCh, n);
        Console.WriteLine("nhập vào kích thước của mảng ký tự thứ hai ");
        n = int.Parse(Console.ReadLine()!);
        char[] bCh = new char[n];
        InputArray(bCh, n);

        for (int i = 0; i < n; i++)
        {
            if (aCh[i] == bCh[i])
            {
                continue;
            }
            else if (aCh[i] < bCh[i])
            {
                Console.WriteLine("chuỗi đầu tiên bé hơn chuỗi thứ hai!!");
                break;
            }
            else
            {
                Console.WriteLine("chuỗi đầu tiên lớn hơn chuỗi thứ hai!!");
                break;
            }
        }
    }
}