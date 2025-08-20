namespace Lesson_17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите числовой номер");
            int numInt = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите баланс");
            double saldo = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите ФИО влвдельца счета");
            string owner = Console.ReadLine();
            Account<int> account1 = new Account<int>(numInt, saldo, owner);
            Console.WriteLine(account1.GetInfo());

            Console.WriteLine("Введите строковый номер");
            string numString = Console.ReadLine();
            Console.WriteLine("Введите баланс");
            saldo = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите ФИО влвдельца счета");
            owner = Console.ReadLine();
            Account<string> account2 = new Account<string>(numString, saldo, owner);
            Console.WriteLine(account2.GetInfo());

            Console.ReadKey();
        }
    }
}
