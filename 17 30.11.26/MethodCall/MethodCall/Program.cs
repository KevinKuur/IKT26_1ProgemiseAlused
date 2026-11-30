namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kutsu meetod välja");

            //tee meetod SayHello ja SayGoodbye
            //mõlema meetodi sees on tekst, mis ütleb vastavalt
            //Hello ja Goodbye

            // Kutsume meetodid välja
            SayHello();
            SayGoodbye();
        }

        // Meetod SayHello
        static void SayHello()
        {
            Console.WriteLine("Hello");
        }

        // Meetod SayGoodbye
        static void SayGoodbye()
        {
            Console.WriteLine("Goodbye");
        }
    }
}
