// See https://aka.ms/new-console-template for more information

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the number of lines to print");
        int num = int.Parse(Console.ReadLine());

        string top_row = new string('*', num);
        Console.WriteLine(top_row);

        for (int i = 2; i <= num; i++)
        {
            for(int j = 1; j <= num; j++)
            {
                Console.WriteLine("*");
            }
        }
    }
}
