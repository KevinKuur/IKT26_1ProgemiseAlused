namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //vaja teha string array H, e, l, l, o,
            // kasuta for loopi iga täna välja printimisel

            string[] array = { "H", "e", "l", "l", "o" };

            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }
            Console.WriteLine("---------------------");
            //kasutage nüüd foreach-i
            foreach (var item in array)
            {
                Console.WriteLine(item);
            }
        }
    }
}
