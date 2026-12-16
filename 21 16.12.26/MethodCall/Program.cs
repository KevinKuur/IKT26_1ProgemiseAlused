
namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // 1. Loome klassist 'counter' uue objekti
            counter minuCounter = new counter();

            // 2. Kutsume selle objekti kaudu meetodi välja
            minuCounter.ShowNumber();
        }
    }

    class counter
    {

        public int number = 5;

        public void ShowNumber()
        {
            Console.WriteLine(number);
        }
    }
}