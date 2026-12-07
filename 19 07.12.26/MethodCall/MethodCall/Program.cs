namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Saad valida enda meetodi, kui sisestad numbri");

            //teha menüü, kus on neli valikut
            //for loop, while loop, liitmine ja vanuse küsimine
            //kui teed ühe valiku, siis viiv vastava meetodi juurde
            //kasutada if ja else

            Console.WriteLine("Saad valida enda meetodi, kui sisestad numbri:");
            Console.WriteLine("1 - For loop");
            Console.WriteLine("2 - While loop");
            Console.WriteLine("3 - Liitmine");
            Console.WriteLine("4 - Vanuse küsimine");

            Console.Write("\nSinu valik: ");
            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                ForLoopMethod();
            }
            else if (choice == "2")
            {
                WhileLoopMethod();
            }
            else if (choice == "3")
            {
                AdditionMethod();
            }
            else if (choice == "4")
            {
                AskAgeMethod();
            }
            else
            {
                Console.WriteLine("Vale valik! Palun sisesta number 1 kuni 4.");
            }
        }

        static void ForLoopMethod()
        {
            Console.WriteLine("\n--- For loop ---");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"Kordus number {i}");
            }
        }

        static void WhileLoopMethod()
        {
            Console.WriteLine("\n--- While loop ---");
            int counter = 1;
            while (counter <= 5)
            {
                Console.WriteLine($"Loendur on: {counter}");
                counter++;
            }
        }

        static void AdditionMethod()
        {
            Console.WriteLine("\n--- Liitmine ---");
            Console.Write("Sisesta esimene arv: ");
            int firstNumber = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Sisesta teine arv: ");
            int secondNumber = int.Parse(Console.ReadLine() ?? "0");

            int sum = firstNumber + secondNumber;
            Console.WriteLine($"Vastus: {firstNumber} + {secondNumber} = {sum}");
        }

        static void AskAgeMethod()
        {
            Console.WriteLine("\n--- Vanuse küsimine ---");
            Console.Write("Kui vana sa oled? ");
            string age = Console.ReadLine() ?? "";
            Console.WriteLine($"Sinu vanus on {age} aastat.");
        }
    }
}
