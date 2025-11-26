using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Neçe eded daxil edeceksiniz?");
        int num = int.Parse(Console.ReadLine());

        int[] arr = new int[num];

        for (int i = 0; i < num; i++)
        {
            Console.Write("Massive bir eded daxil edin: ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];
        }
        Console.WriteLine("Cem: " + sum);

        Array.Sort(arr);
        Console.WriteLine("Sıralanmış massiv: " + string.Join(", ", arr));

        Array.Reverse(arr);
        Console.WriteLine("Tersine çevrilmiş massiv: " + string.Join(", ", arr));

        int maxi = arr[0];
        int mini = arr[0];

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] < mini) mini = arr[i];
            if (arr[i] > maxi) maxi = arr[i];
        }

        Console.WriteLine("en kiçik: " + mini);
        Console.WriteLine("en böyük: " + maxi);
    }
}
