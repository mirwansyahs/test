// See https://aka.ms/new-console-template for more information

using static System.Net.Mime.MediaTypeNames;

Console.Write("Input = ");
var input = Console.ReadLine();

var arr = new List<int> { 100000, 50000, 20000, 5000, 2000, 1000 };

if (input != null)
{
    Console.WriteLine("input = " + input);
    var sisa = int.Parse(input);
    var perhitungan = 0;
    for (int i = 0; i < arr.Count; i++)
    {
        perhitungan = sisa / arr[i];
        if (perhitungan > 0)
        {
            if (perhitungan > 1)
            {
                sisa = sisa - (arr[i] * perhitungan);
            }
            else
            {
                sisa = sisa - arr[i];
            }
            Console.WriteLine(arr[i] + " x " + perhitungan + " lembar");
            Console.WriteLine("ini sisanya = " + sisa);
        }
    }
}

