// See https://aka.ms/new-console-template for more information
class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the number");
        int num = int.Parse(Console.ReadLine());
        

        for(int i = 1; i <= num; i++)
        {
            int sum = 0;
            for (int j = 1; j < i ; j++)
            {
                if(i % j == 0)
                {
                    sum += j;
                }
            }
            if(sum == i)
            {
                Console.Write(i + " ");
            }
        }
    }
}