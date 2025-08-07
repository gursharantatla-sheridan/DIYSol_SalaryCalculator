namespace DIYSol_SalaryCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of hours worked: ");
            int hours = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter hourly rate: ");
            double rate = Convert.ToDouble(Console.ReadLine());

            double grossEarnings = 0;


            // first 40 hours are paid straight
            // any overtime is paid 1.5 times the rate

            if (hours <= 40)
                grossEarnings = hours * rate;
            else
                grossEarnings = 40 * rate + (hours - 40) * rate * 1.5;

            Console.WriteLine("\nGross Earnings: " + grossEarnings.ToString("C"));
        }
    }
}
