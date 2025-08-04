namespace mssa_5._1._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());
            Console.WriteLine($"The sum of the digits of the number {number} is : {SumOfDigits(number)}");
        }

        static int SumOfDigits(int num)
        {
            int sum = 0;
            for (num = Math.Abs(num); num > 0; num /= 10)
                sum += num % 10;
            return sum;
        }
    }
}
